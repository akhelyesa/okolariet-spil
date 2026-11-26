using Microsoft.AspNetCore.Mvc;
using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.API.DTOs;
using OttoOdder.ContentService.Domain;
using Microsoft.AspNetCore.Authorization;
namespace OttoOdder.ContentService.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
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
        if (dto.Questions is null ||
            dto.Questions.Any(question =>
             question is null ||
            question.Answers is null ||
            question.Answers.Any(answer => answer is null)))
            {
                return BadRequest("Spørgsmåls- og svarlister må ikke indeholde null.");
            }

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
            questionDto.FactText)
        {
            Id = questionDto.Id ?? Guid.Empty
        };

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

    [HttpPut("{id:guid}")]
public async Task<IActionResult> Update(Guid id, SaveQuizDto dto)
{
    if (dto.Questions is null ||
        dto.Questions.Any(question =>
            question is null ||
            question.Answers is null ||
            question.Answers.Any(answer => answer is null)))
    {
        return BadRequest(
            "Spørgsmåls- og svarlister må ikke indeholde null.");
    }

    var quiz = new Quiz(
        dto.Title,
        dto.IsActive,
        dto.Difficulty)
    {
        Id = id
    };

    foreach (var questionDto in dto.Questions)
    {
        // Null betyder nyt spørgsmål.
        // Et eksplicit tomt GUID afvises.
        if (questionDto.Id == Guid.Empty)
        {
            return BadRequest(
                "Brug null som ID til et nyt spørgsmål.");
        }

        var question = new Question(
            quiz.Id,
            questionDto.Text,
            questionDto.FactText)
        {
            Id = questionDto.Id ?? Guid.Empty,
            RowVersion = questionDto.RowVersion ?? []
        };

        foreach (var answerDto in questionDto.Answers)
        {
            if (answerDto.Id == Guid.Empty)
            {
                return BadRequest(
                    "Brug null som ID til en ny svarmulighed.");
            }

            var answer = new Answer(
                question.Id,
                answerDto.Text,
                answerDto.IsCorrect)
            {
                Id = answerDto.Id ?? Guid.Empty
            };

            question.Answers.Add(answer);
        }

        quiz.Questions.Add(question);
    }

    try
    {
        await _quizService.UpdateAsync(quiz);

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
    catch (InvalidOperationException ex)
    {
        return Conflict(ex.Message);
    }
}

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _quizService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
         catch (InvalidOperationException ex)
        {
        return Conflict(ex.Message);
        }
    } 






    }



