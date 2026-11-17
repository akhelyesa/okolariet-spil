namespace OttoOdder.ContentService.Domain;

public class Answer
{
   public Guid Id { get; set; } = Guid.NewGuid();
   public Guid QuestionId { get; set; }
   public string Text { get; set; } = "";
   public bool IsCorrect { get; set; } 
}
