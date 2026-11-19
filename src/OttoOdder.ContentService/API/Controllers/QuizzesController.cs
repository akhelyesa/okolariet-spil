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
            if(questionDto.Id is not Guid questionId || questionId == Guid.Empty)
            {
                return BadRequest("Spørgsmåls-Id må ikke være null eller tom.");
            }

            var question = new Question(
            quiz.Id,
            questionDto.Text,
            questionDto.FactText)
            {
            Id = questionId
            };

            foreach (var answerDto in questionDto.Answers)
            {
            if (answerDto.Id is not Guid answerId ||
                answerId == Guid.Empty)
            {
                return BadRequest(
                    "Eksisterende svar skal have et gyldigt ID.");
            }

            var answer = new Answer(
                question.Id,
                answerDto.Text,
                answerDto.IsCorrect)
            {
                Id = answerId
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



