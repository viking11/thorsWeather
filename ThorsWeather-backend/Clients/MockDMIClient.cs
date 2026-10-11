using ThorsWeather.Models.Domain;
using ThorsWeather.Models.DTO;

namespace ThorsWeather.Clients;

public class MockDMIClient : IDMIClient
{
    public Task<List<DMIObservationProperty>> GetWeatherData()
    {
        var result = new List<DMIObservationProperty>()
        {
            new DMIObservationProperty(new Feature("Feature", "123", new Geometry("Point", [12.123, 15.123]),
                new ObservationProperties("1", 2.5, new DateTime(), "1"))
            ),
        };

        return Task.FromResult(result);
    }
}