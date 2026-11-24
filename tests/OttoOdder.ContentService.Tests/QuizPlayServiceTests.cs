using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.Application.Events;
using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Tests;

public class QuizPlayServiceTests
{
    [Fact]
    public async Task SelectAnswerAsync_SavesSelectedAnswer()
    {
        // Arrange
        var quizzes = new FakeQuizRepository();
        var quiz = new Quiz("Affald", true, DifficultyLevel.Easy);  
        var question = new Question(quiz.Id, "Hvad er genbrug?", "Genbrug er at bruge tingen igen");
        var right = new Answer(question.Id, "Bruge tingen igen", true);
        var wrong = new Answer(question.Id, "Smide i naturen", false);
        question.Answers.Add(right);
        question.Answers.Add(wrong);
        quiz.Questions.Add(question);
        quizzes.Quizzes.Add(quiz.Id, quiz);
        
        var repository = new FakeQuizSessionRepository();
        var session = new QuizSession(quiz.Id, DateTime.UtcNow);
        repository.Sessions.Add(session.Id, session);
        var service = new QuizPlayService(repository, quizzes, new FakeQuizEventPublisher());

        // Act
        await service.SelectAnswerAsync(session.Id, question.Id, wrong.Id);

        // Assert
        Assert.True(repository.WasSaved);       
        var saved = Assert.Single(session.SelectedAnswers);
        Assert.Equal(wrong.Id, saved.AnswerId);
    }

