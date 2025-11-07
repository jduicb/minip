namespace Dal;
using DO;

/// <summary>
/// Provides DAL-only in-memory storage collections without business validations.
/// </summary>
internal static class DataSource
{
    internal static List<Order> Orders { get; } = new();
    internal static List<Delivery> Deliveries { get; } = new();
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
