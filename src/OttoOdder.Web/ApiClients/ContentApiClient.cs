using System.Net;
using System.Net.Http.Json;

namespace OttoOdder.Web.ApiClients;

public class ContentApiClient
{
    private readonly HttpClient _http;

    public ContentApiClient(HttpClient http)
    {
        _http = http;
    }

    // Liste til startskærm (Burak admin API)
    public async Task<List<QuizListItemDto>> GetAllAsync()
    {
        var quizzes = await _http.GetFromJsonAsync<List<QuizListItemDto>>("api/admin/quizzes");
        return quizzes ?? [];
    }

    // Play session (Elyesa)
    public async Task<Guid> StartSessionAsync(Guid quizId)
    {
        var response = await _http.PostAsJsonAsync(
            "api/quizsessions",
            new { quizId });
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<StartSessionResponse>();
        return body!.SessionId;
    }

    public async Task<PlayQuestionDto?> GetNextQuestionAsync(Guid sessionId)
    {
        var response = await _http.GetAsync($"api/quizsessions/{sessionId}/next-question");
        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PlayQuestionDto>();
    }

    public async Task<PlayFeedbackDto> SelectAnswerAsync(Guid sessionId, Guid questionId, Guid answerId)
    {
        var response = await _http.PostAsJsonAsync(
            $"api/quizsessions/{sessionId}/answers",
            new { questionId, answerId });
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PlayFeedbackDto>();
    }
}

public class QuizListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsActive { get; set; }
    public int Difficulty { get; set; }
}

public record StartSessionResponse(Guid SessionId);
public record PlayQuestionDto(Guid Id, string Text, List<PlayAnswerDto> Answers);
public record PlayAnswerDto(Guid Id, string Text);
public record PlayFeedbackDto(bool GuestWasRight, string RightAnswerText, string FactText);