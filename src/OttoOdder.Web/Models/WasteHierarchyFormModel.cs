namespace OttoOdder.Web.Models
{
    public class WasteHierarchySummaryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
    }

    public class WasteHierarchyFormModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string IntroText { get; set; } = "";
        public List<WasteHierarchyLevelFormModel> Levels { get; set; } = [];
    }

    public class WasteHierarchyLevelFormModel
    {
        public Guid? Id { get; set; }
        public int StepNumber { get; set; }
        public string Title { get; set; } = "";
        public string SubTitleText { get; set; } = "";
        public string Text { get; set; } = "";
        public string Example { get; set; } = "";
    }
}