    [Fact]
    public async Task SelectAnswerAsync_UnknownSession_Throws()
    {
        // Arrange
        var repository = new FakeQuizSessionRepository();
        var service = new QuizPlayService(repository, new FakeQuizRepository(), new FakeQuizEventPublisher());

        // Act + Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SelectAnswerAsync(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public async Task StartSessionAsync_SavesNewSession()
    {
        // Arrange
        var repository = new FakeQuizSessionRepository();
        var quizzes = new FakeQuizRepository();
        var quiz = new Quiz("Affald", true, DifficultyLevel.Easy);
        quizzes.Quizzes.Add(quiz.Id, quiz);
        var service = new QuizPlayService(repository, quizzes, new FakeQuizEventPublisher());
        var quizId = quiz.Id;

        // Act
        var sessionId = await service.StartSessionAsync(quizId);

        // Assert
        Assert.True(repository.WasSaved);
        Assert.NotEqual(Guid.Empty, sessionId);

        var session = await repository.GetAsync(sessionId);
        Assert.NotNull(session);
        Assert.Equal(quizId, session.QuizId);
    }

    [Fact]
    public async Task StartSessionAsync_InactiveQuiz_Throws()
    {
        // Arrange
        var quizzes = new FakeQuizRepository();
        var quiz = new Quiz("Affald", false, DifficultyLevel.Easy);
        quizzes.Quizzes.Add(quiz.Id, quiz);
        var service = new QuizPlayService(new FakeQuizSessionRepository(), quizzes, new FakeQuizEventPublisher());

        // Act + Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.StartSessionAsync(quiz.Id));
    }

    [Fact]
    public async Task GetNextQuestionAsync_ReturnsFirstUnansweredQuestion()
    {
        // Arrange
        var quizzes = new FakeQuizRepository();
        var quiz = new Quiz("Affald", true, DifficultyLevel.Easy);
        var first = new Question(quiz.Id, "Spørgsmål 1", "Fakta 1");
        var second = new Question(quiz.Id, "Spørgsmål 2", "Fakta 2");
        quiz.Questions.Add(first);
        quiz.Questions.Add(second);
        quizzes.Quizzes.Add(quiz.Id, quiz);

        var sessions = new FakeQuizSessionRepository();
        var session = new QuizSession(quiz.Id, DateTime.UtcNow);
        session.SelectAnswer(first.Id, Guid.NewGuid());
        sessions.Sessions.Add(session.Id, session);

        var service = new QuizPlayService(sessions, quizzes, new FakeQuizEventPublisher());

        // Act
        var next = await service.GetNextQuestionAsync(session.Id);

        // Assert
        Assert.NotNull(next);
        Assert.Equal(second.Id, next.Id);
    }

    [Fact]
    public async Task GetNextQuestionAsync_AllAnswered_ReturnsNull()
    {
        // Arrange
        var quizzes = new FakeQuizRepository();
        var quiz = new Quiz("Affald", true, DifficultyLevel.Easy);
        var first = new Question(quiz.Id, "Spørgsmål 1", "Fakta 1");
        var second = new Question(quiz.Id, "Spørgsmål 2", "Fakta 2");
        quiz.Questions.Add(first);
        quiz.Questions.Add(second);
        quizzes.Quizzes.Add(quiz.Id, quiz);

        var sessions = new FakeQuizSessionRepository();
        var session = new QuizSession(quiz.Id, DateTime.UtcNow);
        session.SelectAnswer(first.Id, Guid.NewGuid());
        session.SelectAnswer(second.Id, Guid.NewGuid());
        sessions.Sessions.Add(session.Id, session);

        var service = new QuizPlayService(sessions, quizzes, new FakeQuizEventPublisher());

        // Act
        var next = await service.GetNextQuestionAsync(session.Id);

        // Assert
        Assert.Null(next);
    }

    [Fact]
    public async Task SelectAnswerAsync_WrongChoice_ReturnsFeedback()
    {
        // Arrange
        var quizzes = new FakeQuizRepository();
        var quiz = new Quiz("Affald", true, DifficultyLevel.Easy);
        var question = new Question(quiz.Id, "Hvad er genbrug?", "Genbrug er at bruge tingen igen");
        var right = new Answer(question.Id, "Bruge tingen igen", true);
        var wrong = new Answer(question.Id, "Smide i naturen", false);
        question.Answers.Add(right);
        question.Answers.Add(wrong);
        quiz.Questions.Add(question);
        quizzes.Quizzes.Add(quiz.Id, quiz);

        var sessions = new FakeQuizSessionRepository();
        var session = new QuizSession(quiz.Id, DateTime.UtcNow);
        sessions.Sessions.Add(session.Id, session);

        var service = new QuizPlayService(sessions, quizzes, new FakeQuizEventPublisher());

        // Act
        var feedback = await service.SelectAnswerAsync(session.Id, question.Id, wrong.Id);

        // Assert
        Assert.False(feedback.GuestWasRight);
        Assert.Equal(right.Text, feedback.RightAnswerText);
        Assert.Equal(question.FactText, feedback.FactText);
    }

    [Fact]
    public async Task CompleteAsync_AllAnswered_ReturnsScore()
    {
        // Arrange
        var quizzes = new FakeQuizRepository();
        var quiz = new Quiz("Affald", true, DifficultyLevel.Easy);
        var question = new Question(quiz.Id, "Hvad er genbrug?", "Genbrug er at bruge tingen igen");
        var right = new Answer(question.Id, "Bruge tingen igen", true);
        var wrong = new Answer(question.Id, "Smide i naturen", false);
        question.Answers.Add(right);
        question.Answers.Add(wrong);
        quiz.Questions.Add(question);
        quizzes.Quizzes.Add(quiz.Id, quiz);

        var sessions = new FakeQuizSessionRepository();
        var session = new QuizSession(quiz.Id, DateTime.UtcNow);
        session.SelectAnswer(question.Id, right.Id);
        sessions.Sessions.Add(session.Id, session);
        var service = new QuizPlayService(sessions, quizzes, new FakeQuizEventPublisher());

        // Act
        var score = await service.CompleteAsync(session.Id);

        // Assert
        Assert.Equal(1, score.CorrectCount);
        Assert.Equal(1, score.TotalQuestions);
        Assert.Equal(100, score.Percent);
        Assert.True(session.QuizIsCompleted);
        Assert.True(sessions.WasSaved);
    }

    private class FakeQuizEventPublisher : IQuizEventPublisher
    {
        public Task PublishAsync(QuizCompletedEvent quizCompleted)
        {
            return Task.CompletedTask;
        }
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
            Sessions[session.Id] = session;
            WasSaved = true;
            return Task.CompletedTask;
        }
    }

    private class FakeQuizRepository : IQuizRepository
    {
        public Dictionary<Guid, Quiz> Quizzes { get; } = new();

        public Task<Quiz?> GetByIdAsync(Guid quizId)
        {
            Quizzes.TryGetValue(quizId, out var quiz);
            return Task.FromResult(quiz);
        }

        public Task<List<Quiz>> GetAllAsync() => Task.FromResult(Quizzes.Values.ToList());
        public Task AddAsync(Quiz quiz) => throw new NotImplementedException();
        public Task UpdateAsync(Quiz quiz) => throw new NotImplementedException();
        public Task DeleteAsync(Guid id) => throw new NotImplementedException();
    }
}