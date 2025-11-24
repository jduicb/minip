namespace DO;

/// <summary>
/// Data transfer record representing a customer delivery request stored solely by the DAL for persistence without business logic.
/// </summary>
public record Order
{
    public int Id { get; set; }
    public DeliveryType TypeOfOrder { get; set; }
    public string? OrderDescription { get; set; }
    public string OrderAddress { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string CustomerName { get; set; }
    public string CustomerPhone { get; set; }
}
