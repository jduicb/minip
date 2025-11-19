namespace BO;

/// <summary>
/// Business Object representing a delivery record in an order's delivery history list.
/// Used when displaying all deliveries (historical and current) for a specific order.
/// Read-only entity - no validation required.
/// </summary>
public class DeliveryPerOrderInList
{
    /// <summary>
    /// Delivery ID.
    /// Source: DO.Delivery.Id
    /// Read-only
    /// </summary>
    public int DeliveryId { get; set; }

    /// <summary>
    /// Courier ID assigned to this delivery.
    /// Source: DO.Delivery.CourierId
    /// Can be 0 for dummy cancellation deliveries
    /// Read-only
    /// </summary>
    public int? CourierId { get; set; }

    /// <summary>
    /// Name of the courier who handled this delivery.
    /// Calculated by BL: Retrieved from IDal.Courier.Read(CourierId)
    /// Read-only
    /// </summary>
    public string CourierName { get; set; } = string.Empty;

    /// <summary>
    /// Type of delivery/vehicle used.
    /// Source: DO.Delivery.DeliveryType (mapped to BO.DeliveryType)
    /// Read-only
    /// </summary>
    public DeliveryType DeliveryType { get; set; }

    /// <summary>
    /// When the delivery started.
    /// Source: DO.Delivery.StartTime
    /// Read-only
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// How the delivery concluded.
    /// Source: DO.Delivery.FinishType (mapped to BO.DeliveryFinishType)
    /// Null if delivery is still in progress
    /// Read-only
    /// </summary>
    public DeliveryFinishType? FinishType { get; set; }

    /// <summary>
    /// When the delivery ended.
    /// Source: DO.Delivery.EndTime
    /// Null if delivery is still in progress
    /// Read-only
    /// </summary>
    public DateTime? EndTime { get; set; }

    public override string ToString() =>
        $"Delivery #{DeliveryId}" +
        $"{(CourierId.HasValue ? $" by Courier #{CourierId.Value}" : " (System)")} " +
        $"({DeliveryType}): Started {StartTime:g}" +
        $"{(EndTime.HasValue ? $", Ended {EndTime:g} ({FinishType})" : " - In Progress")}";
}
