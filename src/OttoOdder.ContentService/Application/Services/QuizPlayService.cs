using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Application.Services;

public class QuizPlayService
{
    private readonly IQuizSessionRepository _sessions;
    private readonly IQuizRepository _quizzes;

    public QuizPlayService(IQuizSessionRepository sessions, IQuizRepository quizzes)
    {
        _sessions = sessions;
        _quizzes = quizzes;
    }

    public async Task<Guid> StartSessionAsync(Guid quizId)
    {
        var quiz = await _quizzes.GetByIdAsync(quizId);
        if (quiz is null || !quiz.IsActive)
        {
            throw new InvalidOperationException($"Quiz {quizId} findes ikke eller er ikke aktiv.");
        }

        var session = new QuizSession(quizId, DateTime.UtcNow);
        await _sessions.SaveAsync(session);
        return session.Id;
    }

    public async Task<Question?> GetNextQuestionAsync(Guid sessionId)
    {
        var session = await _sessions.GetAsync(sessionId);
        if (session is null)
        {
            throw new InvalidOperationException($"Session {sessionId} findes ikke.");
        }

        var quiz = await _quizzes.GetByIdAsync(session.QuizId);
        if (quiz is null)
        {
            throw new InvalidOperationException($"Quiz {session.QuizId} findes ikke");
        }

        return quiz.Questions.FirstOrDefault(q => !session.SelectedAnswers.Any(a => a.QuestionId == q.Id));
    }

    public async Task<QuestionFeedback> SelectAnswerAsync(Guid sessionId, Guid questionId, Guid answerId)
    {
        var session = await _sessions.GetAsync(sessionId);
        if (session is null)
        {
            throw new InvalidOperationException($"Session {sessionId} findes ikke");
        }

        var quiz = await _quizzes.GetByIdAsync(session.QuizId);
        if (quiz is null)
        {
            throw new InvalidOperationException($"Quiz {session.QuizId} findes ikke");
        }

        var question = quiz.Questions.FirstOrDefault(q => q.Id == questionId);
        if (question is null)
        {
            throw new InvalidOperationException($"Spørgsmål {questionId} findes ikke");
        }

        var feedback = question.GetFeedback(answerId);
        session.SelectAnswer(questionId, answerId);
        await _sessions.SaveAsync(session);
        return feedback;
    }
}