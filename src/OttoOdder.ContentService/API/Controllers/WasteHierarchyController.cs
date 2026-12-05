using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OttoOdder.ContentService.API.DTOs;
using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/waste-hierarchy")]
public class WasteHierarchyController : ControllerBase
{
    private readonly WasteHierarchyService _wasteHierarchyService;

    public WasteHierarchyController(WasteHierarchyService wasteHierarchyService)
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
            page.Title
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var hierarchy = await _wasteHierarchyService.GetByIdAsync(id);

        if (hierarchy is null)
        {
            return NotFound();
        }

        return Ok(hierarchy);
    }

    [HttpPost]
    public async Task<IActionResult> Create(SaveWasteHierarchyDto dto)
    {
        if (dto.Levels is null || dto.Levels.Any(level => level is null))
        {
            return BadRequest("Trinlisten må ikke indeholde null.");
        }

        var hierarchy = new WasteHierarchy(
            dto.Title,
            dto.IntroText);

        foreach (var levelDto in dto.Levels)
        {
            hierarchy.Levels.Add(new WasteHierarchyLevel(
                hierarchy.Id,
                0,
                levelDto.Title,
                levelDto.SubTitleText,
                levelDto.Text,
                levelDto.Example));
        }

        try
        {
            await _wasteHierarchyService.CreateAsync(hierarchy);

            return CreatedAtAction(
                nameof(GetById),
                new { id = hierarchy.Id },
                hierarchy);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, SaveWasteHierarchyDto dto)
    {
        if (dto.Levels is null || dto.Levels.Any(level => level is null))
        {
            return BadRequest("Trinlisten må ikke indeholde null.");
        }

        var hierarchy = new WasteHierarchy(
            dto.Title,
            dto.IntroText)
        {
            Id = id
        };

        foreach (var levelDto in dto.Levels)
        {
            if (levelDto.Id == Guid.Empty)
            {
                return BadRequest("Brug null som ID til et nyt trin.");
            }

            hierarchy.Levels.Add(new WasteHierarchyLevel(
                hierarchy.Id,
                0,
                levelDto.Title,
                levelDto.SubTitleText,
                levelDto.Text,
                levelDto.Example)
            {
                Id = levelDto.Id ?? Guid.Empty
            });
        }

        try
        {
            await _wasteHierarchyService.UpdateAsync(hierarchy);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
