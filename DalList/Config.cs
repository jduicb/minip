namespace Dal;

using System;

/// <summary>
/// Maintains DAL-only configuration state with no business logic or validations.
/// </summary>
internal static class Config
{
    internal const int startOrderId = 1;
    internal const int startDeliveryId = 1;
    internal const int startCourierId = 1;

    private static int nextOrderId = startOrderId;
    private static int nextDeliveryId = startDeliveryId;
    private static int nextCourierId = startCourierId;

    /// <summary>
    /// Gets or sets the DAL maximum delivery range configuration.
    /// </summary>
    public static int MaxRange { get; internal set; }

    /// <summary>
    /// Generates the next DAL order identifier.
    /// </summary>
    internal static int NextOrderId => nextOrderId++;

    /// <summary>
    /// Generates the next DAL delivery identifier.
    /// </summary>
    internal static int NextDeliveryId => nextDeliveryId++;

    /// <summary>
    /// Generates the next DAL courier identifier.
    /// </summary>
    internal static int NextCourierId => nextCourierId++;

    /// <summary>
    /// Gets or sets the DAL technical clock value.
    /// </summary>
    internal static DateTime Clock { get; set; } = DateTime.Now;

    /// <summary>
    /// Gets or sets the DAL manager identifier for authentication seeding.
    /// </summary>
    internal static int ManagerId { get; set; } = 0;

    /// <summary>
    /// Gets or sets the DAL manager password for authentication seeding.
    /// </summary>
    internal static string ManagerPassword { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the DAL company address configuration.
    /// </summary>
    internal static string? CompanyAddress { get; set; } = null;

    /// <summary>
    /// Gets or sets the DAL latitude coordinate for the company site.
    /// </summary>
    internal static double? Latitude { get; set; } = null;

    /// <summary>
    /// Gets or sets the DAL longitude coordinate for the company site.
    /// </summary>
    internal static double? Longitude { get; set; } = null;

    /// <summary>
    /// Gets or sets the DAL maximum delivery distance configuration.
    /// </summary>
    internal static double? MaxDeliveryDistance { get; set; } = null;

    /// <summary>
    /// Gets or sets the DAL average speed configuration for car deliveries.
    /// </summary>
    internal static double AvgSpeedCar { get; set; } = 0;

    /// <summary>
    /// Gets or sets the DAL average speed configuration for motorcycle deliveries.
    /// </summary>
    internal static double AvgSpeedBike { get; set; } = 0;

    /// <summary>
    /// Gets or sets the DAL average speed configuration for bicycle deliveries.
    /// </summary>
    internal static double AvgSpeedBicycle { get; set; } = 0;

    /// <summary>
    /// Gets or sets the DAL average speed configuration for walking deliveries.
    /// </summary>
    internal static double AvgSpeedOnFoot { get; set; } = 0;

    /// <summary>
    /// Gets or sets the DAL configuration for order preparation time.
    /// </summary>
    internal static TimeSpan OrderTakingTime { get; set; } = TimeSpan.Zero;

    /// <summary>
    /// Gets or sets the DAL configuration for risk range thresholds.
    /// </summary>
    internal static TimeSpan RiskRange { get; set; } = TimeSpan.Zero;

    /// <summary>
    /// Gets or sets the DAL configuration for inactivity thresholds.
    /// </summary>
    internal static TimeSpan Inactivity { get; set; } = TimeSpan.Zero;

    /// <summary>
    /// Restores configuration values to their DAL defaults with no business logic or validations.
    /// </summary>
    internal static void Reset()
    {
        nextOrderId = startOrderId;
        nextDeliveryId = startDeliveryId;
        nextCourierId = startCourierId;
        Clock = DateTime.Now;
        ManagerId = 0;
        ManagerPassword = string.Empty;
        CompanyAddress = null;
        Latitude = null;
        Longitude = null;
        MaxDeliveryDistance = null;
        AvgSpeedCar = 0;
        AvgSpeedBike = 0;
        AvgSpeedBicycle = 0;
        AvgSpeedOnFoot = 0;
        OrderTakingTime = TimeSpan.Zero;
        RiskRange = TimeSpan.Zero;
        Inactivity = TimeSpan.Zero;
    }
}
