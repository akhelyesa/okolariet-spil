using System.Collections.Concurrent;
using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Infrastructure.Repositories;

public class QuizSessionRepository : IQuizSessionRepository
{
    private readonly ConcurrentDictionary<Guid, QuizSession> _sessions = new();

    public Task<QuizSession?> GetAsync(Guid sessionId)
    {
        _sessions.TryGetValue(sessionId, out var session);
        return Task.FromResult(session);
    }

    public Task SaveAsync(QuizSession session)
    {
        _sessions[session.Id] = session;
        return Task.CompletedTask;
    }
}