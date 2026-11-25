using Dapr;
using Microsoft.AspNetCore.Mvc;
using OttoOdder.StatisticService.Application.Events;
using OttoOdder.StatisticService.Application.Handlers;

namespace OttoOdder.StatisticService.API.Controllers;

[ApiController]
[Route("api/events")]
public class QuizEventsController : ControllerBase
{
    private readonly QuizCompletedHandler _handler;

    public QuizEventsController(QuizCompletedHandler handler)
    {
        _handler = handler;
    }

    [Topic("pubsub", "quiz-completed")]
    [HttpPost("quiz-completed")]
    public async Task<IActionResult> QuizCompleted(QuizCompletedEvent quizCompleted)
    {
        await _handler.HandleAsync(quizCompleted);
        return Ok();
    }
}