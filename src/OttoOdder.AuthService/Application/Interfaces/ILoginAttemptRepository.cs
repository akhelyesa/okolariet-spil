using OttoOdder.AuthService.Domain;

namespace OttoOdder.AuthService.Application.Interfaces;

public interface ILoginAttemptRepository
{
    Task AddAsync(LoginAttempt attempt);
}