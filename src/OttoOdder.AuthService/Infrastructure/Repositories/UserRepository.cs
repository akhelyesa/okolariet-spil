using Microsoft.EntityFrameworkCore;
using OttoOdder.AuthService.Application.Interfaces;
using OttoOdder.AuthService.Domain;
using OttoOdder.AuthService.Infrastructure.Data;

namespace OttoOdder.AuthService.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AuthDbContext _context;

    public UserRepository(AuthDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        return await _context.Users
            .SingleOrDefaultAsync(user => user.Username == username);
    }
}