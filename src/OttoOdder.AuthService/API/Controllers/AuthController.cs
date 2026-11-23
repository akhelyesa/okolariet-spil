using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OttoOdder.AuthService.API.DTOs;
using OttoOdder.AuthService.Application.Services;

namespace OttoOdder.AuthService.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly LoginService _loginService;

    public AuthController(LoginService loginService)
    {
        _loginService = loginService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(
        [FromBody] LoginRequest request)
    {
        var token = await _loginService.LoginAsync(
            request.Username,
            request.Password);

        if (token is null)
        {
            return Unauthorized(new
            {
                message = "Forkert brugernavn eller adgangskode"
            });
        }

        return Ok(new TokenResponse
        {
            AccessToken = token
        });
    }
}