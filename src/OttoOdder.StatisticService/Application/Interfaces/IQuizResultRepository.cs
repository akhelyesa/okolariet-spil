using OttoOdder.StatisticService.Domain;
namespace OttoOdder.StatisticService.Application.Interfaces;

public interface IQuizResultRepository
{
    Task AddAsync(QuizResult result);
    Task<IReadOnlyList<QuizResult>> GetRecentAsync(Guid quizId, DateTime fromUtc);

    Task<bool> SaveNicknameAsync(
    Guid quizId,
    Guid sessionId,
    string nickname);
}
