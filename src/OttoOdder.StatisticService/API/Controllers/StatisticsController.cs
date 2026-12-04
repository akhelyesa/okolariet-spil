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

    [HttpGet("{quizId:guid}/ranking/{sessionId:guid}")]
    public async Task<ActionResult<WeeklyRankDto>> GetWeeklyRank(Guid quizId, Guid sessionId)
    {
        var position =
        await _stats.GetWeeklyRankAsync(quizId, sessionId);

        if (position is null)
        {
            return NotFound("Resultatet blev ikke fundet i denne uges rangliste");
        }

        return Ok(new WeeklyRankDto(position.Value, position.Value <= 10));
    }

[HttpPut("{quizId:guid}/ranking/{sessionId:guid}/nickname")]
public async Task<IActionResult> SaveNickname(
    Guid quizId,
    Guid sessionId,
    [FromBody] SaveNicknameDto dto)
    {
    try
    {
        var saved = await _stats.SaveNicknameAsync(
            quizId,
            sessionId,
            dto.Nickname);

        if (!saved)
        {
            return NotFound(
                "Resultatet blev ikke fundet i denne uges rangliste.");
        }

        return NoContent();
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

[HttpGet("{quizId:guid}/leaderboard")]
public async Task<ActionResult<List<LeaderboardEntryDto>>> GetLeaderboard(
    Guid quizId)
    {
    var results = await _stats.GetWeeklyTopTenAsync(quizId);

    var leaderboard = results
        .Select((result, index) => new LeaderboardEntryDto(
            index + 1,
            string.IsNullOrWhiteSpace(result.Nickname)
                ? "Anonym"
                : result.Nickname,
            result.Percent,
            result.CompletedAt))
        .ToList();

    return Ok(leaderboard);
    }
}