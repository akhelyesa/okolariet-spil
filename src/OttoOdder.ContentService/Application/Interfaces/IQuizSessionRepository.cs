using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Application.Interfaces;

public interface IQuizSessionRepository
{
    Task<QuizSession?> GetAsync(Guid sessionId);
    Task SaveAsync(QuizSession session);
}