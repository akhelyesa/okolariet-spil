// DTO for quiz list item
namespace OttoOdder.Web.ApiClients.DTO.QuizDto;

public class QuizListItemDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Title { get; set; } = string.Empty;
    public bool IsActive { get; set; } = false;
    public int Difficulty { get; set; } = 0;
}