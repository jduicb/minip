/*
 * File Name: DataSource.cs
 * Project: dotNet5786_minip
 * Description: Defines the in-memory collections used by the DAL.
 * Author: Yossi Yossi
 * Creation Date: 03/11/2025
 */

namespace Dal;
using DO;

/// <summary>
/// Provides the in-memory storage collections used by the data access layer.
/// </summary>
/// <remarks>
/// Responsible for sharing lists of domain entities across DAL components.
/// </remarks>
internal static class DataSource
{
    internal static List<Order> Orders { get; } = new();
    internal static List<Delivery> Deliveries { get; } = new();
    internal static List<Courier> Couriers { get; } = new();

    /// <summary>
    /// Clears all entity collections.
    /// </summary>
    internal static void Reset()
    {
        Orders.Clear();
        Deliveries.Clear();
        Couriers.Clear();
    }
}
