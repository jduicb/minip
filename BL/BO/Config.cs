using System;

namespace BO;

/// <summary>
/// Configuration data entity for the UI layer.
/// Contains configuration variables exposed to the presentation layer.
/// </summary>
public class Config
{
    /// <summary>
    /// Business logic clock.
    /// </summary>
    public DateTime Clock { get; set; }

    // Manager credentials

    /// <summary>
    /// Manager id.
    /// </summary>
    public int ManagerId { get; set; }

    /// <summary>
    /// Manager password.
    /// </summary>
    public string ManagerPassword { get; set; }

    // Company location details

    /// <summary>
    /// Company address.
    /// </summary>
    public string? CompanyAddress { get; set; }

    /// <summary>
    /// Company latitude.
    /// </summary>
    public double? Latitude { get; set; }

    /// <summary>
    /// Company longitude.
    /// </summary>
    public double? Longitude { get; set; }

    /// <summary>
    /// Maximum delivery distance in kilometers.
    /// </summary>
    public double? MaxDeliveryDistance { get; set; }

    // Vehicle average speeds

    /// <summary>
    /// Average speed for car delivery in km/h.
    /// </summary>
    public double AvgSpeedCar { get; set; }

    /// <summary>
    /// Average speed for bike delivery in km/h.
    /// </summary>
    public double AvgSpeedBike { get; set; }

    /// <summary>
    /// Average speed for bicycle delivery in km/h.
    /// </summary>
    public double AvgSpeedBicycle { get; set; }

    /// <summary>
    /// Average speed for on-foot delivery in km/h.
    /// </summary>
    public double AvgSpeedOnFoot { get; set; }

    // Time ranges

    /// <summary>
    /// Order taking time.
    /// </summary>
    public TimeSpan OrderTakingTime { get; set; }

    /// <summary>
    /// Risk range time.
    /// </summary>
    public TimeSpan RiskRange { get; set; }

    /// <summary>
    /// Inactivity time.
    /// </summary>
    public TimeSpan Inactivity { get; set; }
}
