namespace OttoOdder.StatisticService.Application.Events;

public class QuizCompletedEvent
{
    public Guid QuizId { get; set; }
    public Guid? SessionId { get; set; }
    public int CorrectCount { get; set; }
    public int TotalQuestions { get; set; }
    public int Percent { get; set; }
    public DateTime CompletedAt { get; set; }
}
