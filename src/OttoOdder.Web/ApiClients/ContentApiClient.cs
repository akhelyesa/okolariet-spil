using System.Net;
using System.Net.Http.Json;
using OttoOdder.Web.Models;

namespace OttoOdder.Web.ApiClients;

public class ContentApiClient
{
    private readonly HttpClient _http;

    public ContentApiClient(HttpClient http)
    {
        _http = http;
    }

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

    public async Task SelectAnswerAsync(Guid sessionId, Guid questionId, Guid answerId)
    {
        var response = await _http.PostAsJsonAsync(
            $"api/quizsessions/{sessionId}/answers",
            new { questionId, answerId });
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<QuizSummaryDto>> GetAllQuizzesAsync()
    {
        var quizzes = await _http.GetFromJsonAsync<List<QuizSummaryDto>>("api/admin/quizzes");

        return quizzes ?? []; // ?? [] betyder at den returnerer en tom liste, hvis værdien er null.
    }

}

public record StartSessionResponse(Guid SessionId);
public record PlayQuestionDto(Guid Id, string Text, List<PlayAnswerDto> Answers);
public record PlayAnswerDto(Guid Id, string Text);