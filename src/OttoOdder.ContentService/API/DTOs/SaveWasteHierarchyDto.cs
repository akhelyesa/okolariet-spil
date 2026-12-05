namespace OttoOdder.ContentService.API.DTOs
{
    public class SaveWasteHierarchyDto
    {
        public string Title { get; set; } = "";
        public string IntroText { get; set; } = "";
        public List<SaveWasteHierarchyLevelDto> Levels { get; set; } = [];
    }

    public class SaveWasteHierarchyLevelDto
    {
        public Guid? Id { get; set; }
        public string Title { get; set; } = "";
        public string SubTitleText { get; set; } = "";
        public string Text { get; set; } = "";
        public string Example { get; set; } = "";
    }
}