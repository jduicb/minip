using BO;
using System.Runtime.CompilerServices;

namespace Helpers;

/// <summary>
/// Internal BL manager for Delivery entity logic.
/// Provides helper methods for delivery-related calculations and statistics.
/// </summary>
internal static class DeliveryManager
{
    private static readonly DalApi.IDal s_dal = DalApi.Factory.Get;
    internal static readonly ObserverManager Observers = new(); //stage 5

    /// <summary>
    /// Calculates the average completion time for all delivered orders by a specific courier.
    /// </summary>
    /// <param name="courierId">The courier ID</param>
    /// <returns>Average completion time, or null if no deliveries were completed</returns>
    internal static TimeSpan? GetAverageCompletionTime(int courierId)
    {
        var deliveries = s_dal.Delivery.ReadAll()
            .Where(d => d.CourierId == courierId && 
                       d.TimeEndOfDelivery.HasValue && 
                       d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered)
            .ToList();

        if (!deliveries.Any())
            return null;

        var totalTime = TimeSpan.Zero;
        foreach (var delivery in deliveries)
        {
            totalTime += delivery.TimeEndOfDelivery!.Value - delivery.TimeStartOfDelivery;
        }

        return TimeSpan.FromTicks(totalTime.Ticks / deliveries.Count);
    }

    /// <summary>
    /// Calculates the success rate (percentage of successful deliveries) for a courier.
    /// </summary>
    /// <param name="courierId">The courier ID</param>
    /// <returns>Success rate as percentage (0-100), or null if no deliveries</returns>
    internal static double? GetSuccessRate(int courierId)
    {
        var allDeliveries = s_dal.Delivery.ReadAll()
            .Where(d => d.CourierId == courierId && d.TimeEndOfDelivery.HasValue)
            .ToList();

        if (!allDeliveries.Any())
            return null;

        var successfulDeliveries = allDeliveries
            .Count(d => d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered);

        return (successfulDeliveries * 100.0) / allDeliveries.Count;
    }

    /// <summary>
    /// Gets the total distance traveled by a courier across all completed deliveries.
    /// </summary>
    /// <param name="courierId">The courier ID</param>
    /// <returns>Total distance in kilometers</returns>
    internal static double GetTotalDistance(int courierId)
    {
        var courier = s_dal.Courier.Read(courierId)
            ?? throw new BlDoesNotExistException($"Courier {courierId} not found");

        var deliveries = s_dal.Delivery.ReadAll()
            .Where(d => d.CourierId == courierId && d.TimeEndOfDelivery.HasValue)
            .ToList();

        double totalDistance = 0;

        foreach (var delivery in deliveries)
        {
            try
            {
                var order = s_dal.Order.Read(delivery.OrderId);
                if (order != null)
                {
                    var distance = Tools.GetDistance(
                        s_dal.Config.CompanyAddress,
                        order.OrderAddress,
                        (DeliveryType)courier.TypeOfVehicle
                    );
                    
                    if (distance.HasValue)
                        totalDistance += distance.Value;
                }
            }
            catch
            {
                // Skip deliveries where distance can't be calculated
            }
        }

        return totalDistance;
    }

    /// <summary>
    /// Checks if a delivery is currently late (past the maximum delivery time).
    /// </summary>
    /// <param name="deliveryId">The delivery ID</param>
    /// <returns>True if delivery is late and still active, false otherwise</returns>
    internal static bool IsDeliveryLate(int deliveryId)
    {
        var delivery = s_dal.Delivery.Read(deliveryId);
        if (delivery == null || delivery.TimeEndOfDelivery.HasValue)
            return false; // Delivery doesn't exist or is already completed

        var order = s_dal.Order.Read(delivery.OrderId);
        if (order == null)
            return false;

        var maxDeliveryTime = order.CreationTime + s_dal.Config.OrderTakingTime;
        return AdminManager.Now > maxDeliveryTime;
    }

    /// <summary>
    /// Gets all currently active (not completed) deliveries in the system.
    /// </summary>
    /// <returns>Enumerable of active delivery IDs</returns>
    internal static IEnumerable<int> GetActiveDeliveryIds()
    {
        return s_dal.Delivery.ReadAll()
            .Where(d => !d.TimeEndOfDelivery.HasValue)
            .Select(d => d.Id);
    }

    /// <summary>
    /// Checks if a courier has any delivery history (for deletion validation).
    /// </summary>
    /// <param name="courierId">The courier ID</param>
    /// <returns>True if courier has delivery history, false otherwise</returns>
    internal static bool HasDeliveryHistory(int courierId)
    {
        return s_dal.Delivery.ReadAll()
            .Any(d => d.CourierId == courierId);
    }
}
