namespace OttoOdder.Web.Components.Features.PlayQuiz.Models;

public class QuizDetail
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public List<QuestionDetail> Questions { get; set; } = [];
}