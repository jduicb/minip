namespace Dal;
using DO;

/// <summary>
/// Provides DAL-only in-memory storage collections without business validations.
/// </summary>
internal static class DataSource
{
    /// <summary>
    /// In-memory storage list for order entities.
    /// </summary>
    internal static List<Order> Orders { get; } = new();

    /// <summary>
    /// In-memory storage list for delivery entities.
    /// </summary>
    internal static List<Delivery> Deliveries { get; } = new();

    /// <summary>
    /// In-memory storage list for courier entities.
    /// </summary>
    internal static List<Courier> Couriers { get; } = new();

    /// <summary>
    /// Clears all DAL entity collections in memory.
    /// </summary>
    internal static void Reset()
    {
        Orders.Clear();
        Deliveries.Clear();
        Couriers.Clear();
    }
}
