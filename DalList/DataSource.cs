namespace Dal;

using System.Collections.Generic;
using DO;

/// <summary>
/// Provides DAL-only technical in-memory storage collections with no business logic or validations.
/// </summary>
internal static class DataSource
{
    internal static List<Order> Orders { get; } = new();
    internal static List<Delivery> Deliveries { get; } = new();
    internal static List<Courier> Couriers { get; } = new();

    /// <summary>
    /// Clears all DAL entity collections in the technical in-memory store.
    /// </summary>
    internal static void Reset()
    {
        Orders.Clear();
        Deliveries.Clear();
        Couriers.Clear();
    }
}
