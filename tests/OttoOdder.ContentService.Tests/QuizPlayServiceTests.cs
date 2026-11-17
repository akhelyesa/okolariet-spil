using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Tests;

public class QuizPlayServiceTests
{
    [Fact]
    public async Task SelectAnswerAsync_SavesSelectedAnswer()
    {
        // Arrange
        var repository = new FakeQuizSessionRepository();
        var session = new QuizSession(Guid.NewGuid(), DateTime.UtcNow);
        repository.Sessions.Add(session.Id, session);
        var service = new QuizPlayService(repository);
        var questionId = Guid.NewGuid();
        var answerId = Guid.NewGuid();

        // Act
        await service.SelectAnswerAsync(session.Id, questionId, answerId);

        // Assert
        Assert.True(repository.WasSaved);
        var saved = Assert.Single(session.SelectedAnswers);
        Assert.Equal(answerId, saved.AnswerId);
    }

    [Fact]
    public async Task SelectAnswerAsync_UnknownSession_Throws()
    {
        // Arrange
        var repository = new FakeQuizSessionRepository();
        var service = new QuizPlayService(repository);

        // Act + Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SelectAnswerAsync(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()));
    }

    private class FakeQuizSessionRepository : IQuizSessionRepository
    {
        public Dictionary<Guid, QuizSession> Sessions { get; } = new();
        public bool WasSaved { get; private set; }

        public Task<QuizSession?> GetAsync(Guid sessionId)
        {
            Sessions.TryGetValue(sessionId, out var session);
            return Task.FromResult(session);
        }

        public Task SaveAsync(QuizSession session)
        {
            WasSaved = true;
            return Task.CompletedTask;
        }
    }
}