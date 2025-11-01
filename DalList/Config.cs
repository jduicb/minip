namespace Dal;
using DalApi;

using DO;
internal static class Config
{
    internal const int startOrderId = 1;
    internal const int startDeliveryId = 1;

    private static int nextOrderId = startOrderId;
    private static int nextDeliveryId = startDeliveryId;

    public static int MaxRange { get; internal set; }

    internal static int NextOrderId => nextOrderId++;
    internal static int NextDeliveryId => nextDeliveryId++;

    internal static DateTime Clock { get; set; } = DateTime.Now;

    internal static int MangerId { get; set; }
    internal static string MangerPassword { get; set; }

    internal static string? companyAddress { get; set; }
    internal static Double? Latitude { get; set; }
    internal static Double? Longitude { get; set; }
    internal static double? MaxDeliveryDistance { get; set; }

    internal static double AvgSpeedCar { get; set; }
    internal static double AvgSpeedBike { get; set; }
    internal static double AvgSpeedBicycle { get; set; }
    internal static double AvgSpeedOnFoot { get; set; }

    internal static TimeSpan OrderTakingTime { get; set; }
    internal static TimeSpan RiskRange { get; set; }
    internal static TimeSpan inactivity { get; set; }
    internal static void Reset()
    {
        nextOrderId = startOrderId;
        nextDeliveryId = startDeliveryId;
        Clock = DateTime.Now;

        MangerId = 0;
        MangerPassword = string.Empty;

        companyAddress = null;
        Latitude = null;
        Longitude = null;
        MaxDeliveryDistance = null;

        AvgSpeedCar = 0;
        AvgSpeedBike = 0;
        AvgSpeedBicycle = 0;
        AvgSpeedOnFoot = 0;

        OrderTakingTime = TimeSpan.Zero;
        RiskRange = TimeSpan.Zero;
        inactivity = TimeSpan.Zero;
    }
}
