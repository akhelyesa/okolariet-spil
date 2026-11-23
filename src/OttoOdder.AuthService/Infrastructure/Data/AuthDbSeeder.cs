using Microsoft.EntityFrameworkCore;
using OttoOdder.AuthService.Domain;
using OttoOdder.AuthService.Application.Interfaces;
namespace OttoOdder.AuthService.Infrastructure.Data;

public static class AuthDbSeeder
{
    public static async Task SeedAdminAsync(
        AuthDbContext context,
        IPasswordService passwordService,
        IConfiguration configuration
    )
    {
        var username = configuration["SeedAdmin:Username"];
        var password = configuration["SeedAdmin:Password"];

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "SeedAdmin:Username og SeedAdmin:Password mangler.");
        }

        username = username.Trim();

        var userExists = await context.Users
            .AnyAsync(user => user.Username == username);

        if (userExists)
        {
            return;
        }

        var admin = new User
        {
            Username = username,
            Role = "Admin"
        };

        admin.PasswordHash =
            passwordService.HashPassword(admin, password);

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}