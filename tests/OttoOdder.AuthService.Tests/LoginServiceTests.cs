using NSubstitute;
using OttoOdder.AuthService.Application.Interfaces;
using OttoOdder.AuthService.Application.Services;
using OttoOdder.AuthService.Domain;

namespace OttoOdder.AuthService.Tests;

public class LoginServiceTests
{
    private readonly IUserRepository _userRepository
        = Substitute.For<IUserRepository>();
    private readonly IPasswordService _passwordService
        = Substitute.For<IPasswordService>();
    private readonly IJwtService _jwtService
        = Substitute.For<IJwtService>();
    private readonly ILoginAttemptRepository _loginAttemptRepository
        = Substitute.For<ILoginAttemptRepository>();

    private readonly LoginService _loginService;

    public LoginServiceTests()
    {
        _loginService = new LoginService(
            _userRepository,
            _passwordService,
            _jwtService,
            _loginAttemptRepository);
    }

    [Fact]
    public async Task LoginAsync_CorrectLogin_LogsSuccessAndReturnsToken()
    {
        // Arrange
        var user = new User {Username = "admin"};

        _userRepository.GetUserByUsernameAsync("admin")
            .Returns(Task.FromResult<User?>(user));
        
        _passwordService.VerifyPassword(user, "password123!")
            .Returns(true);
        
        _jwtService.GenerateToken(user)
            .Returns("test-token");
        
        // Act
        var result = await _loginService.LoginAsync("admin", "password123!");

        // Assert
        Assert.Equal("test-token", result);
        await _loginAttemptRepository.Received(1)
            .AddAsync(Arg.Is<LoginAttempt>(attempt =>
                attempt.Username == "admin" &&
                attempt.UserId == user.Id &&
                attempt.IsSuccessful  &&
                attempt.FailureReason == null));
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_LogsFailtureAndReturnsNull()
    {
        // Arrange
        var user = new User {Username = "admin"};

        _userRepository.GetUserByUsernameAsync("admin")
        .Returns(Task.FromResult<User?>(user));

        _passwordService.VerifyPassword(user, "wrongpassword")
            .Returns(false);

        // Act
        var result = await _loginService.LoginAsync("admin", "wrongpassword");

        // Assert
        Assert.Null(result);
        await _loginAttemptRepository.Received(1)
            .AddAsync(Arg.Is<LoginAttempt>(attempt =>
                attempt.Username == "admin" &&
                attempt.UserId == user.Id &&
                !attempt.IsSuccessful &&
                attempt.FailureReason == "Forkert adgangskode"));
    }

    [Fact]
    public async Task LoginAsync_UnknownUsername_LogsFailureWithoutUserId()
    {
        // Arrange
        _userRepository.GetUserByUsernameAsync("ukendt")
            .Returns(Task.FromResult<User?>(null));

        // Act
        var result = await _loginService.LoginAsync(
            "ukendt", "TestKode123!");

        // Assert
        Assert.Null(result);

        await _loginAttemptRepository.Received(1).AddAsync(
            Arg.Is<LoginAttempt>(attempt =>
                attempt.Username == "ukendt" &&
                attempt.UserId == null &&
                !attempt.IsSuccessful &&
                attempt.FailureReason == "Ukendt brugernavn"));

        _passwordService.DidNotReceive()
            .VerifyPassword(Arg.Any<User>(), Arg.Any<string>());

        _jwtService.DidNotReceive()
            .GenerateToken(Arg.Any<User>());
    }
}