using ThorsWeather.Models.Domain;
using ThorsWeather.Models.DTO;

namespace ThorsWeather.Clients;

public class DMIClient(HttpClient client) : IDMIClient
{
    public async Task<List<DMIObservationProperty>> GetWeatherData()
    {
        var data = await client.GetFromJsonAsync<DMIMeteorologicalObservationDTO>(
            "v2/metObs/collections/observation/items"
        );

        if (data == null)
            throw new Exception("fejlbeskeden");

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
