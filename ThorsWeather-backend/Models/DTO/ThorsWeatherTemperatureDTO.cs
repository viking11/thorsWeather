using ThorsWeather.Models.Domain;

namespace ThorsWeather.Models.DTO;

public class ThorsWeatherTemperatureDTO
{
    public double Value { get; set; }
    public DateTime Observed { get; set; }

    public ThorsWeatherTemperatureDTO(DMIObservationFeature feature)
    {
        Value = feature.Properties.Value;
        Observed = feature.Properties.Observed;
    }
}