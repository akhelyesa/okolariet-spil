namespace OttoOdder.ContentService.Domain;

public class WasteHierarchyLevel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WasteHierarchyId { get; set; }
    public int StepNumber { get; set; }
    public string Title { get; set; } = "";
    public string SubTitleText { get; set; } = "";
    public string Text { get; set; } = "";
    public string Example { get; set; } = "";

    public WasteHierarchyLevel(
        Guid wasteHierarchyId,
        int stepNumber,
        string title,
        string subTitleText,
        string text,
        string example)
    {
        WasteHierarchyId = wasteHierarchyId;
        StepNumber = stepNumber;
        Title = title;
        SubTitleText = subTitleText;
        Text = text;
        Example = example;
    }
}