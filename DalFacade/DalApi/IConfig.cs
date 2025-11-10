namespace DalApi;

/// <summary>
/// Defines access to DAL configuration values with no business logic.
/// </summary>
public interface IConfig
{
    /// <summary>
    /// Gets or sets the DAL clock used for technical scheduling.
    /// </summary>
    DateTime Clock { get; set; }

    /// <summary>
    /// Gets or sets the DAL maximum operational range value.
    /// </summary>
    int MaxRange { get; set; }

    // Manager credentials
    /// <summary>
    /// Gets or sets the manager identifier.
    /// </summary>
  int ManagerId { get; set; }

    /// <summary>
    /// Gets or sets the manager password.
    /// </summary>
    string ManagerPassword { get; set; }

    // Company location details
    /// <summary>
    /// Gets or sets the company address.
    /// </summary>
    string? CompanyAddress { get; set; }

    /// <summary>
    /// Gets or sets the company latitude coordinate.
    /// </summary>
    double? Latitude { get; set; }

    /// <summary>
    /// Gets or sets the company longitude coordinate.
    /// </summary>
    double? Longitude { get; set; }

    /// <summary>
    /// Gets or sets the maximum delivery distance in kilometers.
    /// </summary>
    double? MaxDeliveryDistance { get; set; }

    // Vehicle average speeds
    /// <summary>
    /// Gets or sets the average speed for car delivery in km/h.
    /// </summary>
    double AvgSpeedCar { get; set; }

    /// <summary>
    /// Gets or sets the average speed for bike delivery in km/h.
    /// </summary>
    double AvgSpeedBike { get; set; }

    /// <summary>
    /// Gets or sets the average speed for bicycle delivery in km/h.
    /// </summary>
    double AvgSpeedBicycle { get; set; }

    /// <summary>
    /// Gets or sets the average speed for on-foot delivery in km/h.
  /// </summary>
    double AvgSpeedOnFoot { get; set; }

    // Time ranges
    /// <summary>
    /// Gets or sets the order taking time duration.
  /// </summary>
    TimeSpan OrderTakingTime { get; set; }

    /// <summary>
  /// Gets or sets the risk range time duration.
    /// </summary>
    TimeSpan RiskRange { get; set; }

    /// <summary>
    /// Gets or sets the inactivity time duration.
    /// </summary>
    TimeSpan Inactivity { get; set; }

    /// <summary>
    /// Resets configuration values to their initial DAL defaults.
    /// </summary>
    void Reset();
}
