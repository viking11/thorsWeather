using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace ThorsWeather.Models.DTO;

public record DMIMeteorologicalObservationDTO(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("features")]
    List<Feature> Features
);

public record Feature(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("geometry")]
    Geometry Geometry,
    [property: JsonPropertyName("properties")]
    ObservationProperties Properties
);

[Owned]
public record Geometry(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("coordinates")]
    double[] Coordinates
);

[Owned]
public record ObservationProperties(
    [property: JsonPropertyName("parameterId")]
    string ParameterId,
    [property: JsonPropertyName("value")] double Value,
    [property: JsonPropertyName("observed")]
    DateTime Observed,
    [property: JsonPropertyName("stationId")]
    string StationId
);