using Helpers;

namespace BO;

/// <summary>
/// Represents an order with details and delivery data.
/// </summary>
public class Order
{
    /// <summary>
    /// Order id.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Order type.
    /// </summary>
    public OrderType OrderType { get; set; }

    /// <summary>
    /// Order description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Delivery address.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Address latitude.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Address longitude.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Air distance from company to address.
    /// </summary>
    public double AirDistance { get; set; }

    /// <summary>
    /// Customer name.
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Customer phone.
    /// </summary>
    public string CustomerPhone { get; set; } = string.Empty;

    /// <summary>
    /// Package volume.
    /// </summary>
    public double? Volume { get; set; }

    /// <summary>
    /// Package weight.
    /// </summary>
    public double? Weight { get; set; }

    /// <summary>
    /// Indicates whether the package is fragile.
    /// </summary>
    public bool IsFragile { get; set; }

    /// <summary>
    /// Order creation time.
    /// </summary>
    public DateTime OrderCreationTime { get; set; }

    /// <summary>
    /// Expected delivery time.
    /// </summary>
    public DateTime ExpectedDeliveryTime { get; set; }

    /// <summary>
    /// Maximum delivery time.
    /// </summary>
    public DateTime MaxDeliveryTime { get; set; }

    /// <summary>
    /// Order status.
    /// </summary>
    public OrderStatus OrderStatus { get; set; }

    /// <summary>
    /// Schedule status.
    /// </summary>
    public ScheduleStatus ScheduleStatus { get; set; }

    /// <summary>
    /// Remaining time until deadline.
    /// </summary>
    public TimeSpan RemainingTime { get; set; }

    /// <summary>
    /// Related deliveries.
    /// </summary>
    public List<DeliveryPerOrderInList>? Deliveries { get; set; }

    public override string ToString() => this.ToStringProperty();
}
