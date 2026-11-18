using OttoOdder.ContentService.Application.Interfaces;

namespace OttoOdder.ContentService.Application.Services;

public class QuizPlayService
{
    private readonly IQuizSessionRepository _sessions;

    public QuizPlayService(IQuizSessionRepository sessions)
    {
        _sessions = sessions;
    }

    public async Task SelectAnswerAsync(Guid sessionId, Guid questionId, Guid answerId)
    {
        var session = await _sessions.GetAsync(sessionId);
        if (session is null)
        {
            throw new InvalidOperationException($"Session {sessionId} findes ikke.");
        }

        session.SelectAnswer(questionId, answerId);
        await _sessions.SaveAsync(session);
    }
}