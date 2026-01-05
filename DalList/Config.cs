namespace Dal;

using System;
using System.Runtime.CompilerServices;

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

    [MethodImpl(MethodImplOptions.Synchronized)]
    private static int GetNextOrderId() => nextOrderId++;
    
    [MethodImpl(MethodImplOptions.Synchronized)]
    private static int GetNextDeliveryId() => nextDeliveryId++;
    
    [MethodImpl(MethodImplOptions.Synchronized)]
    private static int GetNextCourierId() => nextCourierId++;

    internal static int NextOrderId => GetNextOrderId();
    internal static int NextDeliveryId => GetNextDeliveryId();
    internal static int NextCourierId => GetNextCourierId();

    private static DateTime clock = DateTime.Now;
    internal static DateTime Clock
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => clock;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => clock = value;
    }

    private static int managerId = 123456789;
    internal static int ManagerId
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => managerId;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => managerId = value;
    }

    private static string managerPassword = "admin123";
    internal static string ManagerPassword
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => managerPassword;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => managerPassword = value;
    }

    private static string? companyAddress = null;
    internal static string? CompanyAddress
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => companyAddress;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => companyAddress = value;
    }

    private static double? latitude = null;
    internal static double? Latitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => latitude;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => latitude = value;
    }

    private static double? longitude = null;
    internal static double? Longitude
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => longitude;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => longitude = value;
    }

    private static double? maxDeliveryDistance = null;
    internal static double? MaxDeliveryDistance
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => maxDeliveryDistance;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => maxDeliveryDistance = value;
    }

    private static double avgSpeedCar = 50.0;
    internal static double AvgSpeedCar
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => avgSpeedCar;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => avgSpeedCar = value;
    }

    private static double avgSpeedBike = 30.0;
    internal static double AvgSpeedBike
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => avgSpeedBike;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => avgSpeedBike = value;
    }

    private static double avgSpeedBicycle = 15.0;
    internal static double AvgSpeedBicycle
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => avgSpeedBicycle;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => avgSpeedBicycle = value;
    }

    private static double avgSpeedOnFoot = 5.0;
    internal static double AvgSpeedOnFoot
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => avgSpeedOnFoot;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => avgSpeedOnFoot = value;
    }

    private static TimeSpan orderTakingTime = TimeSpan.FromHours(24);
    internal static TimeSpan OrderTakingTime
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => orderTakingTime;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => orderTakingTime = value;
    }

    private static TimeSpan riskRange = TimeSpan.FromHours(6);
    internal static TimeSpan RiskRange
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => riskRange;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => riskRange = value;
    }

    private static TimeSpan inactivity = TimeSpan.FromDays(7);
    internal static TimeSpan Inactivity
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => inactivity;
        [MethodImpl(MethodImplOptions.Synchronized)]
        set => inactivity = value;
    }

    /// <summary>
    /// Restores configuration values to their DAL defaults.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    internal static void Reset()
    {
        nextOrderId = startOrderId;
        nextDeliveryId = startDeliveryId;
        nextCourierId = startCourierId;
      
        clock = DateTime.Now;
        managerId = 123456789;
        managerPassword = "admin123";
        companyAddress = "Dizengoff St 50, Tel Aviv";
        latitude = 32.0853;
        longitude = 34.7818;
        maxDeliveryDistance = 50;
        
        avgSpeedCar = 50.0;
        avgSpeedBike = 30.0;
        avgSpeedBicycle = 15.0;
        avgSpeedOnFoot = 5.0;
        orderTakingTime = TimeSpan.FromHours(24);
        riskRange = TimeSpan.FromHours(6);
        inactivity = TimeSpan.FromDays(7);
    }
}
