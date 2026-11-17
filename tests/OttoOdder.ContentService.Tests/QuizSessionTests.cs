using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Tests;

public class QuizSessionTests
{
    [Fact]
    public void SelectAnswer_ReplacesPreviousAnswer()
    {
        // Arrange
        var session = new QuizSession(Guid.NewGuid(), DateTime.UtcNow);
        var questionId = Guid.NewGuid();
        var firstAnswer = Guid.NewGuid();
        var secondAnswer = Guid.NewGuid();

        // Act
        session.SelectAnswer(questionId, firstAnswer);
        session.SelectAnswer(questionId, secondAnswer);

        // Assert
        var saved = Assert.Single(session.SelectedAnswers);
        Assert.Equal(secondAnswer, saved.AnswerId);
    }

    [Fact]
    public void SelectAnswer_DifferentQuestions_KeepsBothAnswers()
    {
        // Arrange
        var session = new QuizSession(Guid.NewGuid(), DateTime.UtcNow);
        var firstQuestion = Guid.NewGuid();
        var secondQuestion = Guid.NewGuid();
        var firstAnswer = Guid.NewGuid();
        var secondAnswer = Guid.NewGuid();

        // Act
        session.SelectAnswer(firstQuestion, firstAnswer);
        session.SelectAnswer(secondQuestion, secondAnswer);

        // Assert
        var savedAnswers = session.SelectedAnswers;
        Assert.Equal(2, savedAnswers.Count);
        Assert.Contains(savedAnswers, a => a.QuestionId == firstQuestion && a.AnswerId == firstAnswer);
        Assert.Contains(savedAnswers, a => a.QuestionId == secondQuestion && a.AnswerId == secondAnswer);
    }
}
