using ThorsWeather.Models.Domain;

namespace ThorsWeather.Clients;

public interface IDMIClient
{
    public Task<List<DMIObservationProperty>> GetWeatherData();
}
