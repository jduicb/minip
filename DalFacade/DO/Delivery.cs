namespace DO;

/// <summary>
/// Data transfer record representing a delivery assignment maintained exclusively by the DAL data source.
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
