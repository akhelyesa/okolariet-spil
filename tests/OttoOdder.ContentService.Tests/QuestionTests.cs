using OttoOdder.ContentService.Domain;

namespace OttoOdder.ContentService.Tests;

public class QuestionTests
{
    [Fact]
    public void GetFeedback_WrongChoice_GuestWasRightIsFalse()
    {
        var question = new Question(Guid.NewGuid(), "Hvad er genbrug?", "Genbrug er at bruge tingen igen");
        var right = new Answer(question.Id, "Bruge tingen igen", true);
        var wrong = new Answer(question.Id, "Smide i naturen", false);
        question.Answers.Add(right);
        question.Answers.Add(wrong);

        var feedback = question.GetFeedback(wrong.Id);

        Assert.False(feedback.GuestWasRight);
        Assert.Equal(right.Text, feedback.RightAnswerText);
        Assert.Equal("Genbrug er at bruge tingen igen", feedback.FactText);
    }
}