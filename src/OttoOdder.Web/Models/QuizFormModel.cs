namespace OttoOdder.Web.Models;

public class QuizFormModel
{
    public string Title { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public int Difficulty { get; set; }
    public List<QuestionFormModel> Questions { get; set; } = [];
}

public class QuestionFormModel
{
    public Guid? Id { get; set; }
    public string Text { get; set; } = "";
    public string FactText { get; set; } = "";
    public byte[]? RowVersion { get; set; }
    public List<AnswerFormModel> Answers { get; set; } = [];
}

public class AnswerFormModel
{
    public Guid? Id { get; set; }
    public string Text { get; set; } = "";
    public bool IsCorrect { get; set; }
}
