namespace BO;

/// <summary>
/// Represents the role of a user in the system.
/// Used for authentication and authorization in BIApi methods.
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Administrator role with full system access.
    /// </summary>
    Admin,

    /// <summary>
    /// Courier role with limited access to their own data and delivery operations.
    /// </summary>
    Courier
}

/// <summary>
/// Represents the logical status of an order in the business layer.
/// Calculated based on delivery history (DO.Delivery records).
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// Order has been created but not yet assigned to any courier.
    /// No deliveries exist or all previous deliveries failed/were refused.
    /// </summary>
    Open,

    /// <summary>
    /// Order is currently being handled by a courier.
    /// Latest delivery has StartTime but no EndTime.
    /// </summary>
    InTreatment,

    /// <summary>
    /// Order was successfully delivered to the customer.
    /// Latest delivery has FinishType = "Supplied".
    /// </summary>
    Supplied,

    /// <summary>
    /// Order was cancelled by manager or system.
    /// Latest delivery has FinishType = "Cancelled".
    /// </summary>
    Cancelled,

    /// <summary>
    /// Customer refused to accept the delivery.
    /// Latest delivery has FinishType = "Refused".
    /// </summary>
    Refused
}

/// <summary>
/// Represents the time-based status of an order or delivery.
/// Calculated based on IConfig.Clock, MaxDeliveryTime, and RiskRange.
/// </summary>
public enum ScheduleStatus
{
    /// <summary>
    /// Order/delivery is on schedule.
    /// Current time is before (MaxDeliveryTime - RiskRange).
    /// </summary>
    OnTime,

    /// <summary>
    /// Order/delivery is at risk of being late.
    /// Current time is between (MaxDeliveryTime - RiskRange) and MaxDeliveryTime.
    /// </summary>
    InRisk,

    /// <summary>
    /// Order/delivery is late.
    /// For open/in-treatment: Current time > MaxDeliveryTime.
    /// For completed: EndTime > MaxDeliveryTime.
    /// </summary>
    Late
}

/// <summary>
/// Represents the type/priority of an order.
/// Maps to DO.DeliveryType for compatibility with DAL layer.
/// </summary>
public enum OrderType
{
    /// <summary>
    /// Standard delivery with normal priority.
    /// </summary>
    Regular,

    /// <summary>
    /// High-priority delivery requiring faster service.
    /// </summary>
    Express
}

/// <summary>
/// Represents the vehicle type used by a courier.
/// Maps to DO.VehicleType for compatibility with DAL layer.
/// </summary>
public enum DeliveryType
{
    /// <summary>
    /// Delivery by car (fastest, longest range).
    /// </summary>
    Car,

    /// <summary>
    /// Delivery by motorcycle (fast, good range).
    /// </summary>
    Motorcycle,

    /// <summary>
    /// Delivery by bicycle (moderate speed, medium range).
    /// </summary>
    Bicycle,

    /// <summary>
    /// Delivery on foot (slowest, shortest range).
    /// </summary>
    Foot
}

/// <summary>
/// Represents how a delivery was concluded.
/// Used when courier finishes a delivery (IOrder.FinishDelivery).
/// </summary>
public enum DeliveryFinishType
{
    /// <summary>
    /// Package successfully delivered to customer.
    /// </summary>
    Supplied,

    /// <summary>
    /// Customer was not found at the delivery location.
    /// Order returns to "Open" status.
    /// </summary>
    CustomerNotFound,

    /// <summary>
    /// Customer refused to accept the delivery.
    /// Order moves to "Refused" status.
    /// </summary>
    CustomerRefused,

    /// <summary>
    /// Delivery was cancelled (by manager or system).
    /// Order moves to "Cancelled" status.
    /// </summary>
    Cancelled,

    /// <summary>
    /// Delivery failed due to technical issues (e.g., distance calculation failure).
    /// Order returns to "Open" status.
    /// </summary>
    Failed
}

/// <summary>
/// Properties by which courier lists can be sorted.
/// Used in ICourier.GetCourierList.
/// </summary>
public enum CourierSortProperty
{
    /// <summary>
    /// Sort by courier ID (default).
    /// </summary>
    Id,

    /// <summary>
    /// Sort by courier name alphabetically.
    /// </summary>
    Name,

    /// <summary>
    /// Sort by active status (active first).
    /// </summary>
    IsActive,

    /// <summary>
    /// Sort by delivery type/vehicle.
    /// </summary>
    DeliveryType,

    /// <summary>
    /// Sort by start date (newest first).
    /// </summary>
    StartDate,

    /// <summary>
    /// Sort by number of on-time deliveries (descending).
    /// </summary>
    OnTimeDeliveries,

    /// <summary>
    /// Sort by number of late deliveries (ascending).
    /// </summary>
    LateDeliveries
}

/// <summary>
/// Properties by which order lists can be filtered.
/// Used in IOrder.GetOrderList.
/// </summary>
public enum OrderFilterProperty
{
    /// <summary>
    /// Filter by order status (Open, InTreatment, etc.).
    /// </summary>
    OrderStatus,

