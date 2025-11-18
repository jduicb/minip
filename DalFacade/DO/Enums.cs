namespace DO;


/// <summary>
/// Specifies vehicle types operated by couriers.
/// </summary>
public enum VehicleType
{
    Car,
    Motorcycle,
    Bicycle,
    Foot
}

/// <summary>
/// Specifies the delivery service levels handled by the DAL.
/// </summary>
public enum DeliveryType
{
    Regular,
    Express
}

/// <summary>
/// Describes the delivery progress tracked by the DAL.
/// </summary>
public enum DeliveryStatus
{
    Created,
    Assigned,
    PickedUp,
    Delivered,
    Canceled,
    Cancelled = Canceled, // Alias for Canceled
    Failed,
    Refused
}

/// <summary>
/// Describes the order lifecycle tracked by the DAL.
/// </summary>
public enum OrderStatus
{
    New,
    Preparing,
    Completed,
    Canceled
}