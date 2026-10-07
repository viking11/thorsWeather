namespace ThorsWeather.Models.Domain;

public class DMIObservationProperty
{
    public int Id { get; set; }
    public string ParameterId { get; set; }
    public double Value { get; set; }
    public DateTime Observed { get; set; }
    public string StationId { get; set; }

    public DMIObservationProperty(
        string parameterId,
        double value,
        DateTime observed,
        string stationId
    )
    {
        ParameterId = parameterId;
        Value = value;
        Observed = observed;
        StationId = stationId;
    }

    // Entity framework requires empty constructor
    private DMIObservationProperty() { }
}
