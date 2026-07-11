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

        // Ok(await _context.observations.Select(x => ItemToDTO(x)).ToListAsync());
    }

    private static DMIWeatherDataDTO ItemToDTO(DMIObservationProperty item) =>
        new()
        {
            ParameterId = item.ParameterId,
            Value = item.Value,
            Observed = item.Observed,
            StationId = item.StationId,
        };

    [HttpGet("import")]
    public async Task<IActionResult> Import()
    {
        var data = await dmiClient.GetWeatherData();

        data.ForEach(item =>
            context.ObservationProperties.Add(
                new(item.ParameterId, item.Value, item.Observed, item.StationId)
            )
        );

        await context.SaveChangesAsync();

        return Ok();
    }
}
