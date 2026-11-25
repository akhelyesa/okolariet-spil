namespace OttoOdder.Web.Services;

public class AdminSession
{
    public string? AccessToken { get; private set; }

    public bool IsLoggedIn => !string.IsNullOrWhiteSpace(AccessToken);


    public void LogIn(string accessToken)
    {
        AccessToken = accessToken;
    }

    public void LogOut()
    {
        AccessToken = null;
    }
}