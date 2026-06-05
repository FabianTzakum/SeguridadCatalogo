using Microsoft.EntityFrameworkCore;
using SeguridadCatalogo.Api.Entities.Users;

namespace SeguridadCatalogo.Api.Data.Seeders;

public static class AdminUserSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var dbContext = services.GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync();

        const string adminEmail = "admin@seguridadcatalogo.com";

        var exists = await dbContext.Users
            .AnyAsync(user => user.Email == adminEmail);

        if (exists)
        {
            return;
        }

        var now = DateTime.UtcNow;

        var admin = new AppUser
        {
            Name = "Administrador",
            Email = adminEmail,
            Password = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            IsAdmin = true,
            EmailVerifiedAt = now,
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.Users.Add(admin);

        await dbContext.SaveChangesAsync();
    }
}
