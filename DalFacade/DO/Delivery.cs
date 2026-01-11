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
    /// Gets or sets the unique identifier of the delivery.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the associated order.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the courier assigning the delivery.
    /// </summary>
    public int CourierId { get; set; }

    /// <summary>
    /// Gets or sets the delivery urgency level or type.
    /// </summary>
    public DeliveryType TypeOfDelivery { get; set; }

    /// <summary>
    /// Gets or sets the time when the delivery process started.
    /// </summary>
    public DateTime TimeStartOfDelivery { get; set; }

    /// <summary>
    /// Gets or sets the total distance of the delivery.
    /// </summary>
    public double? Distance { get; set; }

    /// <summary>
    /// Gets or sets the final status of the delivery completion.
    /// </summary>
    public DeliveryStatus? StatusOfTheEndDelivery { get; set; }

    /// <summary>
    /// Gets or sets the time when the delivery was completed or finalized.
    /// </summary>
    public DateTime? TimeEndOfDelivery { get; set; }
}
