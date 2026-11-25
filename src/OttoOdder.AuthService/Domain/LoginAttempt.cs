namespace OttoOdder.AuthService.Domain;

public class LoginAttempt
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? UserId { get; set; }

    public string Username { get; set; } = string.Empty;

    public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;

    public bool IsSuccessful { get; set; }

    public string? FailureReason { get; set; }

}
