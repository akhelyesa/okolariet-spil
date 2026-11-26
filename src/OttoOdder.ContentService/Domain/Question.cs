namespace OttoOdder.ContentService.Domain;

public class Question
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid QuizId { get; set; }
    public string Text { get; set; } = "";
    public string FactText { get; set; } = "";
    public List<Answer> Answers { get; set; } = [];
    public byte[] RowVersion { get; set; } = [];

    public Question(Guid quizId, string text, string factText)
    {
        QuizId = quizId;
        Text = text;
        FactText = factText;
    }

    public QuestionFeedback GetFeedback(Guid chosenAnswerId)
    {
        var rightAnswer = Answers.Single(option => option.IsCorrect);
        var guestWasRight = chosenAnswerId == rightAnswer.Id;

        return new QuestionFeedback(guestWasRight, rightAnswer.Text, FactText);
    }
}

    public record QuestionFeedback(bool GuestWasRight, string RightAnswerText, string FactText);

