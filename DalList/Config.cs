namespace Dal;

using System;

/// <summary>
/// Maintains DAL-only configuration state without business validations.
/// </summary>
internal static class Config
{
    internal const int startOrderId = 1;
    internal const int startDeliveryId = 1;
    internal const int startCourierId = 1;

    private static int nextOrderId = startOrderId;
    private static int nextDeliveryId = startDeliveryId;
    private static int nextCourierId = startCourierId;


    internal static int NextOrderId => nextOrderId++;
    internal static int NextDeliveryId => nextDeliveryId++;
    internal static int NextCourierId => nextCourierId++;

    internal static DateTime Clock { get; set; } = DateTime.Now;

    internal static int ManagerId { get; set; } = 123456789;
    internal static string ManagerPassword { get; set; } = "admin123";

    internal static string? CompanyAddress { get; set; } = null;
    internal static double? Latitude { get; set; } = null;
    internal static double? Longitude { get; set; } = null;
    internal static double? MaxDeliveryDistance { get; set; } = null;

    // ? FIX: Initialize speeds with realistic default values (km/h) instead of 0
    internal static double AvgSpeedCar { get; set; } = 50.0;      // Average car speed in city: 50 km/h
    internal static double AvgSpeedBike { get; set; } = 30.0;     // Average motorcycle speed in city: 30 km/h
    internal static double AvgSpeedBicycle { get; set; } = 15.0;  // Average bicycle speed: 15 km/h
    internal static double AvgSpeedOnFoot { get; set; } = 5.0;    // Average walking speed: 5 km/h

    // ? FIX: Initialize time spans with reasonable defaults instead of Zero
    internal static TimeSpan OrderTakingTime { get; set; } = TimeSpan.FromHours(24);  // 24 hours to complete delivery
    internal static TimeSpan RiskRange { get; set; } = TimeSpan.FromHours(6);         // 6 hours risk window
    internal static TimeSpan Inactivity { get; set; } = TimeSpan.FromDays(7);         // 7 days inactivity period

    /// <summary>
    /// Restores configuration values to their DAL defaults.
    /// </summary>
    internal static void Reset()
    {
        nextOrderId = startOrderId;
        nextDeliveryId = startDeliveryId;
        nextCourierId = startCourierId;
      
        Clock = DateTime.Now;
        ManagerId = 123456789;
        ManagerPassword = "admin123";
        CompanyAddress = "Dizengoff St 50, Tel Aviv";
        Latitude = 32.0853;
        Longitude = 34.7818;
        MaxDeliveryDistance = 50;
        
        AvgSpeedCar = 50.0;
        AvgSpeedBike = 30.0;
        AvgSpeedBicycle = 15.0;
        AvgSpeedOnFoot = 5.0;
        OrderTakingTime = TimeSpan.FromHours(24);
        RiskRange = TimeSpan.FromHours(6);
        Inactivity = TimeSpan.FromDays(7);
    }
}
