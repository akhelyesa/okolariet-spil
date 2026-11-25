using OttoOdder.AuthService.Application.Interfaces;
using OttoOdder.AuthService.Domain;

namespace OttoOdder.AuthService.Application.Services;

public class LoginService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly IJwtService _jwtService;
    private readonly ILoginAttemptRepository _loginAttemptRepository;
    public LoginService(
        IUserRepository userRepository,
        IPasswordService passwordService,
        IJwtService jwtService,
        ILoginAttemptRepository loginAttemptRepository)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _jwtService = jwtService;
        _loginAttemptRepository = loginAttemptRepository;
    }

    public async Task<string?> LoginAsync(
    string username,
    string password)
{
    username = username.Trim();

    var user = await _userRepository
        .GetUserByUsernameAsync(username);

    if (user is null)
    {
        await SaveAttemptAsync(
            username, null, false, "Ukendt brugernavn");

        return null;
    }

    var passwordIsCorrect =
        _passwordService.VerifyPassword(user, password);

    if (!passwordIsCorrect)
    {
        await SaveAttemptAsync(
            username, user.Id, false, "Forkert adgangskode");

        return null;
    }

    var token = _jwtService.GenerateToken(user);

    await SaveAttemptAsync(
        username, user.Id, true, null);

    return token;
}

    private async Task SaveAttemptAsync(
        string username,
        Guid? userId,
        bool isSuccessful,
        string? failureReason)
    {
        var attempt = new LoginAttempt
        {
            Username = username,
            UserId = userId,
            IsSuccessful = isSuccessful,
            FailureReason = failureReason
        };

        await _loginAttemptRepository.AddAsync(attempt);
    }
}