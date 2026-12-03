using System.Net;

namespace OttoOdder.Web.ApiClients;

public class StatisticsApiClient
{
    private readonly HttpClient _http;

    public StatisticsApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<QuizStatsDto?> GetWeeklyAsync(Guid quizId)
    {
        var response = await _http.GetAsync($"api/statistics/{quizId}");
        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<QuizStatsDto>();
    }

    public async Task<WeeklyRankDto?> GetWeeklyRankAsync(
    Guid quizId,
    Guid sessionId)
    {
    using var response = await _http.GetAsync(
        $"api/statistics/{quizId}/ranking/{sessionId}");

    if (response.StatusCode == HttpStatusCode.NotFound)
    {
        return null;
    }

    response.EnsureSuccessStatusCode();

    return await response.Content
        .ReadFromJsonAsync<WeeklyRankDto>();
    }

    public async Task SaveNicknameAsync(
    Guid quizId,
    Guid sessionId,
    string nickname)
    {
    using var response = await _http.PutAsJsonAsync(
        $"api/statistics/{quizId}/ranking/{sessionId}/nickname",
        new { nickname });

    if (response.StatusCode == HttpStatusCode.Conflict)
    {
        throw new InvalidOperationException(
            "Dit resultat er ikke længere i ugens top-10.");
    }

    response.EnsureSuccessStatusCode();
    }

    public async Task<List<LeaderboardEntryDto>> GetLeaderboardAsync(
    Guid quizId)
{
    var leaderboard = await _http
        .GetFromJsonAsync<List<LeaderboardEntryDto>>(
            $"api/statistics/{quizId}/leaderboard");

    return leaderboard ?? [];
    }
}

public record QuizStatsDto(int AveragePercent, int ResultCount);

public record WeeklyRankDto(
    int Position,
    bool IsTopTen);

public record LeaderboardEntryDto(
    int Position,
    string Nickname,
    int Percent,
    DateTime CompletedAt);