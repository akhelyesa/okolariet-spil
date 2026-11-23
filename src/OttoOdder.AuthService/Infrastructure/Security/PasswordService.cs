using OttoOdder.AuthService.Domain;
using Microsoft.AspNetCore.Identity;
using OttoOdder.AuthService.Application.Interfaces;

namespace OttoOdder.AuthService.Infrastructure.Security;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public bool VerifyPassword(User user, string password)
    {
        var result =
        _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result != PasswordVerificationResult.Failed;
    }
}