namespace OttoOdder.Web.Models
{
    public class InfoPageSummaryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string ButtonText { get; set; } = "";
        public Guid? QuizId { get; set; }
    }
    public class InfoPageFormModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public string ButtonText { get; set; } = "";
        public Guid? QuizId { get; set; }
    }
}
