using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OttoOdder.ContentService.Application.Services;

namespace OttoOdder.ContentService.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/waste-hierarchy")]
public class PublicWasteHierarchyController : ControllerBase
{
    private readonly WasteHierarchyService _wasteHierarchyService;

    public PublicWasteHierarchyController(WasteHierarchyService wasteHierarchyService)
    {
        _wasteHierarchyService = wasteHierarchyService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pages = await _wasteHierarchyService.GetAllAsync();

        return Ok(pages.Select(page => new
        {
            page.Id,
            page.Title,
            page.IntroText,
            Levels = page.Levels.Select(level => new
            {
                level.Id,
                level.StepNumber,
                level.Title,
                level.SubTitleText,
                level.Text,
                level.Example
            })
        }));
    }
}