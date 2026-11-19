namespace OttoOdder.Web.ApiClients.DTO.QuizDto;

public class QuestionResponseDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Text { get; set; } = string.Empty;
    public string FactText { get; set; } = string.Empty;
    public List<AnswerResponseDto> Answers { get; set; } = [];
}