using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OttoOdder.ContentService.Application.Services;

namespace OttoOdder.ContentService.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/quizzes")]
public class PublicQuizzesController : ControllerBase
{
    private readonly QuizService _quizService;

    public PublicQuizzesController(QuizService quizService)
    {
        _quizService = quizService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var quizzes = await _quizService.GetAllAsync();

        return Ok(quizzes
            .Where(quiz => quiz.IsActive)
            .Select(quiz => new
            {
                quiz.Id,
                quiz.Title,
                quiz.IsActive,
                quiz.Difficulty
            }));
    }
}