namespace OttoOdder.ContentService.Domain;

public class Question
{
    public Guid Id {get; set;} = Guid.NewGuid();

    public Guid QuizId { get; set; }

    public string Text { get; set; } = "";

    public string FactText { get; set; } = "";

    public List<Answer> Answers { get; set; } = [];


    public Question(Guid quizId, string text, string factText)
    {
        QuizId = quizId;
        Text = text;
        FactText = factText;
    }
    
}
