/*
 * File Name: Config.cs
 * Project: dotNet5786_minip
 * Description: Provides configuration state, identifiers, and runtime
 *              parameters for the in-memory DAL implementation.
 * Author: Yossi Yossi
 * Creation Date: 03/11/2025
 */

namespace Dal;

using System;

/// <summary>
/// Maintains configuration values and runtime settings for the data layer.
/// </summary>
/// <remarks>
/// Responsible for tracking identifiers, global parameters, and timing values
/// used across the in-memory data access layer components.
/// </remarks>
internal static class Config
{
    internal const int startOrderId = 1;
    internal const int startDeliveryId = 1;
    internal const int startCourierId = 1;

    private static int nextOrderId = startOrderId;
    private static int nextDeliveryId = startDeliveryId;
    private static int nextCourierId = startCourierId;

    public static int MaxRange { get; internal set; }

    internal static int NextOrderId => nextOrderId++;
    internal static int NextDeliveryId => nextDeliveryId++;
    internal static int NextCourierId => nextCourierId++;

    internal static DateTime Clock { get; set; } = DateTime.Now;

    internal static int ManagerId { get; set; } = 0;
    internal static string ManagerPassword { get; set; } = string.Empty;

    internal static string? CompanyAddress { get; set; } = null;
    internal static double? Latitude { get; set; } = null;
    internal static double? Longitude { get; set; } = null;
    internal static double? MaxDeliveryDistance { get; set; } = null;

    internal static double AvgSpeedCar { get; set; } = 0;
    internal static double AvgSpeedBike { get; set; } = 0;
    internal static double AvgSpeedBicycle { get; set; } = 0;
    internal static double AvgSpeedOnFoot { get; set; } = 0;

    internal static TimeSpan OrderTakingTime { get; set; } = TimeSpan.Zero;
    internal static TimeSpan RiskRange { get; set; } = TimeSpan.Zero;
    internal static TimeSpan Inactivity { get; set; } = TimeSpan.Zero;

    /// <summary>
    /// Restores configuration values to their initial defaults.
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
