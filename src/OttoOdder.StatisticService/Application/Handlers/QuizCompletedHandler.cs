using OttoOdder.StatisticService.Application.Events;
using OttoOdder.StatisticService.Application.Interfaces;
using OttoOdder.StatisticService.Domain;

namespace OttoOdder.StatisticService.Application.Handlers;

public class QuizCompletedHandler
{
    private readonly IQuizResultRepository _results;

    public QuizCompletedHandler(IQuizResultRepository results)
    {
        _results = results;
    }

    public Task HandleAsync(QuizCompletedEvent quizCompleted)
    {
        var result = new QuizResult(quizCompleted.QuizId, quizCompleted.CorrectCount, quizCompleted.TotalQuestions, quizCompleted.Percent, quizCompleted.CompletedAt)
        {
            SessionId = quizCompleted.SessionId
        };
        return _results.AddAsync(result);
    }
}
