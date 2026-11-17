namespace OttoOdder.ContentService.Domain;

public class InfoPage
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = "";

    public string Text { get; set; } = "";

    public string ImageUrl { get; set; } = "";

    public InfoPage(string title, string text, string imageUrl)
    {
        Title = title;
        Text = text;
        ImageUrl = imageUrl;
    }
}
