namespace OttoOdder.ContentService.Domain;

public class Quiz
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = "";

    public bool IsActive { get; set; }

    public List<Question> Questions { get; set;} = [];


    public Quiz(string title, bool isActive)
    {
        Title = title;
        IsActive = isActive;
    }

}
