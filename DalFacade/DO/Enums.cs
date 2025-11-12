namespace DO;

/// <summary>
/// Data transfer enumeration representing courier vehicle types tracked by the DAL.
/// </summary>
public enum VehicleType
{
    Car,
    Motorcycle,
    Bicycle,
    Foot
}

/// <summary>
/// Data transfer enumeration representing delivery service levels tracked by the DAL.
/// </summary>
public enum DeliveryType
{
    Regular,
    Express
}

/// <summary>
/// Data transfer enumeration representing the delivery progress managed by the DAL.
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
/// Data transfer enumeration representing the order lifecycle managed by the DAL.
/// </summary>
public enum OrderStatus
{
    New,
    Preparing,
    Completed,
    Canceled
}

