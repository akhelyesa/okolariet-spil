namespace OttoOdder.Web.Components.Features.PlayQuiz.Models;

public class QuestionDetail
{
    public Guid Id { get; set; }
    public string Text { get; set; } = "";
    public string FactText { get; set; } = "";
    public List<AnswerOption> Answers { get; set; } = [];
}