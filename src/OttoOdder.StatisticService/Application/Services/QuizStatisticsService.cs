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
}
