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

    public QuizScore Complete(IReadOnlyList<Question> questions)
    {
        if (QuizIsCompleted)
        {
            throw new InvalidOperationException("Quizzen er allerede afsluttet.");
        }

        if (questions.Count == 0 || SelectedAnswers.Count != questions.Count)
        {
            throw new InvalidOperationException("Quizzen er ikke gennemført.");
        }

        CorrectCount = questions.Count(question =>
        {
            var chosen = SelectedAnswers.Single(a => a.QuestionId == question.Id);
            return question.GetFeedback(chosen.AnswerId).GuestWasRight;
        });

        QuizIsCompleted = true;
        QuizEndTime = DateTime.UtcNow;

        var percent = (int)Math.Round(
            100.0 * CorrectCount / questions.Count,
            MidpointRounding.AwayFromZero);

        return new QuizScore(CorrectCount, questions.Count, percent);
    }
}

public record QuizScore(int CorrectCount, int TotalQuestions, int Percent);
