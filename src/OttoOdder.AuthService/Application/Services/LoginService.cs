using OttoOdder.AuthService.Application.Interfaces;

namespace OttoOdder.AuthService.Application.Services;

public class LoginService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly IJwtService _jwtService;

    public LoginService(
        IUserRepository userRepository,
        IPasswordService passwordService,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _jwtService = jwtService;
    }

    public async Task<string?> LoginAsync(
        string username,
        string password)
    {
        var user = await _userRepository
            .GetUserByUsernameAsync(username.Trim());

        if (user is null)
        {
            return null;
        }

        var passwordIsCorrect =
            _passwordService.VerifyPassword(user, password);

        if (!passwordIsCorrect)
        {
            return null;
        }

        return _jwtService.GenerateToken(user);
    }
}