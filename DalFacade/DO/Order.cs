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

    public int Id { get; set; }
    public DeliveryType TypeOfOrder { get; set; }
    public string? OrderDescription { get; set; }
    public string OrderAddress { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public double? Volume { get; set; }
    public double? Weight { get; set; }
    public bool IsFragile { get; set; }
    
    public DateTime CreationTime { get; set; }
}
