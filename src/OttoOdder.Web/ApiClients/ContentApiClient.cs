using System.Net;
using System.Net.Http.Json;
using OttoOdder.Web.Models;
using System.Net.Http.Headers;
using OttoOdder.Web.Services;

namespace OttoOdder.Web.ApiClients;

public class ContentApiClient
{
    private readonly HttpClient _http;
    private readonly AdminSession _session;

    public ContentApiClient(HttpClient http, AdminSession session)
    {
        _http = http;
        _session = session;
    }

    // Liste til startskærm (Burak admin API)
    public async Task<List<QuizListItemDto>> GetAllAsync()
    {
        var quizzes = await _http.GetFromJsonAsync<List<QuizListItemDto>>("api/quizzes");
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

    public async Task<PlayScoreDto> CompleteSessionAsync(Guid sessionId) 
    {
        var response = await _http.PostAsync(
            $"api/quizsessions/{sessionId}/complete",
            null);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PlayScoreDto>();
    }

    public async Task<List<QuizSummaryDto>> GetAllQuizzesAsync()
    {
        SetAdminToken();
        var quizzes = await _http.GetFromJsonAsync<List<QuizSummaryDto>>("api/admin/quizzes");

        return quizzes ?? []; // ?? [] betyder at den returnerer en tom liste, hvis værdien er null.
    }

    public async Task<QuizFormModel?> GetQuizAsync(Guid id)
    {
        SetAdminToken();
        using var response = await _http.GetAsync($"api/admin/quizzes/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<QuizFormModel>();
    }

    public async Task CreateQuizAsync(QuizFormModel quiz)
    {
        SetAdminToken();
        using var response = await _http.PostAsJsonAsync(
        "api/admin/quizzes",
        quiz);

    await CheckResponseAsync(response);
    }

public async Task UpdateQuizAsync(Guid id, QuizFormModel quiz)
    {
        SetAdminToken();
    using var response = await _http.PutAsJsonAsync(
        $"api/admin/quizzes/{id}",
        quiz);

    await CheckResponseAsync(response);
    }

    public async Task<List<InfoPageSummaryDto>> GetAllInfoPagesAsync()
    {
        SetAdminToken();
        var pages = await _http.GetFromJsonAsync<List<InfoPageSummaryDto>>(
            "api/admin/infopages");
        return pages ?? [];
    }
  
    public async Task<InfoPageFormModel?> GetInfoPageAsync(Guid id)
    {
        SetAdminToken();
        using var response = await _http.GetAsync($"api/admin/infopages/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<InfoPageFormModel>();
    }
  
    public async Task CreateInfoPageAsync(InfoPageFormModel page)
    {
        SetAdminToken();
        using var response = await _http.PostAsJsonAsync("api/admin/infopages", page);
        await CheckResponseAsync(response);
    }
  
    public async Task UpdateInfoPageAsync(Guid id, InfoPageFormModel page)
    {
        SetAdminToken();
        using var response = await _http.PutAsJsonAsync($"api/admin/infopages/{id}", page);
        await CheckResponseAsync(response);
    }
  
    public async Task DeleteInfoPageAsync(Guid id)
    {
        SetAdminToken();
        using var response = await _http.DeleteAsync($"api/admin/infopages/{id}");
        await CheckResponseAsync(response);
    }
  
    public async Task<List<InfoPageFormModel>> GetPublicInfoPagesAsync()
    {
        var pages = await _http.GetFromJsonAsync<List<InfoPageFormModel>>("api/infopages");
        return pages ?? [];
    }

    public async Task<List<WasteHierarchySummaryDto>> GetAllWasteHierarchiesAsync()
    {
        SetAdminToken();
        var pages = await _http.GetFromJsonAsync<List<WasteHierarchySummaryDto>>(
            "api/admin/waste-hierarchy");
        return pages ?? [];
    }

    public async Task<WasteHierarchyFormModel?> GetWasteHierarchyAsync(Guid id)
    {
        SetAdminToken();
        using var response = await _http.GetAsync($"api/admin/waste-hierarchy/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<WasteHierarchyFormModel>();
    }

    public async Task CreateWasteHierarchyAsync(WasteHierarchyFormModel hierarchy)
    {
        SetAdminToken();
        using var response = await _http.PostAsJsonAsync("api/admin/waste-hierarchy", hierarchy);
        await CheckResponseAsync(response);
    }

    public async Task UpdateWasteHierarchyAsync(Guid id, WasteHierarchyFormModel hierarchy)
    {
        SetAdminToken();
        using var response = await _http.PutAsJsonAsync(
            $"api/admin/waste-hierarchy/{id}",
            hierarchy);
        await CheckResponseAsync(response);
    }

    public async Task<List<WasteHierarchyFormModel>> GetPublicWasteHierarchiesAsync()
    {
        var pages = await _http.GetFromJsonAsync<List<WasteHierarchyFormModel>>("api/waste-hierarchy");
        return pages ?? [];
    }
  
public async Task DeleteQuizAsync(Guid id)
{
    SetAdminToken();
    using var response = await _http.DeleteAsync($"api/admin/quizzes/{id}");
    await CheckResponseAsync(response);
}
  
private static async Task CheckResponseAsync(
    HttpResponseMessage response)
{
    if (response.StatusCode == HttpStatusCode.BadRequest)
    {
        var message = await response.Content.ReadAsStringAsync();

        throw new ArgumentException(message);
    }

    if (response.StatusCode == HttpStatusCode.Conflict)
    {
        var message = await response.Content.ReadAsStringAsync();

        throw new HttpRequestException(
            message,
            null,
            response.StatusCode);
    }

    response.EnsureSuccessStatusCode();
}
  
private void SetAdminToken()
{
    _http.DefaultRequestHeaders.Authorization =
        string.IsNullOrWhiteSpace(_session.AccessToken)
            ? null
            : new AuthenticationHeaderValue(
                "Bearer",
                _session.AccessToken);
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
public record PlayQuestionDto(Guid Id, string Text, List<PlayAnswerDto> Answers, int TotalQuestions = 0, int QuestionNumber = 0);
public record PlayAnswerDto(Guid Id, string Text);
public record PlayFeedbackDto(bool GuestWasRight, string RightAnswerText, string FactText);
public record PlayScoreDto(int CorrectCount, int TotalQuestions, int Percent);
