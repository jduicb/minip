namespace DO;

/// <summary>
/// Data transfer enumeration representing courier vehicle types stored solely by the DAL for persistence without business logic.
/// </summary>
public enum VehicleType
{
    Car,
    Motorcycle,
    Bicycle,
    Foot
}

/// <summary>
/// Data transfer enumeration representing delivery service levels stored solely by the DAL for persistence without business logic.
/// </summary>
public enum DeliveryType
{
    Regular,
    Express
}

/// <summary>
/// Data transfer enumeration representing delivery progress stored solely by the DAL for persistence without business logic.
/// </summary>
public enum DeliveryStatus
{
    Created,
    Assigned,
    PickedUp,
    Delivered,
    Canceled
}

/// <summary>
/// Data transfer enumeration representing the order lifecycle stored solely by the DAL for persistence without business logic.
/// </summary>
public enum OrderStatus
{
    New,
    Preparing,
    Completed,
    Canceled
}

