using Microsoft.AspNetCore.Mvc;
using OttoOdder.StatisticService.API.DTOs;
using OttoOdder.StatisticService.Application.Services;

namespace OttoOdder.StatisticService.API.Controllers;

[ApiController]
[Route("api/statistics")]
public class StatisticsController : ControllerBase
{
    private readonly QuizStatisticsService _stats;

    public StatisticsController(QuizStatisticsService stats)
    {
        _stats = stats;
    }

    [HttpGet("{quizId:guid}")]
    public async Task<ActionResult<QuizStatsDto>> GetWeekly(Guid quizId)
    {
        var stats = await _stats.GetWeeklyAsync(quizId);
        if (stats is null)
        {
            return NoContent();
        }

        return Ok(new QuizStatsDto(stats.AveragePercent, stats.ResultCount));
    }
}