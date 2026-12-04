using OttoOdder.StatisticService.Application.Events;
using OttoOdder.StatisticService.Application.Handlers;
using OttoOdder.StatisticService.Application.Interfaces;
using OttoOdder.StatisticService.Application.Services;
using OttoOdder.StatisticService.Domain;

namespace OttoOdder.StatisticService.Tests;

public class QuizStatisticsServiceTests
{
    [Fact]
    public async Task Leaderboard_UsesScoreThenCompletionTime_AndLimitsToTen()
    {
        var repo = new FakeQuizResultRepository();
        var service = new QuizStatisticsService(repo, new ScoreCalculator());
        var quizId = Guid.NewGuid();
        var start = CurrentWeekStartUtc();
        for (var i = 0; i < 12; i++)
            repo.Items.Add(new QuizResult(quizId, 8, 10, 80, start.AddMinutes(i))
                { SessionId = Guid.NewGuid() });
        var winner = new QuizResult(quizId, 10, 10, 100, start.AddHours(1))
            { SessionId = Guid.NewGuid() };
        repo.Items.Add(winner);

        var top = await service.GetWeeklyTopTenAsync(quizId);

        Assert.Equal(10, top.Count);
        Assert.Equal(winner.Id, top[0].Id);
        Assert.Equal(repo.Items[0].Id, top[1].Id);
        Assert.Equal(13, await service.GetWeeklyRankAsync(quizId, repo.Items[11].SessionId!.Value));
    }

    [Fact]
    public async Task Leaderboard_ExcludesPreviousWeekOtherQuizAndLegacyResults()
    {
        var repo = new FakeQuizResultRepository();
        var service = new QuizStatisticsService(repo, new ScoreCalculator());
        var quizId = Guid.NewGuid();
        var start = CurrentWeekStartUtc();
        repo.Items.Add(new QuizResult(quizId, 1, 1, 100, start.AddTicks(-1)) { SessionId = Guid.NewGuid() });
        repo.Items.Add(new QuizResult(Guid.NewGuid(), 1, 1, 100, start) { SessionId = Guid.NewGuid() });
        repo.Items.Add(new QuizResult(quizId, 1, 1, 100, start));
        var current = new QuizResult(quizId, 1, 1, 100, start) { SessionId = Guid.NewGuid() };
        repo.Items.Add(current);

        var top = await service.GetWeeklyTopTenAsync(quizId);
        Assert.Single(top);
        Assert.Equal(current.Id, top[0].Id);
        Assert.Equal(4, repo.Items.Count); // Historical results are retained.
    }

    [Fact]
    public async Task SaveNickname_UpdatesExistingResult_AndRejectsWhitespace()
    {
        var repo = new FakeQuizResultRepository();
        var service = new QuizStatisticsService(repo, new ScoreCalculator());
        var result = new QuizResult(Guid.NewGuid(), 1, 1, 100, DateTime.UtcNow) { SessionId = Guid.NewGuid() };
        repo.Items.Add(result);
        Assert.True(await service.SaveNicknameAsync(result.QuizId, result.SessionId.Value, "  Otto  "));
        Assert.Equal("Otto", result.Nickname);
        Assert.Single(repo.Items);
        await Assert.ThrowsAsync<ArgumentException>(() => service.SaveNicknameAsync(result.QuizId, result.SessionId.Value, "   "));
    }

    private static DateTime CurrentWeekStartUtc()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");
        var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone);
        var monday = DateTime.SpecifyKind(local.Date.AddDays(-(((int)local.DayOfWeek + 6) % 7)), DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(monday, zone);
    }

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
        public Task<bool> SaveNicknameAsync(Guid quizId, Guid sessionId, string nickname)
        {
            lock (_gate)
            {
                var result = Items.SingleOrDefault(r => r.QuizId == quizId && r.SessionId == sessionId);
                if (result is null) return Task.FromResult(false);
                result.Nickname = nickname;
                return Task.FromResult(true);
            }
        }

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
