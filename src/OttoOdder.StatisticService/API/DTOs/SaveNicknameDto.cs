using System.ComponentModel.DataAnnotations;

namespace OttoOdder.StatisticService.API.DTOs;

public class SaveNicknameDto
{
    [Required(ErrorMessage = "Indtast et kaldenavn.")]
    [StringLength(50, ErrorMessage = "Brug højst 50 tegn.")]
    public string Nickname { get; set; } = "";
}