namespace BO;

/// <summary>
/// Business Object representing a closed/completed delivery in a courier's history.
/// Used in courier's delivery history screen.
/// Read-only entity - no validation required.
/// </summary>
public class ClosedDeliveryInList
{
    /// <summary>
    /// Delivery ID.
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
    /// Source: DO.Order.OrderType (via OrderId lookup)
    /// Read-only
    /// </summary>
    public OrderType OrderType { get; set; }

    /// <summary>
    /// Full delivery address.
    /// Source: DO.Order.Address (via OrderId lookup)
    /// Read-only
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Type of delivery/vehicle used.
    /// Source: DO.Delivery.DeliveryType (mapped to BO.DeliveryType)
    /// Read-only
    /// </summary>
    public DeliveryType DeliveryType { get; set; }

    /// <summary>
    /// Actual travel distance (in km).
    /// Source: DO.Delivery.Distance
    /// Null if distance was not recorded
    /// Read-only
    /// </summary>
    public double? ActualDistance { get; set; }

    /// <summary>
    /// When the delivery started (courier picked up the order).
    /// Source: DO.Delivery.StartTime
    /// Read-only
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// Total delivery duration.
    /// Calculated by BL: EndTime - StartTime
    /// Read-only
    /// </summary>
    public TimeSpan CompletionTime { get; set; }

    /// <summary>
    /// How the delivery concluded.
    /// Source: DO.Delivery.FinishType (mapped to BO.DeliveryFinishType)
    /// Null if delivery status is unclear (should not happen for closed deliveries)
    /// Read-only
    /// </summary>
    public DeliveryFinishType? FinishType { get; set; }

    public override string ToString() =>
        $"Order #{OrderId} ({OrderType}): " +
        $"{Address}, {DeliveryType}, " +
        $"Distance: {ActualDistance?.ToString("F2") ?? "N/A"}km, " +
        $"Duration: {CompletionTime:hh\\:mm\\:ss}, " +
        $"Result: {FinishType}";
}
