namespace OttoOdder.StatisticService.Domain;

public class ScoreCalculator
{
    public int? AveragePercent(IReadOnlyList<int> percents)
    {
        if (percents.Count == 0)
        {
            return null;
        }

        return (int)Math.Round(percents.Average(), MidpointRounding.AwayFromZero);
    }
}
