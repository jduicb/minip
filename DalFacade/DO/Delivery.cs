namespace DO;

/// <summary>
/// Data transfer record representing a delivery assignment stored solely by the DAL for logistical tracking without business logic.
/// </summary>
public record Delivery
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int CourierId { get; set; }
    public DeliveryType TypeOfDelivery { get; set; }
    public DateTime TimeStartOfDelivery { get; set; }
    public double Distance { get; set; }
    public DeliveryStatus StatusOfTheEndDelivery { get; set; }
    public DateTime? TimeEndOfDelivery { get; set; }
}
