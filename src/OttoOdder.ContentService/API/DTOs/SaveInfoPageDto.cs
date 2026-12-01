namespace OttoOdder.ContentService.API.DTOs
{
    public class SaveInfoPageDto
    {
        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public string ButtonText { get; set; } = "";

        // Null siden at "siden" ikke har en quiz-knap
        public Guid? QuizId { get; set; }
    }
}
