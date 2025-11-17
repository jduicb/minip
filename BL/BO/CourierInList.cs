namespace BO;

/// <summary>
/// Business Object representing a courier in a list view (lightweight version).
/// Used in courier management list screens.
/// Read-only entity - no validation required.
/// </summary>
public class CourierInList
{
    /// <summary>
    /// Courier's ID number.
    /// Source: DO.Courier.Id
    /// Read-only
    /// </summary>
    public int CourierId { get; set; }

    /// <summary>
    /// Full name of the courier.
    /// Source: DO.Courier.FullName
    /// Read-only
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Whether the courier is currently active.
    /// Source: DO.Courier.Active
    /// Read-only
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Type of delivery/vehicle used by courier.
    /// Source: DO.Courier.TypeOfVehicle (mapped to BO.DeliveryType)
    /// Read-only
    /// </summary>
    public DeliveryType DeliveryType { get; set; }

    /// <summary>
    /// Date when courier started working.
    /// Source: DO.Courier.StartToWork
    /// Read-only
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Number of on-time deliveries.
    /// Calculated by BL: Count of deliveries with FinishType == "Supplied" AND EndTime <= MaxDeliveryTime
    /// Read-only
    /// </summary>
    public int OnTimeDeliveries { get; set; }

    /// <summary>
    /// Number of late deliveries.
    /// Calculated by BL: Count of deliveries with FinishType == "Supplied" AND EndTime > MaxDeliveryTime
    /// Read-only
    /// </summary>
    public int LateDeliveries { get; set; }

    /// <summary>
    /// ID of the order currently being handled by this courier (if any).
    /// Calculated by BL: OrderId from active delivery (EndTime == null)
    /// Null if courier has no active delivery
    /// Read-only
    /// </summary>
    public int? CurrentOrderId { get; set; }

    public override string ToString() =>
        $"Courier #{CourierId}: {Name} ({DeliveryType}), " +
        $"Active: {IsActive}, Stats: {OnTimeDeliveries}?/{LateDeliveries}?" +
        $"{(CurrentOrderId.HasValue ? $", Handling Order #{CurrentOrderId}" : "")}";
}
