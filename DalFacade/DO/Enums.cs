namespace DO;


/// <summary>
/// Specifies vehicle types operated by couriers.
/// </summary>
public enum VehicleType
{
    /// <summary>
    /// Standard car vehicle.
    /// </summary>
    Car,
    /// <summary>
    /// Motorcycle vehicle.
    /// </summary>
    Motorcycle,
    /// <summary>
    /// Bicycle vehicle.
    /// </summary>
    Bicycle,
    /// <summary>
    /// On-foot delivery.
    /// </summary>
    Foot
}

/// <summary>
/// Specifies the delivery service levels handled by the DAL.
/// </summary>
public enum DeliveryType
{
    /// <summary>
    /// Standard delivery speed.
    /// </summary>
    Regular,
    /// <summary>
    /// Expedited delivery speed.
    /// </summary>
    Express
}

/// <summary>
/// Describes the delivery progress tracked by the DAL.
/// </summary>
public enum DeliveryStatus
{
    /// <summary>
    /// Delivery request has been created.
    /// </summary>
    Created,
    /// <summary>
    /// Delivery has been assigned to a courier.
    /// </summary>
    Assigned,
    /// <summary>
    /// Package has been picked up by the courier.
    /// </summary>
    PickedUp,
    /// <summary>
    /// Package has been successfully delivered.
    /// </summary>
    Delivered,
    /// <summary>
    /// Delivery was canceled.
    /// </summary>
    Canceled,
    /// <summary>
    /// Alias for Canceled.
    /// </summary>
    Cancelled = Canceled, // Alias for Canceled
    /// <summary>
    /// Delivery failed due to an error.
    /// </summary>
    Failed,
    /// <summary>
    /// Delivery was refused by the recipient.
    /// </summary>
    Refused
}

/// <summary>
/// Describes the order lifecycle tracked by the DAL.
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// Order is newly created.
    /// </summary>
    New,
    /// <summary>
    /// Order is being prepared.
    /// </summary>
    Preparing,
    /// <summary>
    /// Order is completed.
    /// </summary>
    Completed,
    /// <summary>
    /// Order is canceled.
    /// </summary>
    Canceled
}