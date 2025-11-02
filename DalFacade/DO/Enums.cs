namespace DO;


/// <summary>
/// Identifies the type of vehicle a courier operates.
/// </summary>
public enum VehicleType { Car, Motorcycle, Bicycle, Foot }

/// <summary>
/// Specifies the available delivery service levels.
/// </summary>
public enum DeliveryType { Regular, Express }

/// <summary>
/// Describes the progress state of a delivery.
/// </summary>
public enum DeliveryStatus { Created, Assigned, PickedUp, Delivered, Canceled }

/// <summary>
/// Describes the lifecycle stages of an order.
/// </summary>
public enum OrderStatus { New, Preparing, Completed, Canceled }