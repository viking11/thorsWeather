using Microsoft.Extensions.Options;
using ThorsWeather.Options;

namespace ThorsWeather.Services;

/// <summary>
/// Runs the DMI import once at startup and then on a fixed interval.
/// </summary>
public class DMIImportWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<DMIImportOptions> options,
    ILogger<DMIImportWorker> logger
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        var settings = options.Value;

        if (!settings.Enabled)
        {
            logger.LogInformation("Scheduled DMI import is disabled");
            return;
        }

        logger.LogInformation("Scheduled DMI import running every {Interval}", settings.Interval);

        await RunImportAsync(ct);

        using var timer = new PeriodicTimer(settings.Interval);

        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                await RunImportAsync(ct);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Application is shutting down
        }
    }

    private async Task RunImportAsync(CancellationToken ct)
    {
        try
        {
            // DMIContext is scoped, so each run gets its own scope
            await using var scope = scopeFactory.CreateAsyncScope();
            var importService = scope.ServiceProvider.GetRequiredService<DMIImportService>();
            await importService.ImportLatestAsync(ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Log and keep the schedule alive, so one DMI outage doesn't stop future imports
            logger.LogError(ex, "Scheduled DMI import failed");
        }
    }
}
