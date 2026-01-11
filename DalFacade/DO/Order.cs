namespace DO;

/// <summary>
/// Data transfer record representing a customer delivery request.
/// </summary>
public record Order
{
    /// <summary>
    /// Parameterless constructor required by XmlSerializer.
    /// </summary>
    public Order() { }

    /// <summary>
    /// Gets or sets the unique identifier of the order.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the priority or type of the order delivery.
    /// </summary>
    public DeliveryType TypeOfOrder { get; set; }

    /// <summary>
    /// Gets or sets the description of the order contents or special instructions.
    /// </summary>
    public string? OrderDescription { get; set; }

    /// <summary>
    /// Gets or sets the delivery destination address.
    /// </summary>
    public string OrderAddress { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the latitude coordinate of the delivery location.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Gets or sets the longitude coordinate of the delivery location.
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// Gets or sets the name of the customer who placed the order.
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the contact phone number of the customer.
    /// </summary>
    public string CustomerPhone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the volume of the package.
    /// </summary>
    public double? Volume { get; set; }

    /// <summary>
    /// Gets or sets the weight of the package.
    /// </summary>
    public double? Weight { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the package contains fragile items.
    /// </summary>
    public bool IsFragile { get; set; }
    
    /// <summary>
    /// Gets or sets the time when the order was created.
    /// </summary>
    public DateTime CreationTime { get; set; }
}
