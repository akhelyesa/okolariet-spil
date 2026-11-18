namespace OttoOdder.ContentService.API.DTOs;
using OttoOdder.ContentService.Domain;

public class SaveAnswerDto
{
    //Bruger Nullable Guid for Id, så vi kan bruge det til både create og update. Hvis Id er null, så er det en create, ellers er det en update.
    public Guid? Id { get; set; }
    public string Text { get; set; } = "";
    public bool IsCorrect { get; set; }
}