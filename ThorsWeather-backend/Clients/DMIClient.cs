using ThorsWeather.Models.Domain;
using ThorsWeather.Models.DTO;

namespace ThorsWeather.Clients;

public class DMIClient(HttpClient client) : IDMIClient
{
    public async Task<List<DMIObservationFeature>> GetWeatherData()
    {
        var data = await client.GetFromJsonAsync<DMIMeteorologicalObservationDTO>(
            "v2/metObs/collections/observation/items?period=latest-hour&parameterId=temp_dry"
        );

        if (data == null)
            throw new Exception("Unable to get data from DMI");

        return data
            .Features.Select(x => new DMIObservationFeature(
                x
            ))
            .ToList();
    }
}