using Microsoft.AspNetCore.Mvc;
using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.API.DTOs;
using OttoOdder.ContentService.Domain;
namespace OttoOdder.ContentService.API.Controllers;

[ApiController]
[Route("api/admin/quizzes")]
public class QuizzesController : ControllerBase
{
    private readonly QuizService _quizService;

    public QuizzesController(QuizService quizService)
    {
        _quizService = quizService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var quizzes = await _quizService.GetAllAsync();

        return Ok(quizzes.Select(q => new
        {
            q.Id,
            q.Title,
            q.IsActive,
            q.Difficulty,
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var quiz = await _quizService.GetByIdAsync(id);

        if(quiz == null)
        {
            return NotFound();
        }

        return Ok(quiz);
    }

    [HttpPost]
    public async Task<IActionResult> Create(SaveQuizDto dto)
    {
        var quiz = new Quiz(
            dto.Title,
            dto.IsActive,
            dto.Difficulty
        );

          foreach (var questionDto in dto.Questions)
    {
        var question = new Question(
            quiz.Id,
            questionDto.Text,
            questionDto.FactText);

        foreach (var answerDto in questionDto.Answers)
        {
            var answer = new Answer(
                question.Id,
                answerDto.Text,
                answerDto.IsCorrect);

            question.Answers.Add(answer);
        }

        quiz.Questions.Add(question);
    }
    
        try
        {
            await _quizService.CreateAsync(quiz);
            return CreatedAtAction(
                nameof(GetById),
                new { id = quiz.Id },
                quiz

            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
