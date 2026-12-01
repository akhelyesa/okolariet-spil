using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OttoOdder.ContentService.Application.Services;

namespace OttoOdder.ContentService.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/infopages")]
public class PublicInfoPagesController : ControllerBase
{
    private readonly InfoPageService _infoPageService;

    public PublicInfoPagesController(InfoPageService infoPageService)
    {
        _infoPageService = infoPageService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pages = await _infoPageService.GetAllAsync();

        return Ok(pages.Select(page => new
        {
            page.Id,
            page.Title,
            page.Text,
            page.ImageUrl,
            page.ButtonText,
            page.QuizId
        }));
    }
}