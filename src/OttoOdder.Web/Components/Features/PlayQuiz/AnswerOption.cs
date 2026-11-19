namespace OttoOdder.Web.Components.Features.PlayQuiz.Models;

public class AnswerOption
{
    public Guid Id { get; set; }
    public string Text { get; set; } = "";
    public bool IsCorrect { get; set; }
}
