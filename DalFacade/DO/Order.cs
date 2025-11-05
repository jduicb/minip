namespace DO;


/// <summary>
/// Represents a customer order requesting a delivery service.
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
