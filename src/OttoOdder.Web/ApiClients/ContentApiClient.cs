using System.Net;
using System.Net.Http.Json;
using OttoOdder.Web.ApiClients.DTO.QuizDto;

namespace OttoOdder.Web.ApiClients;

public class ContentApiClient
{
    private readonly HttpClient _http;

    public ContentApiClient(HttpClient http)
    {
        _http = http;
    }

    // Erjon
    public async Task<List<QuizListItemDto>> GetAllAsync()
    {
        var quizzes = await _http.GetFromJsonAsync<List<QuizListItemDto>>("api/admin/quizzes");
        return quizzes ?? [];
    }

    // Erjon
    public async Task<QuizResponseDto?> GetByIdAsync(Guid id)
    {
        var response = await _http.GetAsync($"api/admin/quizzes/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<QuizResponseDto>();
    }

    // Elyesa
    public async Task<Guid> StartSessionAsync(Guid quizId)
    {
        var response = await _http.PostAsJsonAsync(
            "api/quizsessions",
            new { quizId });
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<StartSessionResponse>();
        return body!.SessionId;
    }

    // Elyesa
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

    // Elyesa
    public async Task SelectAnswerAsync(Guid sessionId, Guid questionId, Guid answerId)
    {
        var response = await _http.PostAsJsonAsync(
            $"api/quizsessions/{sessionId}/answers",
            new { questionId, answerId });
        response.EnsureSuccessStatusCode();
    }
}

// Elyesa
public record StartSessionResponse(Guid SessionId);
public record PlayQuestionDto(Guid Id, string Text, List<PlayAnswerDto> Answers);
public record PlayAnswerDto(Guid Id, string Text);