using System.Collections.Concurrent;
using OttoOdder.StatisticService.Application.Interfaces;
using OttoOdder.StatisticService.Domain;

namespace OttoOdder.StatisticService.Infrastructure.Repositories;

public class QuizResultRepository : IQuizResultRepository
{
    private readonly ConcurrentDictionary<Guid, QuizResult> _results = new();

    public Task AddAsync(QuizResult result)
    {
        _results[result.Id] = result;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<QuizResult>> GetRecentAsync(Guid quizId, DateTime fromUtc)
    {
        IReadOnlyList<QuizResult> matches = _results.Values
            .Where(r => r.QuizId == quizId && r.CompletedAt >= fromUtc)
            .ToList();
        return Task.FromResult(matches);
    }
}