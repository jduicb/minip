/*
 * File Name: DataSource.cs
 * Project: dotNet5786_minip
 * Description: Defines the in-memory collections and synchronization primitives used by the DAL.
 * Author: Yossi Yossi
 * Creation Date: 03/11/2025
 */



namespace Dal;
using DO;
using DalApi;

/// <summary>
/// Provides the in-memory storage collections used by the data access layer.
/// </summary>
/// <remarks>
/// Responsible for sharing synchronized lists of domain entities across DAL components.
/// </remarks>
internal static class DataSource
{
    internal static readonly object SyncRoot = new();

    internal static List<DO.Order> Orders = new();
    internal static List<DO.Delivery> Deliveries = new();
    internal static List<DO.Courier> Couriers = new();
}
