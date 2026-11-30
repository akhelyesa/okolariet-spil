namespace OttoOdder.Web.Models;

public class QuizSummaryDto
{
    public Guid Id {get; set;}

    public string Title {get; set; } = "";

    public int Difficulty {get; set; }

    public bool IsActive { get; set; }
}
