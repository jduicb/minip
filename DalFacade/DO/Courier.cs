namespace DO;

using System;

public class Courier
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
