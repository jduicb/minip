namespace BO;

/// <summary>
/// Business Object representing an order in the main orders list.
/// Used in order management list screens (lightweight version).
/// Read-only entity - no validation required.
/// </summary>
public class OrderInList
{
    /// <summary>
    /// Delivery ID of the latest delivery attempt (if any).
    /// Calculated by BL: Latest delivery's ID from delivery history
    /// Null if order has no deliveries yet
    /// Read-only
    /// </summary>
    public int? DeliveryId { get; set; }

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
    /// Air distance from company to order address (in km).
    /// Calculated by BL: Using Haversine formula on coordinates
    /// Read-only
    /// </summary>
    public double AirDistance { get; set; }

    /// <summary>
    /// Current order status (Open/InTreatment/Supplied/Cancelled/Refused).
    /// Calculated by BL: Via OrderManager.CalculateOrderStatus
    /// Read-only
    /// </summary>
    public OrderStatus OrderStatus { get; set; }

    /// <summary>
    /// Schedule status (OnTime/InRisk/Late).
    /// Calculated by BL: Via OrderManager.CalculateScheduleStatus
    /// Read-only
    /// </summary>
    public ScheduleStatus ScheduleStatus { get; set; }

    /// <summary>
    /// Time remaining until deadline.
    /// Calculated by BL: MaxDeliveryTime - IConfig.Clock (0 if closed)
    /// Read-only
    /// </summary>
    public TimeSpan RemainingTime { get; set; }

    /// <summary>
    /// Total time from order creation to completion.
    /// Calculated by BL: EndTime (of last delivery) - OrderCreationTime
    /// 0 if order is still open
    /// Read-only
    /// </summary>
    public TimeSpan CompletionTime { get; set; }

    /// <summary>
    /// Total number of delivery attempts for this order.
    /// Calculated by BL: Count of all DO.Delivery records for this OrderId
    /// Read-only
    /// </summary>
    public int TotalDeliveries { get; set; }

    public override string ToString() =>
        $"Order #{OrderId} ({OrderType}): " +
        $"Status: {OrderStatus}/{ScheduleStatus}, " +
        $"Distance: {AirDistance:F2}km, " +
        $"Remaining: {RemainingTime:hh\\:mm\\:ss}, " +
        $"Deliveries: {TotalDeliveries}";
}
