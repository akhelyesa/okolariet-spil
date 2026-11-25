using System.ComponentModel.DataAnnotations;
namespace OttoOdder.AuthService.API.DTOs;

public class LoginRequest
{
    [Required]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
