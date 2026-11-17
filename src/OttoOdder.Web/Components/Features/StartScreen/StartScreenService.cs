using OttoOdder.Web.Components.Features.StartScreen.Models;

namespace OttoOdder.Web.Components.Features.StartScreen;

public class StartScreenService
{
    // De to quizzer på forsiden.
    public IReadOnlyList<QuizSummary> GetQuizzes()
    {
        return
        [
            new QuizSummary
            {
                Id = Guid.NewGuid(),
                Title = "Affaldssortering",
                Description = "Find ud af, hvad der hører hvor"
            },
            new QuizSummary
            {
                Id = Guid.NewGuid(),
                Title = "Genbrug",
                Description = "Giv tingene et nyt liv"
            }
        ];
    }

    // De to informationskort på forsiden.
    public IReadOnlyList<InformationSummary> GetInformation()
    {
        return
        [
            new InformationSummary
            {
                Id = Guid.NewGuid(),
                Title = "Hvor bliver affaldet af?",
                Description = "Følg turen fra skraldespand til nyt materiale"
            },
            new InformationSummary
            {
                Id = Guid.NewGuid(),
                Title = "Hvordan sparer vi på energien?",
                Description = "Enkle ting, I kan gøre derhjemme"
            }
        ];
    }
}