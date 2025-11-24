namespace DO;

/// <summary>
/// Data transfer record representing a courier stored solely by the DAL for assignment tracking without business logic.
/// </summary>
public record Courier
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public bool Active { get; set; }
    public double? MaxDistance { get; set; }
    public VehicleType TypeOfVehicle { get; set; }
    public DateTime StartToWork { get; set; }
}
