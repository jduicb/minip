using System;

namespace BO;

/// <summary>
/// Configuration data entity for the UI layer.
/// Contains configuration variables exposed to the presentation layer.
/// </summary>
public class Config
{
    /// <summary>
    /// Gets or sets the business logic clock used for scheduling.
    /// </summary>
    public DateTime Clock { get; set; }

    // Manager credentials
    /// <summary>
    /// Gets or sets the manager identifier.
    /// </summary>
    public int ManagerId { get; set; }

    /// <summary>
    /// Gets or sets the manager password.
    /// </summary>
    public string ManagerPassword { get; set; }

    // Company location details
    /// <summary>
    /// Gets or sets the company address.
    /// </summary>
    public string? CompanyAddress { get; set; }

    /// <summary>
    /// Gets or sets the company latitude coordinate.
    /// </summary>
    public double? Latitude { get; set; }

    /// <summary>
    /// Gets or sets the company longitude coordinate.
    /// </summary>
    public double? Longitude { get; set; }

    /// <summary>
    /// Gets or sets the maximum delivery distance in kilometers.
    /// </summary>
    public double? MaxDeliveryDistance { get; set; }

    // Vehicle average speeds
    /// <summary>
    /// Gets or sets the average speed for car delivery in km/h.
    /// </summary>
    public double AvgSpeedCar { get; set; }

    /// <summary>
    /// Gets or sets the average speed for bike delivery in km/h.
    /// </summary>
    public double AvgSpeedBike { get; set; }

    /// <summary>
    /// Gets or sets the average speed for bicycle delivery in km/h.
    /// </summary>
    public double AvgSpeedBicycle { get; set; }

    /// <summary>
    /// Gets or sets the average speed for on-foot delivery in km/h.
    /// </summary>
    public double AvgSpeedOnFoot { get; set; }

    // Time ranges
    /// <summary>
    /// Gets or sets the order taking time duration.
    /// </summary>
    public TimeSpan OrderTakingTime { get; set; }

    /// <summary>
    /// Gets or sets the risk range time duration.
    /// </summary>
    public TimeSpan RiskRange { get; set; }

    /// <summary>
    /// Gets or sets the inactivity time duration.
    /// </summary>
    public TimeSpan Inactivity { get; set; }
}
