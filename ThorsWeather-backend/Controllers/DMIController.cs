using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThorsWeather.Clients;
using ThorsWeather.Models;
using ThorsWeather.Models.Domain;
using ThorsWeather.Models.DTO;

namespace ThorsWeather.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DMIController(DMIContext context, IDMIClient dmiClient) : ControllerBase
{
    // GET: api/dmi
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await context.ObservationProperties.ToListAsync();
        var dtos = items.Select(ItemToDTO).ToList();
        return Ok(dtos);
    }

    private static DMIWeatherDataDTO ItemToDTO(DMIObservationProperty item) =>
        new()
        {
            Type = item.Type,
            Id = item.Id,
            Geometry = item.Geometry,
            Properties = item.Properties,
        };

    [HttpGet("import")]
    public async Task<IActionResult> Import()
    {
        var data = await dmiClient.GetWeatherData();

        data.ForEach(item =>
            context.ObservationProperties.Add(new(new Feature(item.Type, item.Id,
                new Geometry(item.Geometry.Type, item.Geometry.Coordinates),
                new ObservationProperties(item.Properties.ParameterId, item.Properties.Value, item.Properties.Observed,
                    item.Properties.StationId)))));

        await context.SaveChangesAsync();

        return Ok();
    }
}