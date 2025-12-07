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
    /// Gets or sets the requested delivery type for the order.
    /// </summary>
    public DeliveryType TypeOfOrder { get; set; }

    /// <summary>
    /// Gets or sets the optional free-text description supplied by the customer.
    /// </summary>
    public string? OrderDescription { get; set; }

    /// <summary>
    /// Gets or sets the destination address for the order.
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
    /// Gets or sets the name of the customer placing the order.
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the phone number of the customer.
    /// </summary>
    public string CustomerPhone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the package volume in cubic meters, when provided.
    /// </summary>
    public double? Volume { get; set; }

    /// <summary>
    /// Gets or sets the package weight in kilograms, when provided.
    /// </summary>
    public double? Weight { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the package is fragile.
    /// </summary>
    public bool IsFragile { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the order was created.
    /// </summary>
    public DateTime CreationTime { get; set; }
}
