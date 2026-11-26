using Microsoft.EntityFrameworkCore;
using OttoOdder.StatisticService.Application.Interfaces;
using OttoOdder.StatisticService.Domain;
using OttoOdder.StatisticService.Infrastructure.Data;

namespace OttoOdder.StatisticService.Infrastructure.Repositories;

public class QuizResultRepository : IQuizResultRepository
{
    private readonly StatisticsDbContext _context;

    public QuizResultRepository(StatisticsDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(QuizResult result)
    {
        _context.QuizResults.Add(result);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<QuizResult>> GetRecentAsync(Guid quizId, DateTime fromUtc)
    {
        await _context.QuizResults
            .Where(r => r.CompletedAt < fromUtc)
            .ExecuteDeleteAsync();

        return await _context.QuizResults
            .AsNoTracking()
            .Where(r => r.QuizId == quizId && r.CompletedAt >= fromUtc)
            .ToListAsync();
    }
}