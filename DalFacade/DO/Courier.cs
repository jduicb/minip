namespace DO;

using System;

/// <summary>
/// Data transfer record representing a courier who fulfills deliveries.
/// </summary>
public record Courier
{
    /// <summary>
    /// Parameterless constructor required by XmlSerializer.
    /// </summary>
    public Courier() { }

    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool Active { get; set; }
    public double? MaxDistance { get; set; }
    public VehicleType TypeOfVehicle { get; set; }
    public DateTime StartToWork { get; set; }
}
