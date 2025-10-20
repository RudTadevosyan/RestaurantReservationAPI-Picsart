using System.Text;
using Microsoft.EntityFrameworkCore;
using UserService.Application.Services;
using UserService.Domain.Interfaces;
using UserService.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using UserService.API.CustomMiddlewares;
using UserService.Application.Helpers.MappingProfiles;
using UserService.Infrastructure.Entities;


namespace UserService.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        //Db
        var conn = builder.Configuration.GetConnectionString("UserAuthDbConnection");
        builder.Services.AddDbContext<UserAuthDbContext>
            (opt => opt.UseNpgsql(conn, x => x.MigrationsAssembly("UserService.Infrastructure")));
        
        //Auth
        builder.Services.AddIdentity<User, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<UserAuthDbContext>()
            .AddDefaultTokenProviders();
        
        builder.Services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey =
                        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"!]))
                };
            });
        
        //AutoMapper
        builder.Services.AddAutoMapper(_ => { } ,typeof(UserProfile));
        
        //DI
        builder.Services.AddScoped<IAuthService, AuthService>();
        
        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        
        //swagger 
        
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        
        app.UseMiddleware<GlobalExceptionHandler>();
        app.UseHttpsRedirection();
        
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}