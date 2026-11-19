namespace OttoOdder.Web.ApiClients.DTO.QuizDto;

public class AnswerResponseDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = "";
    public bool IsCorrect { get; set; }
}
