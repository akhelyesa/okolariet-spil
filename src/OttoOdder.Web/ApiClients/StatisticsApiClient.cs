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
}

public record QuizStatsDto(int AveragePercent, int ResultCount);