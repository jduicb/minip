namespace BO;

/// <summary>
/// Business Object representing a courier with calculated statistics and current delivery status.
/// Used in courier management screens and courier detail views.
/// </summary>
public class Courier
{
    /// <summary>
    /// Courier's ID number (Israeli ID format).
    /// Source: DO.Courier.Id
    /// </summary>
    public int CourierId { get; set; }

    /// <summary>
    /// Full name (first + last name).
    /// Source: DO.Courier.FullName
    /// Editable by: Admin or Courier themselves
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Mobile phone number.
    /// Source: DO.Courier.PhoneNumber
    /// Editable by: Admin or Courier themselves
    /// Validation: Must be valid phone format (10 digits)
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Email address.
    /// Source: DO.Courier.Email
    /// Editable by: Admin or Courier themselves
    /// Validation: Must be valid email format
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Password for authentication.
    /// Source: DO.Courier.Password
    /// Editable by: Admin or Courier themselves
    /// Note: Optional feature - may not be implemented if authentication extension is not used
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Whether the courier is currently active in the system.
    /// Source: DO.Courier.Active
    /// Editable by: Admin only
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Maximum air distance (in km) the courier is willing to travel.
    /// Source: DO.Courier.MaxDistance
    /// Editable by: Admin or Courier themselves
    /// Validation: Cannot exceed system MaxDistance configuration
    /// Null means no distance limit for this courier
    /// </summary>
    public double? MaxDistance { get; set; }

    /// <summary>
    /// Type of vehicle/delivery method used by courier.
    /// Source: DO.Courier.TypeOfVehicle (mapped to BO.DeliveryType)
    /// Editable by: Admin or Courier themselves
    /// Note: Cannot be changed while courier has active delivery
    /// </summary>
    public DeliveryType DeliveryType { get; set; }

    /// <summary>
    /// Date and time when courier started working for the company.
    /// Source: DO.Courier.StartToWork
    /// Read-only: Set automatically when courier is created (using IConfig.Clock)
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Number of deliveries completed on time (before or at MaxDeliveryTime).
    /// Calculated by BL: Count of deliveries with FinishType == "Supplied" AND EndTime <= MaxDeliveryTime
    /// Read-only
    /// </summary>
    public int OnTimeDeliveries { get; set; }

    /// <summary>
    /// Number of deliveries completed late (after MaxDeliveryTime).
    /// Calculated by BL: Count of deliveries with FinishType == "Supplied" AND EndTime > MaxDeliveryTime
    /// Read-only
    /// </summary>
    public int LateDeliveries { get; set; }

    /// <summary>
    /// Current order being handled by the courier (if any).
    /// Calculated by BL: Find DO.Delivery where CourierId == this courier AND EndTime == null
    /// Null if courier is not currently handling any delivery
    /// Read-only
    /// </summary>
    public OrderInProgress? CurrentOrder { get; set; }

    public override string ToString() =>
        $"Courier #{CourierId}: {FullName}, {DeliveryType}, " +
        $"Active: {IsActive}, On-Time: {OnTimeDeliveries}, Late: {LateDeliveries}" +
        $"{(CurrentOrder != null ? $", Current Order: #{CurrentOrder.OrderId}" : "")}";
}
