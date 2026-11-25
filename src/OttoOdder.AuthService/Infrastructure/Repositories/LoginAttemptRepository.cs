using OttoOdder.AuthService.Application.Interfaces;
using OttoOdder.AuthService.Domain;
using OttoOdder.AuthService.Infrastructure.Data;

namespace OttoOdder.AuthService.Infrastructure.Repositories;

public class LoginAttemptRepository : ILoginAttemptRepository
{
    private readonly AuthDbContext _context;

    public LoginAttemptRepository(AuthDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(LoginAttempt attempt)
    {
        _context.LoginAttempts.Add(attempt);
        await _context.SaveChangesAsync();
    }
}