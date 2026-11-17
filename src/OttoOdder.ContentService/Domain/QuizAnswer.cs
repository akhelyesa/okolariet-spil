namespace OttoOdder.ContentService.Domain;

public class QuizAnswer
{
    public Guid Id {get; set;} = Guid.NewGuid();
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;


    public QuizAnswer(DateTime answeredAt)
    {
        AnsweredAt = answeredAt;
    }
}
