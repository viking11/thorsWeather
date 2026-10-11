namespace ThorsWeather.Models.DTO;

public class DMIWeatherDataDTO
{
    public string Type { get; set; }
    public string Id { get; set; }
    public Geometry Geometry { get; set; }
    public ObservationProperties Properties { get; set; }
}