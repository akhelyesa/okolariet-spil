using OttoOdder.StatisticService.Application.Events;
using OttoOdder.StatisticService.Application.Handlers;
using OttoOdder.StatisticService.Application.Interfaces;
using OttoOdder.StatisticService.Application.Services;
using OttoOdder.StatisticService.Domain;

namespace OttoOdder.StatisticService.Tests;

public class QuizStatisticsServiceTests
{
    [Fact]
    public async Task HandleThenGetWeekly_SameQuizLast7Days_Returns60()
    {
        var repo = new FakeQuizResultRepository();
        var handler = new QuizCompletedHandler(repo);
        var service = new QuizStatisticsService(repo, new ScoreCalculator());
        var quizId = Guid.NewGuid();
        var otherQuizId = Guid.NewGuid();

        await handler.HandleAsync(Event(quizId, 70, DateTime.UtcNow));
        await handler.HandleAsync(Event(quizId, 50, DateTime.UtcNow));
        await handler.HandleAsync(Event(otherQuizId, 100, DateTime.UtcNow));
        await handler.HandleAsync(Event(quizId, 0, DateTime.UtcNow.AddDays(-8)));

        var stats = await service.GetWeeklyAsync(quizId);

        Assert.NotNull(stats);
        Assert.Equal(60, stats.AveragePercent);
        Assert.Equal(2, stats.ResultCount);
    }

    [Fact]
    public async Task GetWeekly_NoResults_ReturnsNull()
    {
        var service = new QuizStatisticsService(new FakeQuizResultRepository(), new ScoreCalculator());
        var stats = await service.GetWeeklyAsync(Guid.NewGuid());
        Assert.Null(stats);
    }
    
    [Fact]
    public async Task ManyConcurrentCompletes_SameQuiz_KeepsAllResults()
    {
        var repo = new FakeQuizResultRepository();
        var handler = new QuizCompletedHandler(repo);
        var service = new QuizStatisticsService(repo, new ScoreCalculator());
        var quizId = Guid.NewGuid();
        const int concurrentCompletes = 50;

        await Parallel.ForEachAsync(
            Enumerable.Range(0, concurrentCompletes),
            async (item, stopToken) => 
            {
                await handler.HandleAsync(Event(quizId, 80, DateTime.UtcNow));
            });
        
        var stats = await service.GetWeeklyAsync(quizId);

        Assert.NotNull(stats);
        Assert.Equal(concurrentCompletes, stats.ResultCount);
        Assert.Equal(80, stats.AveragePercent);
    }
    
    private static QuizCompletedEvent Event(Guid quizId, int percent, DateTime completedAt)
    {
        return new QuizCompletedEvent
        {
            QuizId = quizId,
            CorrectCount = percent / 10,
            TotalQuestions = 10,
            Percent = percent,
            CompletedAt = completedAt
        };
    }

    private class FakeQuizResultRepository : IQuizResultRepository
    {
        private readonly object _gate = new();
        public List<QuizResult> Items { get; set; } = new();

        public Task AddAsync(QuizResult result)
        {
            lock (_gate)
            {
                Items.Add(result);
            }
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<QuizResult>> GetRecentAsync(Guid quizId, DateTime fromUtc)
        {
            lock (_gate)
            {
                IReadOnlyList<QuizResult> matches = Items
                    .Where(r => r.QuizId == quizId && r.CompletedAt >= fromUtc)
                    .ToList();
                return Task.FromResult(matches);
            }
        }
    }

}