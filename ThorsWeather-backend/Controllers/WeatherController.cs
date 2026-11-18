using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThorsWeather.Models;
using ThorsWeather.Models.DTO;

namespace ThorsWeather.Controllers;

public class GeoPoint
{
    public double longitude { get; set; }
    public double latitude { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class WeatherController(DMIContext context) : ControllerBase
{
    static double HaversineKm(double[] coords, double[] stationCoords)
    {
        var lat1 = coords[0];
        var lon1 = coords[1];
        var lat2 = stationCoords[0];
        var lon2 = stationCoords[1];
        const double R = 6371;
        double dLat = (lat2 - lat1) * Math.PI / 180;
        double dLon = (lon2 - lon1) * Math.PI / 180;
        double a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
            + Math.Cos(lat1 * Math.PI / 180)
                * Math.Cos(lat2 * Math.PI / 180)
                * Math.Sin(dLon / 2)
                * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    [HttpGet("getWeatherDataForCoordinates")]
    public async Task<ActionResult<ThorsWeatherTemperatureDTO>> GetWeatherDataForCoordinates(
        [FromQuery] GeoPoint geoPoint
    )
    {
        if (
            geoPoint.longitude < -180
            || geoPoint.longitude > 180
            || geoPoint.latitude < -90
            || geoPoint.latitude > 90
        )
            return BadRequest("coordinates exceed maximum or minimum");

        var weatherStations = await context.ObservationProperties.ToListAsync();

        var closestStation = weatherStations
            .OrderBy(
                (station) =>
                    HaversineKm(
                        [geoPoint.latitude, geoPoint.longitude],
                        station.Geometry.Coordinates
                    )
            )
            .FirstOrDefault();

        if (closestStation == null)
            return NotFound("No weather station found");

        return Ok(new ThorsWeatherTemperatureDTO(closestStation));
    }
}
