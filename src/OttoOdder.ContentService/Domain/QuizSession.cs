namespace OttoOdder.ContentService.Domain;

public class QuizSession
{
    private readonly List<QuizAnswer> _selected = new();

    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid QuizId { get; set; }
    public DateTime QuizStartTime { get; set; } = DateTime.UtcNow;
    public bool QuizIsCompleted { get; set; }
    public DateTime? QuizEndTime { get; set; }
    public int CorrectCount { get; set; }
    public IReadOnlyList<QuizAnswer> SelectedAnswers => _selected;

    public QuizSession(Guid quizId, DateTime quizStartTime)
    {
        QuizId = quizId;
        QuizStartTime = quizStartTime;
    }

    public void SelectAnswer(Guid questionId, Guid answerId)
{
    _selected.RemoveAll(a => a.QuestionId == questionId);

    var selectedAnswer = new QuizAnswer(questionId, answerId)
    {
        QuizSessionId = Id
    };

    _selected.Add(selectedAnswer);
}


}
