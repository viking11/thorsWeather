using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThorsWeather.Models;
using ThorsWeather.Models.Domain;
using ThorsWeather.Models.DTO;
using ThorsWeather.Services;

namespace ThorsWeather.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DMIController(DMIContext context, DMIImportService importService) : ControllerBase
{
    // GET: api/dmi
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await context.ObservationProperties.ToListAsync();
        var dtos = items.Select(ItemToDTO).ToList();
        return Ok(dtos);
    }

    private static DMIWeatherDataDTO ItemToDTO(DMIObservationFeature item) =>
        new()
        {
            Type = item.Type,
            Id = item.Id,
            Geometry = item.Geometry,
            Properties = item.Properties,
        };

    // GET: api/dmi/import (manual trigger; the same import also runs on a schedule)
    [HttpGet("import")]
    public async Task<IActionResult> Import()
    {
        var count = await importService.ImportLatestAsync(HttpContext.RequestAborted);
        return Ok(new { stations = count });
    }
}
