using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using OttoOdder.ContentService.API.Controllers;
using OttoOdder.ContentService.API.DTOs;
using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Tests;

public class QuizProgressTests
{
    [Theory]
    [InlineData(1, 0)]
    [InlineData(5, 0)]
    [InlineData(5, 2)]
    [InlineData(15, 14)]
    public async Task NextQuestionReportsRealTotalAndPosition(int total, int answered)
    {
        var (service, quiz, session) = Create(total);
        foreach (var question in quiz.Questions.Take(answered))
            session.SelectAnswer(question.Id, Guid.NewGuid());

        var result = await new QuizSessionsController(service).GetNextQuestion(session.Id);
        var dto = Assert.IsType<PlayQuestionDto>(Assert.IsType<OkObjectResult>(result.Result).Value);
        Assert.Equal(total, dto.TotalQuestions);
        Assert.Equal(answered + 1, dto.QuestionNumber);
        Assert.Equal(quiz.Questions[answered].Id, dto.Id);
    }

    [Fact]
    public async Task ReplacingAnswerAndObsoleteQuestionDoNotInflateProgress()
    {
        var (service, quiz, session) = Create(3);
        session.SelectAnswer(quiz.Questions[0].Id, Guid.NewGuid());
        session.SelectAnswer(quiz.Questions[0].Id, Guid.NewGuid());
        session.SelectAnswer(Guid.NewGuid(), Guid.NewGuid());
        var progress = await service.GetNextQuestionProgressAsync(session.Id);
        Assert.Equal(1, progress.AnsweredCount);
        Assert.Equal(3, progress.TotalQuestions);
        Assert.Equal(quiz.Questions[1].Id, progress.Question!.Id);
    }

    [Fact]
    public async Task CompletedQuizStillReturnsNoContent()
    {
        var (service, quiz, session) = Create(1);
        session.SelectAnswer(quiz.Questions[0].Id, Guid.NewGuid());
        var result = await new QuizSessionsController(service).GetNextQuestion(session.Id);
        Assert.IsType<NoContentResult>(result.Result);
    }

    private static (QuizPlayService, Quiz, QuizSession) Create(int total)
    {
        var quiz = new Quiz("Testquiz", true, DifficultyLevel.Easy);
        for (var i = 0; i < total; i++) quiz.Questions.Add(new Question(quiz.Id, $"Spørgsmål {i + 1}", "Fakta"));
        var session = new QuizSession(quiz.Id, DateTime.UtcNow);
        var sessions = Substitute.For<IQuizSessionRepository>();
        sessions.GetAsync(session.Id).Returns(session);
        var quizzes = Substitute.For<IQuizRepository>();
        quizzes.GetByIdAsync(quiz.Id).Returns(quiz);
        return (new QuizPlayService(sessions, quizzes, Substitute.For<IQuizEventPublisher>()), quiz, session);
    }
}
