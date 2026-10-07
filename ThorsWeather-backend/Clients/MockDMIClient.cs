using ThorsWeather.Models.Domain;

namespace ThorsWeather.Clients;

public class MockDMIClient : IDMIClient
{
    public Task<List<DMIObservationProperty>> GetWeatherData()
    {
        var result = new List<DMIObservationProperty>()
        {
            new DMIObservationProperty("1", 2.5, new DateTime(), "1"),
            new DMIObservationProperty("2", 5.5, new DateTime(), "2"),
        };

        return Task.FromResult(result);
    }
}