    /// <summary>
    /// Filter by schedule status (OnTime, InRisk, Late).
    /// </summary>
    ScheduleStatus,

    /// <summary>
    /// Filter by order type (Regular, Express).
    /// </summary>
    OrderType,

    /// <summary>
    /// Filter by address pattern (contains).
    /// </summary>
    Address,

    /// <summary>
    /// Filter by customer name (contains).
    /// </summary>
    CustomerName
}

/// <summary>
/// Properties by which order lists can be sorted.
/// Used in IOrder.GetOrderList.
/// </summary>
public enum OrderSortProperty
{
    /// <summary>
    /// Sort by order ID.
    /// </summary>
    Id,

    /// <summary>
    /// Sort by order status (default).
    /// </summary>
    OrderStatus,

    /// <summary>
    /// Sort by schedule status.
    /// </summary>
    ScheduleStatus,

    /// <summary>
    /// Sort by order type.
    /// </summary>
    OrderType,

    /// <summary>
    /// Sort by air distance from company.
    /// </summary>
    AirDistance,

    /// <summary>
    /// Sort by remaining time (ascending).
    /// </summary>
    RemainingTime,

    /// <summary>
    /// Sort by creation time (newest first).
    /// </summary>
    CreationTime
}

/// <summary>
/// Properties by which open order lists can be sorted.
/// Used in IOrder.GetOpenOrdersForCourier.
/// </summary>
public enum OpenOrderSortProperty
{
    /// <summary>
    /// Sort by order ID.
    /// </summary>
    Id,

    /// <summary>
    /// Sort by order type.
    /// </summary>
    OrderType,

    /// <summary>
    /// Sort by air distance (ascending - closest first).
    /// </summary>
    AirDistance,

    /// <summary>
    /// Sort by actual distance (ascending - shortest route first).
    /// </summary>
    ActualDistance,

    /// <summary>
    /// Sort by estimated delivery time (ascending - quickest first).
    /// </summary>
    EstimatedTime,

    /// <summary>
    /// Sort by schedule status (OnTime before InRisk before Late).
    /// </summary>
    ScheduleStatus,

    /// <summary>
    /// Sort by remaining time (ascending - most urgent first).
    /// </summary>
    RemainingTime
}

/// <summary>
/// Properties by which closed delivery lists can be sorted.
/// Used in IOrder.GetClosedDeliveriesForCourier.
/// </summary>
public enum ClosedDeliverySortProperty
{
    /// <summary>
    /// Sort by delivery ID.
    /// </summary>
    DeliveryId,

    /// <summary>
    /// Sort by order ID.
    /// </summary>
    OrderId,

    /// <summary>
    /// Sort by order type.
    /// </summary>
    OrderType,

    /// <summary>
    /// Sort by delivery type/vehicle used.
    /// </summary>
    DeliveryType,

    /// <summary>
    /// Sort by start time (newest first).
    /// </summary>
    StartTime,

    /// <summary>
    /// Sort by completion time duration (quickest first).
    /// </summary>
    CompletionTime,

    /// <summary>
    /// Sort by finish type.
    /// </summary>
    FinishType,

    /// <summary>
    /// Sort by actual distance traveled.
    /// </summary>
    ActualDistance
}

/// <summary>
/// Time units for advancing the system clock.
/// Used in IAdmin.ForwardClock.
/// </summary>
public enum TimeUnit
{
    /// <summary>
    /// Advance clock by one minute.
    /// </summary>
    Minute,

    /// <summary>
    /// Advance clock by one hour.
    /// </summary>
    Hour,

    /// <summary>
    /// Advance clock by one day.
    /// </summary>
    Day,

    /// <summary>
    /// Advance clock by one week.
    /// </summary>
    Week,

    /// <summary>
    /// Advance clock by one month.
    /// </summary>
    Month,

    /// <summary>
    /// Advance clock by one year.
    /// </summary>
    Year
}

/// <summary>
/// Configuration variable names for getter/setter operations.
/// Used in IAdmin.GetConfigVariable and IAdmin.SetConfigVariable.
/// </summary>
public enum ConfigVariable
{
    /// <summary>
    /// Company address string.
    /// </summary>
    CompanyAddress,

    /// <summary>
    /// Maximum delivery distance in kilometers.
    /// </summary>
    MaxDeliveryDistance,

    /// <summary>
    /// Average speed for car deliveries (km/h).
    /// </summary>
    AvgSpeedCar,

    /// <summary>
    /// Average speed for motorcycle deliveries (km/h).
    /// </summary>
    AvgSpeedMotorcycle,

    /// <summary>
    /// Average speed for bicycle deliveries (km/h).
    /// </summary>
    AvgSpeedBicycle,

    /// <summary>
    /// Average speed for on-foot deliveries (km/h).
    /// </summary>
    AvgSpeedFoot,

    /// <summary>
    /// Time range before max delivery time that marks order as "at risk".
    /// </summary>
    RiskRange,

    /// <summary>
    /// Maximum allowed delivery time from order creation.
    /// </summary>
    MaxDeliveryRange,

    /// <summary>
    /// Inactivity period after which courier is marked as inactive.
    /// </summary>
    InactivityRange
}


