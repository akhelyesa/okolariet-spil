using OttoOdder.StatisticService.Domain;
namespace OttoOdder.StatisticService.Tests;

public class ScoreCalculatorTests
{
    private readonly ScoreCalculator _calculator = new();

    [Fact]
    public void AveragePercent_70And50_Returns60()
    {
        var result = _calculator.AveragePercent([70, 50]);
        Assert.Equal(60, result);
    }

    [Fact]
    public void AveragePercent_EmptyList_ReturnsNull()
    {
        var result = _calculator.AveragePercent([]);
        Assert.Null(result);
    }

    [Fact]
    public void AveragePercent_50And51_RoundsAwayFromZero()
    {
        var result = _calculator.AveragePercent([50, 51]);
        Assert.Equal(51, result);
    }
}
