using Core.Concretes.Entities;
using Core.Concretes.Enums;
using Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Data.Seeds;

public static class DbSeeder
{
    public static async Task SeedAdminUserAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync(u => u.Role == UserRole.Admin)) return;

        var adminUser = new User
        {
            FirstName = "System",
            LastName = "Admin",
            Email = "[EMAIL_ADDRESS]",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            Role = UserRole.Admin,
        };

        await context.Users.AddAsync(adminUser);
        await context.SaveChangesAsync();
    }
}

