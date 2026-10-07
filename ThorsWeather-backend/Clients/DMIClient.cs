using ThorsWeather.Models.Domain;
using ThorsWeather.Models.DTO;

namespace ThorsWeather.Clients;

public class DMIClient(HttpClient client) : IDMIClient
{
    public async Task<List<DMIObservationProperty>> GetWeatherData()
    {
        var data = await client.GetFromJsonAsync<DMIMeteorologicalObservationDTO>(
            "v2/metObs/collections/observation/items?period=latest-hour"
        );

        if (data == null)
            throw new Exception("Unable to get data from DMI");

        return data
            .Features.Select(x => new DMIObservationProperty(
                x.Properties.ParameterId,
                x.Properties.Value,
                x.Properties.Observed,
                x.Properties.StationId
            ))
            .ToList();
    }
}