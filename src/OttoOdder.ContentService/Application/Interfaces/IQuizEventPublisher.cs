using OttoOdder.ContentService.Application.Events;

namespace OttoOdder.ContentService.Application.Interfaces;

public interface IQuizEventPublisher
{
    Task PublishAsync(QuizCompletedEvent quizCompleted);
}
