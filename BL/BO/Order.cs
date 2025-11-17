namespace BO;

/// <summary>
/// Business Object representing a full order with all details and delivery history.
/// Used in order detail screens and order management.
/// </summary>
public class Order
{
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
    /// Free-text description.
    /// Source: DO.Order.Description
    /// Editable by: Admin
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Full delivery address.
    /// Source: DO.Order.Address
    /// Editable by: Admin (only for Open orders)
    /// Validation: Must be geocodable via external API
    /// Note: Changing address triggers automatic coordinate recalculation
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Latitude coordinate of the address.
    /// Calculated by BL: Geocoded automatically when address is added/updated via Tools.GetCoordinates
    /// Null if address geocoding failed
    /// Read-only (auto-updated)
    /// Not displayed in UI
    /// </summary>
    public double? Latitude { get; set; }

    /// <summary>
    /// Longitude coordinate of the address.
    /// Calculated by BL: Geocoded automatically when address is added/updated via Tools.GetCoordinates
    /// Null if address geocoding failed
    /// Read-only (auto-updated)
    /// Not displayed in UI
    /// </summary>
    public double? Longitude { get; set; }

    /// <summary>
    /// Air distance from company to order address (in km).
    /// Calculated by BL: Using Haversine formula on coordinates
    /// Read-only
    /// </summary>
    public double AirDistance { get; set; }

    /// <summary>
    /// Customer's full name.
    /// Source: DO.Order.CustomerName
    /// Editable by: Admin
    /// Validation: Required field
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Customer's phone number.
    /// Source: DO.Order.CustomerPhone
    /// Editable by: Admin
    /// Validation: Must be valid phone format (10 digits)
    /// </summary>
    public string CustomerPhone { get; set; } = string.Empty;

    /// <summary>
    /// When the order was created.
    /// Source: DO.Order.CreationTime
    /// Read-only: Set automatically to IConfig.Clock when order is created
    /// </summary>
    public DateTime OrderCreationTime { get; set; }

    /// <summary>
    /// Expected delivery completion time (if delivery in progress).
    /// Calculated by BL: DeliveryStartTime + (ActualDistance / AvgSpeed)
    /// Null if order is still Open (not yet picked up)
    /// Read-only
    /// </summary>
    public DateTime? ExpectedDeliveryTime { get; set; }

    /// <summary>
    /// Maximum allowed delivery time (deadline).
    /// Calculated by BL: OrderCreationTime + IConfig.MaxDeliveryRange
    /// Read-only
    /// </summary>
    public DateTime MaxDeliveryTime { get; set; }

    /// <summary>
    /// Current order status (Open/InTreatment/Supplied/Cancelled/Refused).
    /// Calculated by BL: Based on delivery history via OrderManager.CalculateOrderStatus
    /// Read-only
    /// </summary>
    public OrderStatus OrderStatus { get; set; }

    /// <summary>
    /// Schedule status (OnTime/InRisk/Late).
    /// Calculated by BL: Via OrderManager.CalculateScheduleStatus based on IConfig.Clock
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
    /// List of all deliveries (historical and current) for this order.
    /// Calculated by BL: Retrieved from IDal.Delivery.ReadAll(d => d.OrderId == this.OrderId)
    /// Null if no deliveries exist
    /// Read-only
    /// </summary>
    public List<DeliveryPerOrderInList>? Deliveries { get; set; }

    public override string ToString() =>
        $"Order #{OrderId} ({OrderType}): {Address}, " +
        $"Customer: {CustomerName}, " +
        $"Status: {OrderStatus}/{ScheduleStatus}, " +
        $"Created: {OrderCreationTime:g}, " +
        $"Deliveries: {Deliveries?.Count ?? 0}";
}
