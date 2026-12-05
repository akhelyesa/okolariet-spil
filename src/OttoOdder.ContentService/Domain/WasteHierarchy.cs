namespace OttoOdder.ContentService.Domain;

public class WasteHierarchy
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string IntroText { get; set; } = "";
    public List<WasteHierarchyLevel> Levels { get; set; } = [];

    public WasteHierarchy(string title, string introText)
    {
        Title = title;
        IntroText = introText;
    }
}