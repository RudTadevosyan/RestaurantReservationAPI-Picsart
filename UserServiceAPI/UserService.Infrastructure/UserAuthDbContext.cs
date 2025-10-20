using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UserService.Infrastructure.Entities;

namespace UserService.Infrastructure;

public class UserAuthDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public UserAuthDbContext(DbContextOptions<UserAuthDbContext> options) : base(options) { }
}