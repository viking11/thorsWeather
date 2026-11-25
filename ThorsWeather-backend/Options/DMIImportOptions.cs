namespace ThorsWeather.Options;

public class DMIImportOptions
{
    public const string SectionName = "DMIImport";

    // Set to false to disable the scheduled import (e.g. on extra replicas sharing a database)
    public bool Enabled { get; set; } = true;

    // How often to fetch fresh observations from DMI
    public TimeSpan Interval { get; set; } = TimeSpan.FromMinutes(10);
}
