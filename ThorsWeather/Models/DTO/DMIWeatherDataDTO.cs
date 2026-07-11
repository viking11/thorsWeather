namespace ThorsWeather.Models.DTO;

public class DMIWeatherDataDTO
{
    public string? ParameterId { get; set; }
    public double Value { get; set; }
    public DateTime Observed { get; set; }
    public string? StationId { get; set; }
}
