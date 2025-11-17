namespace BO;

/// <summary>
/// Business Object representing an order currently in progress by a courier.
/// Used in courier screens to display details of the order they are currently handling.
/// Read-only entity - calculated from DO.Order and DO.Delivery.
/// </summary>
public class OrderInProgress
{
    /// <summary>
    /// Delivery ID (not the order ID).
    /// Source: DO.Delivery.Id
    /// Read-only
    /// </summary>
    public int DeliveryId { get; set; }

    /// <summary>
    /// Order ID.
    /// Source: DO.Delivery.OrderId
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
    /// Free-text description of the order.
    /// Source: DO.Order.Description
    /// Read-only
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Full delivery address.
    /// Source: DO.Order.Address
    /// Read-only
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Air distance from company to order address (in km).
    /// Calculated by BL: Using Haversine formula on company coordinates and order coordinates
    /// Read-only
    /// </summary>
    public double AirDistance { get; set; }

    /// <summary>
    /// Actual travel distance (driving/walking route in km).
    /// Source: DO.Delivery.Distance
    /// Null if not yet calculated
    /// Read-only
    /// </summary>
    public double? ActualDistance { get; set; }

    /// <summary>
    /// Customer's full name.
    /// Source: DO.Order.CustomerName
    /// Read-only
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Customer's phone number.
    /// Source: DO.Order.CustomerPhone
    /// Read-only
    /// </summary>
    public string CustomerPhone { get; set; } = string.Empty;

    /// <summary>
    /// When the order was created.
    /// Source: DO.Order.CreationTime
    /// Read-only
    /// </summary>
    public DateTime OrderCreationTime { get; set; }

    /// <summary>
    /// When the delivery started (courier picked up the order).
    /// Source: DO.Delivery.StartTime
    /// Read-only
    /// </summary>
    public DateTime DeliveryStartTime { get; set; }

    /// <summary>
    /// Expected delivery completion time.
    /// Calculated by BL: DeliveryStartTime + (ActualDistance / AvgSpeed based on DeliveryType)
    /// Read-only
    /// </summary>
    public DateTime ExpectedDeliveryTime { get; set; }

    /// <summary>
    /// Maximum allowed delivery time (deadline).
    /// Calculated by BL: OrderCreationTime + IConfig.MaxDeliveryRange
    /// Read-only
    /// </summary>
    public DateTime MaxDeliveryTime { get; set; }

    /// <summary>
    /// Current order status.
    /// Calculated by BL: Always "InTreatment" for this entity
    /// Read-only
    /// </summary>
    public OrderStatus OrderStatus { get; set; }

    /// <summary>
    /// Schedule status (OnTime/InRisk/Late).
    /// Calculated by BL: Based on IConfig.Clock vs MaxDeliveryTime and RiskRange
    /// Read-only
    /// </summary>
    public ScheduleStatus ScheduleStatus { get; set; }

    /// <summary>
    /// Time remaining until deadline.
    /// Calculated by BL: MaxDeliveryTime - IConfig.Clock
    /// Read-only
    /// </summary>
    public TimeSpan RemainingTime { get; set; }

    public override string ToString() =>
        $"Delivery #{DeliveryId} for Order #{OrderId} ({OrderType}): " +
        $"{Address}, Customer: {CustomerName}, " +
        $"Status: {OrderStatus}/{ScheduleStatus}, " +
        $"Remaining: {RemainingTime:hh\\:mm\\:ss}";
}
