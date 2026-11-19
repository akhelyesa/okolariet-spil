namespace OttoOdder.ContentService.Domain;

public class QuizAnswer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid QuestionId { get; set; }
    public Guid AnswerId { get; set; }
    public Guid QuizSessionId { get; set; }
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

    public QuizAnswer(Guid questionId, Guid answerId)
    {
        QuestionId = questionId;
        AnswerId = answerId;
    }
}
