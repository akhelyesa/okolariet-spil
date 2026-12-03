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

        return await _context.QuizResults
            .AsNoTracking()
            .Where(r => r.QuizId == quizId && r.CompletedAt >= fromUtc)
            .ToListAsync();
    }

    public async Task<bool> SaveNicknameAsync(Guid quizId,Guid sessionId,string nickname)
    {
    var result = await _context.QuizResults
        .SingleOrDefaultAsync(r =>
            r.QuizId == quizId &&
            r.SessionId == sessionId);

    if (result is null)
    {
        return false;
    }

    result.Nickname = nickname;

    await _context.SaveChangesAsync();

    return true;
    }
}