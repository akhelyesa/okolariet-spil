namespace OttoOdder.ContentService.API.DTOs;
using OttoOdder.ContentService.Domain;

public class SaveQuizDto
{
    public string Title { get; set; } = "";
    public bool IsActive { get; set; } = true;

    public DifficultyLevel Difficulty { get; set; }
    
    public List<SaveQuestionDto> Questions { get; set; } = [];
}
