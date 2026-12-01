using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OttoOdder.ContentService.API.DTOs;
using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/infopages")]
public class InfoPagesController : ControllerBase
{
    private readonly InfoPageService _infoPageService;

    public InfoPagesController(InfoPageService infoPageService)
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
            page.ButtonText,
            page.QuizId
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var page = await _infoPageService.GetByIdAsync(id);

        if (page is null)
        {
            return NotFound();
        }

        return Ok(page);
    }

    [HttpPost]
    public async Task<IActionResult> Create(SaveInfoPageDto dto)
    {
        var page = new InfoPage(
            dto.Title,
            dto.Text,
            dto.ImageUrl,
            dto.ButtonText,
            dto.QuizId);

        try
        {
            await _infoPageService.CreateAsync(page);

            return CreatedAtAction(
                nameof(GetById),
                new { id = page.Id },
                page);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, SaveInfoPageDto dto)
    {
        var page = new InfoPage(
            dto.Title,
            dto.Text,
            dto.ImageUrl,
            dto.ButtonText,
            dto.QuizId)
        {
            Id = id
        };

        try
        {
            await _infoPageService.UpdateAsync(page);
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

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _infoPageService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}