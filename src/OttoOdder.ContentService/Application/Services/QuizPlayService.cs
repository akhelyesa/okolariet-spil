using OttoOdder.ContentService.Application.Events;
using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Application.Services;

public class QuizPlayService
{
    private readonly IQuizSessionRepository _sessions;
    private readonly IQuizRepository _quizzes;
    private readonly IQuizEventPublisher _events;

    public QuizPlayService(IQuizSessionRepository sessions, IQuizRepository quizzes, IQuizEventPublisher events)
    {
        _sessions = sessions;
        _quizzes = quizzes;
        _events = events;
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

    public async Task<Question?> GetNextQuestionAsync(Guid sessionId) =>
        (await GetNextQuestionProgressAsync(sessionId)).Question;

    public async Task<QuizQuestionProgress> GetNextQuestionProgressAsync(Guid sessionId)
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

        var answeredIds = session.SelectedAnswers.Select(a => a.QuestionId).ToHashSet();
        var answeredCount = quiz.Questions.Count(q => answeredIds.Contains(q.Id));
        var question = quiz.Questions.FirstOrDefault(q => !answeredIds.Contains(q.Id));
        return new QuizQuestionProgress(question, quiz.Questions.Count, answeredCount);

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

    public async Task<QuizScore> CompleteAsync(Guid sessionId)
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

        var score = session.Complete(quiz.Questions);
        await _sessions.SaveAsync(session);

        try 
        {
            await _events.PublishAsync(new QuizCompletedEvent
            {
                SessionId = session.Id,
                QuizId = session.QuizId,
                CorrectCount = score.CorrectCount,
                TotalQuestions = score.TotalQuestions,
                Percent = score.Percent,
                CompletedAt = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fejl ved publicering af QuizCompletedEvent: {ex.Message}");
            Console.WriteLine($"Fejl detaljer: {ex}");
            // Statistik er nede, men gæsten skal stadig se sin score
        }
        return score;
    }
}
public record QuizQuestionProgress(Question? Question, int TotalQuestions, int AnsweredCount);
