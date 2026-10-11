using ThorsWeather.Models.Domain;
using ThorsWeather.Models.DTO;

namespace ThorsWeather.Clients;

public class MockDMIClient : IDMIClient
{
    public Task<List<DMIObservationFeature>> GetWeatherData()
    {
        var result = new List<DMIObservationFeature>()
        {
            new DMIObservationFeature(new Feature("Feature", "123", new Geometry("Point", [12.123, 15.123]),
                new ObservationProperties("1", 2.5, new DateTime(), "1"))
            ),
        };

        return Task.FromResult(result);
    }
}