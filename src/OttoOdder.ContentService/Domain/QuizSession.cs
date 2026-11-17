namespace OttoOdder.ContentService.Domain;

public class QuizSession
{
    public Guid Id {get; set;} = Guid.NewGuid();
    public DateTime QuizStartTime { get; set; } = DateTime.UtcNow;
    public bool QuizIsCompleted { get; set; }
    public DateTime QuizEndTime { get; set; } = DateTime.UtcNow;

    public int CorrectCount { get; set; }

    public QuizSession(DateTime quizStartTime, bool quizIsCompleted, DateTime quizEndTime, int correctCount)
    {
        QuizStartTime = quizStartTime;
        QuizIsCompleted = quizIsCompleted;
        QuizEndTime = quizEndTime;
        CorrectCount = correctCount;
    }

}
