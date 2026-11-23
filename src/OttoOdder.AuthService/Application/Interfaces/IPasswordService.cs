using OttoOdder.AuthService.Domain;
namespace OttoOdder.AuthService.Application.Interfaces;

public interface IPasswordService
{
    string HashPassword(User user, string password);
    bool VerifyPassword(User user, string password);
}
