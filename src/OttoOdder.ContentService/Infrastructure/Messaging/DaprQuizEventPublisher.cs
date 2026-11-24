using Dapr.Client;
using OttoOdder.ContentService.Application.Events;
using OttoOdder.ContentService.Application.Interfaces;

namespace OttoOdder.ContentService.Infrastructure.Messaging;

public class DaprQuizEventPublisher : IQuizEventPublisher
{
    private readonly DaprClient _dapr;

    public DaprQuizEventPublisher(DaprClient dapr)
    {
        _dapr = dapr;
    }

    public Task PublishAsync(QuizCompletedEvent quizCompleted)
    {
        return _dapr.PublishEventAsync("pubsub", "quiz-completed", quizCompleted);
    }
}