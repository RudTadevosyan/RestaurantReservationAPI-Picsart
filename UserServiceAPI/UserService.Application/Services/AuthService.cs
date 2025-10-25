using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using UserService.Domain.CustomExceptions;
using UserService.Domain.Interfaces;
using UserService.Infrastructure.Entities;
using UserService.Shared.DTOs;

namespace UserService.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IConfiguration _config;
    private readonly IMapper _mapper;
    
    public AuthService(UserManager<User> userManager, SignInManager<User> signInManager, 
        IConfiguration config, RoleManager<IdentityRole<Guid>> roleManager1, IMapper mapper)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _config = config;
        _roleManager = roleManager1;
        _mapper = mapper;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        // mapping user
        var user = _mapper.Map<User>(registerDto);

        // creating user
        var result = await _userManager.CreateAsync(user, registerDto.Password);
        if(!result.Succeeded)
            throw new NotFoundException(string.Join(", ", result.Errors.Select(e => e.Description)));

        var role = registerDto.Role.Trim();
        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            role = "Admin";
        else if (role.Equals("Client", StringComparison.OrdinalIgnoreCase))
            role = "Client";
        else
            throw new DomainException("Invalid role. Must be 'Admin' or 'Member'.");
        
        if(! await _roleManager.RoleExistsAsync(role))
            await _roleManager.CreateAsync(new IdentityRole<Guid>(role));
        
        await _userManager.AddToRoleAsync(user, role);
        
        // generate token and make AuthResponse
        return await GenerateJwt(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        // find user with email
        var user = await _userManager.FindByEmailAsync(loginDto.Email)
            ?? throw new NotFoundException($"User with email {loginDto.Email} not found");
        
        // check password
        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
        if(!result.Succeeded)
            throw new DomainException($"Invalid password.");
        
        // generate token and make AuthResponse
        return await GenerateJwt(user);
    }

    public async Task DeleteUserAsync(DeleteUserDto deleteUserDto)
    {
        var user = await _userManager.FindByEmailAsync(deleteUserDto.Email)
            ?? throw new NotFoundException($"User with email {deleteUserDto.Email} not found");
        
        var passwordCheck = await _signInManager.CheckPasswordSignInAsync(user, deleteUserDto.Password, false);
        if(!passwordCheck.Succeeded)
            throw new DomainException($"Invalid password.");
        
        var result = await _userManager.DeleteAsync(user);
        if(!result.Succeeded)
            throw new Exception($"Failed to delete user.");
    }

    private async Task<AuthResponseDto> GenerateJwt(User user)
    {
        var claims = new List<Claim> //claims list
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        // adding roles to claims
        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"!]));
        var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // creating the jwt token
        var token = new JwtSecurityToken
        (
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: cred
        );

        // returning the Authorisation Response DTO with token cast to string
        string tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return new AuthResponseDto(tokenString, roles.FirstOrDefault() ?? "Client");
    }
}