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

    [Fact]
    public void Complete_OneCorrectOutOfTwo_Returns50Percent()
    {
        var quizid = Guid.NewGuid();
        var q1 = new Question(quizid, "Q1", "Fakta 1");
        var q1Right = new Answer(q1.Id, "Rigtigt", true);   
        var q1Wrong = new Answer(q1.Id, "Forkert", false);
        q1.Answers.Add(q1Right);
        q1.Answers.Add(q1Wrong);

        var q2 = new Question(quizid, "Q2", "Fakta 2");
        var q2Right = new Answer(q2.Id, "Rigtigt", true);
        var q2Wrong = new Answer(q2.Id, "Forkert", false);
        q2.Answers.Add(q2Right);
        q2.Answers.Add(q2Wrong);

        var session = new QuizSession(quizid, DateTime.UtcNow);
        session.SelectAnswer(q1.Id, q1Right.Id);
        session.SelectAnswer(q2.Id, q2Wrong.Id);

        var score = session.Complete([q1, q2]);

        Assert.Equal(1, score.CorrectCount);
        Assert.Equal(2, score.TotalQuestions);
        Assert.Equal(50, score.Percent);
        Assert.True(session.QuizIsCompleted);
    }
}
