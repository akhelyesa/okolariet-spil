using OttoOdder.AuthService.Domain;
namespace OttoOdder.AuthService.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetUserByUsernameAsync(string username);
}
