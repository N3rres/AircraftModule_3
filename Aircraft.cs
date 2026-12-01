namespace AircraftModule;

public sealed class Aircraft
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string Country { get; set; } = "";
    public string Type { get; set; } = "";
    public int MaxSpeed { get; set; }
    public int RangeKm { get; set; }
    public int MaxAltitude { get; set; }
    public int PassengerCapacity { get; set; }
    public string BaseName { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
