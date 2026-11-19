namespace OttoOdder.Web.ApiClients.DTO.QuizDto;

public class QuizResponseDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Title { get; set; } = string.Empty;
    public List<QuestionResponseDto> Questions { get; set; } = [];
}