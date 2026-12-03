using OttoOdder.StatisticService.Application.Interfaces;
using OttoOdder.StatisticService.Domain;

namespace OttoOdder.StatisticService.Application.Services;

public class QuizStatisticsService
{
    private readonly IQuizResultRepository _results;
    private readonly ScoreCalculator _scoreCalculator;

    public QuizStatisticsService(IQuizResultRepository results, ScoreCalculator calculator)
    {
        _results = results;
        _scoreCalculator = calculator;
    }

    public async Task<QuizStats?> GetWeeklyAsync(Guid quizId)
    {
        var fromUtc = DateTime.UtcNow.AddDays(-7);
        var results = await _results.GetRecentAsync(quizId, fromUtc);
        var percents = results.Select(r => r.Percent).ToList();
        var averagePercent = _scoreCalculator.AveragePercent(percents);

        if (averagePercent is null)
        {
            return null;
        }

        return new QuizStats(averagePercent.Value, percents.Count);
    }

    public async Task<int?> GetWeeklyRankAsync(
    Guid quizId,
    Guid sessionId)
    {
    var results = await GetWeeklyRankedResultsAsync(quizId);

    var index = results.FindIndex(
        r => r.SessionId == sessionId);

    if (index == -1)
    {
        return null;
    }

    return index + 1;
    }

    public async Task<bool> SaveNicknameAsync(
    Guid quizId,
    Guid sessionId,
    string nickname)
    {
    if (string.IsNullOrWhiteSpace(nickname))
    {
        throw new ArgumentException("Indtast et kaldenavn.");
    }

    nickname = nickname.Trim();

    if (nickname.Length > 50)
    {
        throw new ArgumentException("Brug højst 50 tegn.");
    }

    var position = await GetWeeklyRankAsync(quizId, sessionId);

    if (position is null)
    {
        return false;
    }

    if (position.Value > 10)
    {
        throw new InvalidOperationException(
            "Resultatet er ikke længere i ugens top-10.");
    }

    return await _results.SaveNicknameAsync(
        quizId,
        sessionId,
        nickname);
    }

    private async Task<List<QuizResult>> GetWeeklyRankedResultsAsync(
    Guid quizId)
    {
    var timeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");

    var nowInDenmark =
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);

    var daysSinceMonday =
        ((int)nowInDenmark.DayOfWeek + 6) % 7;

    var monday = DateTime.SpecifyKind(
        nowInDenmark.Date.AddDays(-daysSinceMonday),
        DateTimeKind.Unspecified);

    var weekStartUtc =
        TimeZoneInfo.ConvertTimeToUtc(monday, timeZone);

    var weekEndUtc =
        TimeZoneInfo.ConvertTimeToUtc(monday.AddDays(7), timeZone);

    var results =
        await _results.GetRecentAsync(quizId, weekStartUtc);

    return results
        .Where(r => r.CompletedAt < weekEndUtc &&
                    r.SessionId.HasValue)
        .OrderByDescending(r => r.Percent)
        .ThenBy(r => r.CompletedAt)
        .ThenBy(r => r.Id)
        .ToList();
    }

    public async Task<IReadOnlyList<QuizResult>> GetWeeklyTopTenAsync(
    Guid quizId)
    {
    var results = await GetWeeklyRankedResultsAsync(quizId);

    return results.Take(10).ToList();
    }
}
