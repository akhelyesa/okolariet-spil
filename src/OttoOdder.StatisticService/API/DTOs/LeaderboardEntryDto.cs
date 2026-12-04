namespace OttoOdder.StatisticService.API.DTOs;

public record LeaderboardEntryDto(
    int Position,
    string Nickname,
    int Percent,
    DateTime CompletedAt);