using Microsoft.AspNetCore.Mvc;
using OttoOdder.ContentService.API.DTOs;
using OttoOdder.ContentService.Application.Services;

namespace OttoOdder.ContentService.API.Controllers;

[ApiController]
[Route("api/quizsessions")]
public class QuizSessionsController : ControllerBase
{
    private readonly QuizPlayService _play;

    public QuizSessionsController(QuizPlayService play)
    {
        _play = play;
    }

    [HttpPost]
    public async Task<ActionResult<StartSessionResponse>> Start(StartSessionRequest request)
    {
        try
        {
            var sessionId = await _play.StartSessionAsync(request.QuizId);
            return Ok(new StartSessionResponse(sessionId));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("{sessionId:guid}/next-question")]
    public async Task<ActionResult<PlayQuestionDto>> GetNextQuestion(Guid sessionId)
    {
        try
        {
            var progress = await _play.GetNextQuestionProgressAsync(sessionId);
            var question = progress.Question;
            if (question is null)
            {
                return NoContent();
            }

            var answers = question.Answers
                .Select(a => new PlayAnswerDto(a.Id, a.Text))
                .ToList();

            return Ok(new PlayQuestionDto(question.Id, question.Text, answers, progress.TotalQuestions, progress.AnsweredCount + 1));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost("{sessionId:guid}/answers")]
    public async Task<ActionResult<PlayFeedbackDto>> SelectAnswer(Guid sessionId, SelectAnswerRequest request)
    {
        try
        {
            var feedback = await _play.SelectAnswerAsync(sessionId, request.QuestionId, request.AnswerId);
            return Ok(new PlayFeedbackDto(feedback.GuestWasRight, feedback.RightAnswerText, feedback.FactText));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost("{sessionId:guid}/complete")]
    public async Task<ActionResult<PlayScoreDto>> Complete(Guid sessionId)
    {
        try
        {
            var score = await _play.CompleteAsync(sessionId);
            return Ok(new PlayScoreDto(score.CorrectCount, score.TotalQuestions, score.Percent));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}