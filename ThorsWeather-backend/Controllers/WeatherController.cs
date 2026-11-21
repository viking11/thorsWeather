using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThorsWeather.Models;
using ThorsWeather.Models.DTO;

namespace ThorsWeather.Controllers;

public class GeoPoint
{
    public double Lat { get; set; }
    public double Lng { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class WeatherController(DMIContext context) : ControllerBase
{
    static double HaversineKm(double lat1, double lng1, double lat2, double lng2)
    {
        const double R = 6371;
        double dLat = (lat2 - lat1) * Math.PI / 180;
        double dLng = (lng2 - lng1) * Math.PI / 180;
        double a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
            + Math.Cos(lat1 * Math.PI / 180)
                * Math.Cos(lat2 * Math.PI / 180)
                * Math.Sin(dLng / 2)
                * Math.Sin(dLng / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    [HttpGet("getWeatherDataForCoordinates")]
    public async Task<ActionResult<ThorsWeatherTemperatureDTO>> GetWeatherDataForCoordinates(
        [FromQuery] GeoPoint geoPoint
    )
    {
        if (geoPoint.Lng < -180 || geoPoint.Lng > 180 || geoPoint.Lat < -90 || geoPoint.Lat > 90)
            return BadRequest("coordinates exceed maximum or minimum");

        var weatherStations = await context.ObservationProperties.ToListAsync();

        var closestStation = weatherStations
            // DMI geometry is GeoJSON, so Coordinates is ordered [lng, lat]
            .OrderBy(
                (station) =>
                    HaversineKm(
                        geoPoint.Lat,
                        geoPoint.Lng,
                        station.Geometry.Coordinates[1],
                        station.Geometry.Coordinates[0]
                    )
            )
            .FirstOrDefault();

        if (closestStation == null)
            return NotFound("No weather station found");

        return Ok(new ThorsWeatherTemperatureDTO(closestStation));
    }
}
