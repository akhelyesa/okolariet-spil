using OttoOdder.AuthService.Domain;
namespace OttoOdder.AuthService.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
