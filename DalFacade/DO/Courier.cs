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

    /// <summary>
    /// Gets or sets the unique identifier of the courier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the courier's full name.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the courier's phone number.
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the courier's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the courier's authentication password.
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the courier is active.
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets the maximum delivery distance the courier is willing to travel.
    /// </summary>
    public double? MaxDistance { get; set; }

    /// <summary>
    /// Gets or sets the courier's primary vehicle type.
    /// </summary>
    public VehicleType TypeOfVehicle { get; set; }

    /// <summary>
    /// Gets or sets the courier's employment start date.
    /// </summary>
    public DateTime StartToWork { get; set; }
}
