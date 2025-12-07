namespace DO;


/// <summary>
/// Data transfer record representing a delivery assigned to a courier.
/// </summary>
public record Delivery
{
    /// <summary>
    /// Parameterless constructor required by XmlSerializer.
    /// </summary>
    public Delivery() { }

    /// <summary>
    /// Gets or sets the unique identifier of the delivery record.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the related order identifier.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Gets or sets the courier assigned to the delivery.
    /// </summary>
    public int CourierId { get; set; }

    /// <summary>
    /// Gets or sets the type of delivery being executed.
    /// </summary>
    public DeliveryType TypeOfDelivery { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the delivery was started.
    /// </summary>
    public DateTime TimeStartOfDelivery { get; set; }

    /// <summary>
    /// Gets or sets the expected delivery distance in kilometers.
    /// </summary>
    public double? Distance { get; set; }

    /// <summary>
    /// Gets or sets the completion status of the delivery.
    /// </summary>
    public DeliveryStatus? StatusOfTheEndDelivery { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the delivery was completed.
    /// </summary>
    public DateTime? TimeEndOfDelivery { get; set; }
}
