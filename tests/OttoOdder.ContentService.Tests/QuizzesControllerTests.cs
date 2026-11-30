using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using OttoOdder.ContentService.API.Controllers;
using OttoOdder.ContentService.API.DTOs;
using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Tests;

public class QuizzesControllerTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Create_TwoNewQuestions_AssignsDistinctIdsAndCanBeUpdated(bool isActive)
    {
        var repository = Substitute.For<IQuizRepository>();
        Quiz? saved = null;
        repository.AddAsync(Arg.Do<Quiz>(quiz => saved = quiz))
            .Returns(Task.CompletedTask);
        repository.UpdateAsync(Arg.Any<Quiz>()).Returns(Task.CompletedTask);
        var controller = new QuizzesController(new QuizService(repository));
        var dto = new SaveQuizDto
        {
            Title = "Sortering",
            IsActive = isActive,
            Difficulty = DifficultyLevel.Easy,
            Questions = [NewQuestion(), NewQuestion()]
        };

        Assert.IsType<CreatedAtActionResult>(await controller.Create(dto));
        Assert.NotNull(saved);
        Assert.Equal(isActive, saved.IsActive);
        Assert.Equal(2, saved.Questions.Select(question => question.Id).Distinct().Count());
        Assert.All(saved.Questions, question =>
        {
            Assert.NotEqual(Guid.Empty, question.Id);
            Assert.Equal(saved.Id, question.QuizId);
            Assert.All(question.Answers, answer => Assert.Equal(question.Id, answer.QuestionId));
        });

        var update = new SaveQuizDto
        {
            Title = saved.Title,
            IsActive = !isActive,
            Difficulty = saved.Difficulty,
            Questions = saved.Questions.Select(question => new SaveQuestionDto
            {
                Id = question.Id,
                Text = question.Text,
                FactText = question.FactText,
                RowVersion = question.RowVersion,
                Answers = question.Answers.Select(answer => new SaveAnswerDto
                {
                    Id = answer.Id,
                    Text = answer.Text,
                    IsCorrect = answer.IsCorrect
                }).ToList()
            }).ToList()
        };

        Assert.IsType<NoContentResult>(await controller.Update(saved.Id, update));
        await repository.Received(1).UpdateAsync(Arg.Is<Quiz>(quiz =>
            quiz.Id == saved.Id && quiz.IsActive == !isActive &&
            quiz.Questions.Select(question => question.Id)
                .SequenceEqual(saved.Questions.Select(question => question.Id))));
    }

    private static SaveQuestionDto NewQuestion() => new()
    {
        Text = "Hvad kan du gøre med legetøj, der stadig virker?",
        FactText = "Legetøj kan få en ny ejer og blive brugt igen.",
        Answers =
        [
            new SaveAnswerDto { Text = "Give det videre", IsCorrect = true },
            new SaveAnswerDto { Text = "Smide det ud", IsCorrect = false }
        ]
    };
}
