namespace BO;

/// <summary>
/// Business Object representing an open order available for courier selection.
/// Used in courier's "select order" screen, filtered by courier's capabilities.
/// Read-only entity - no validation required.
/// </summary>
public class OpenOrderInList
{
    /// <summary>
    /// ID of the courier viewing this list (context).
    /// Used internally for distance/time calculations
    /// Not displayed in UI
    /// Read-only
    /// </summary>
    public int? CourierId { get; set; }

    /// <summary>
    /// Order ID.
    /// Source: DO.Order.Id
    /// Read-only
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Type of order (Regular/Express).
    /// Source: DO.Order.OrderType (mapped to BO.OrderType)
    /// Read-only
    /// </summary>
    public OrderType OrderType { get; set; }

    /// <summary>
    /// Package volume in cubic meters.
    /// Source: DO.Order.Volume
    /// Read-only
    /// </summary>
    public double? Volume { get; set; }

    /// <summary>
    /// Package weight in kilograms.
    /// Source: DO.Order.Weight
    /// Read-only
    /// </summary>
    public double? Weight { get; set; }

    /// <summary>
    /// Whether package contains fragile items.
    /// Source: DO.Order.IsFragile
    /// Read-only
    /// </summary>
    public bool IsFragile { get; set; }

    /// <summary>
    /// Full delivery address.
    /// Source: DO.Order.Address
    /// Read-only
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Air distance from company to order address (in km).
    /// Calculated by BL: Using Haversine formula on coordinates
    /// Read-only
    /// </summary>
    public double AirDistance { get; set; }

    /// <summary>
    /// Actual travel distance for this specific courier (driving/walking route in km).
    /// Calculated by BL: Via Tools.GetDistance based on courier's DeliveryType
    /// Null if calculation failed
    /// Read-only
    /// </summary>
    public double? ActualDistance { get; set; }

    /// <summary>
    /// Estimated delivery time for this specific courier.
    /// Calculated by BL: ActualDistance / AvgSpeed (based on courier's DeliveryType)
    /// Null if ActualDistance calculation failed
    /// Read-only
    /// </summary>
    public TimeSpan? EstimatedTime { get; set; }

    /// <summary>
    /// Schedule status (OnTime/InRisk/Late).
    /// Calculated by BL: Via OrderManager.CalculateScheduleStatus
    /// Read-only
    /// </summary>
    public ScheduleStatus ScheduleStatus { get; set; }

    /// <summary>
    /// Time remaining until deadline.
    /// Calculated by BL: MaxDeliveryTime - IConfig.Clock
    /// Read-only
    /// </summary>
    public TimeSpan RemainingTime { get; set; }

    /// <summary>
    /// Maximum allowed delivery time (deadline).
    /// Calculated by BL: OrderCreationTime + IConfig.MaxDeliveryRange
    /// Read-only
    /// </summary>
    public DateTime MaxDeliveryTime { get; set; }

    public override string ToString() =>
        $"Order #{OrderId} ({OrderType}): {Address}, " +
        $"Air: {AirDistance:F2}km, Actual: {ActualDistance?.ToString("F2") ?? "N/A"}km, " +
        $"Est. Time: {EstimatedTime?.ToString(@"hh\:mm\:ss") ?? "N/A"}, " +
        $"Status: {ScheduleStatus}, Remaining: {RemainingTime:hh\\:mm\\:ss}, " +
        $"Volume: {Volume?.ToString("F2") ?? "N/A"}m³, Weight: {Weight?.ToString("F2") ?? "N/A"}kg, Fragile: {(IsFragile ? "Yes" : "No")}";
}
