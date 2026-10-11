using ThorsWeather.Models.DTO;

namespace ThorsWeather.Models.Domain;

public class DMIObservationProperty
{
    public string Type { get; set; }
    public string Id { get; set; }
    public Geometry Geometry { get; set; }
    public ObservationProperties Properties { get; set; }

    public DMIObservationProperty(Feature feature)
    {
        Type = feature.Type;
        Id = feature.Id;
        Geometry = feature.Geometry;
        Properties = feature.Properties;
    }

    // Entity framework requires empty constructor
    private DMIObservationProperty()
    {
    }
}