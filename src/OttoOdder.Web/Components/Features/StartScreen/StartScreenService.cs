using OttoOdder.Web.ApiClients;
using OttoOdder.Web.ApiClients.DTO.QuizDto;
using OttoOdder.Web.Components.Features.StartScreen.Models;

namespace OttoOdder.Web.Components.Features.StartScreen;

public class StartScreenService
{
    private readonly ContentApiClient _contentApi;

    public StartScreenService(ContentApiClient contentApi)
    {
        _contentApi = contentApi;
    }

    // only active quizzes, max 4 for the start screen layout.
    public List<QuizSummary> SelectQuizzesForStartScreen(List<QuizListItemDto> allQuizzes)
    {
        return allQuizzes
            .Where(q => q.IsActive)
            .Take(4)
            .Select(q => new QuizSummary
            {
                Id = q.Id,
                Title = q.Title,
                Description = ""
            })
            .ToList();
    }

    public async Task<List<QuizSummary>> GetQuizzesAsync()
    {
        var allQuizzes = await _contentApi.GetAllAsync();
        return SelectQuizzesForStartScreen(allQuizzes);
    }

    public IReadOnlyList<InformationSummary> GetInformation()
    {
        return
        [
            new InformationSummary
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Title = "Hvor bliver affaldet af?",
                Description = "Følg turen fra skraldespand til nyt materiale"
            },
            new InformationSummary
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Title = "Hvordan sparer vi på energien?",
                Description = "Enkle ting, I kan gøre derhjemme"
            }
        ];
    }
}