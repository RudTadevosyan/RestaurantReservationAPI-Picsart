using Microsoft.AspNetCore.Identity;

namespace UserService.Infrastructure.Entities;

public class User : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
}