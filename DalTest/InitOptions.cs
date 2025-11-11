namespace DalTest;

/// <summary>
/// Configuration options for data initialization.
/// </summary>
public sealed class InitOptions
{
    /// <summary>
    /// Whether to call ResetDB() before seeding (default: true).
    /// </summary>
    public bool ResetFirst { get; init; } = true;

    /// <summary>
    /// Number of couriers to create.
    /// </summary>
 public int NumCouriers { get; init; } = 10;

    /// <summary>
    /// Number of orders to create.
    /// </summary>
    public int NumOrders { get; init; } = 20;

    /// <summary>
    /// Number of deliveries to create (must be ? min(NumOrders, NumCouriers) for 1:1 mapping).
 /// </summary>
    public int NumDeliveries { get; init; } = 15;

    /// <summary>
    /// Random seed for reproducibility.
    /// </summary>
    public int Seed { get; init; } = 42;

    /// <summary>
    /// Whether to allow multiple deliveries per order (default: false for Stage 1-2).
    /// </summary>
    public bool AllowMultipleDeliveriesPerOrder { get; init; } = false;
}
