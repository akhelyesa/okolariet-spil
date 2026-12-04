namespace OttoOdder.StatisticService.Domain;

public class QuizResult
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid QuizId { get; set; }
    public Guid? SessionId { get; set; }
    public string? Nickname { get; set; }
    public int CorrectCount { get; set; }
    public int TotalQuestions { get; set; }
    public int Percent { get; set; }
    public DateTime CompletedAt { get; set; }

    public QuizResult(Guid quizId, int correctCount, int totalQuestions, int percent, DateTime completedAt)
    {
        QuizId = quizId;
        CorrectCount = correctCount;
        TotalQuestions = totalQuestions;
        Percent = percent;
        CompletedAt = completedAt;
    }
}
