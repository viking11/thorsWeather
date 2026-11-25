using Microsoft.EntityFrameworkCore;
using ThorsWeather.Clients;
using ThorsWeather.Models;

namespace ThorsWeather.Services;

public class DMIImportService(
    DMIContext context,
    IDMIClient dmiClient,
    ILogger<DMIImportService> logger
)
{
    /// <summary>
    /// Fetches the latest hour of observations from DMI and replaces the stored data
    /// with the newest observation per station. Returns the number of stations stored.
    /// </summary>
    public async Task<int> ImportLatestAsync(CancellationToken ct)
    {
        var data = await dmiClient.GetWeatherData();

        if (data.Count == 0)
        {
            logger.LogWarning("DMI returned no observations, keeping existing data");
            return 0;
        }

        var latestPerStation = data.GroupBy(x => x.Properties.StationId)
            .Select(g => g.MaxBy(x => x.Properties.Observed)!)
            .ToList();

        await using var transaction = await context.Database.BeginTransactionAsync(ct);

        await context.ObservationProperties.ExecuteDeleteAsync(ct);
        context.ObservationProperties.AddRange(latestPerStation);
        await context.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);

        logger.LogInformation(
            "Imported latest observations for {StationCount} stations",
            latestPerStation.Count
        );

        return latestPerStation.Count;
    }
}
