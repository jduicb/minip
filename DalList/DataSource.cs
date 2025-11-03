

namespace Dal;
using DO;
using DalApi;

internal static class DataSource
{
    internal static readonly object SyncRoot = new();

    internal static List<DO.Order> Orders = new();
    internal static List<DO.Delivery> Deliveries = new();
    internal static List<DO.Courier> Couriers = new();
}
