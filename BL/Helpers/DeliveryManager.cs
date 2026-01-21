using BO;



namespace Helpers;

internal static class DeliveryManager
{
    private static readonly DalApi.IDal s_dal = DalApi.Factory.Get;
    internal static readonly ObserverManager Observers = new(); //stage 5

    /// <summary>
    /// Calculates the average time required for a courier to complete deliveries.
    /// </summary>
    /// <param name="courierId">Courier id.</param>
    /// <returns>
    /// The average completion time, or null when unavailable.
    /// </returns>
    internal static TimeSpan? GetAverageCompletionTime(int courierId)
    {
        List<DO.Delivery> deliveries;
        lock (AdminManager.BlMutex) //stage 7
        {
            deliveries = s_dal.Delivery.ReadAll()
                .Where(d => d.CourierId == courierId &&
                            d.TimeEndOfDelivery.HasValue &&
                            d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered)
                .ToList();
        }

        if (!deliveries.Any())
            return null;

        var totalTime = TimeSpan.Zero;
        foreach (var delivery in deliveries)
            totalTime += delivery.TimeEndOfDelivery!.Value - delivery.TimeStartOfDelivery;

        return TimeSpan.FromTicks(totalTime.Ticks / deliveries.Count);
    }

    /// <summary>
    /// Calculates the success rate of a courier's deliveries (percentage of delivered vs total).
    /// </summary>
    /// <param name="courierId">Courier id.</param>
    /// <returns>
    /// The success rate percentage, or null when unavailable.
    /// </returns>
    internal static double? GetSuccessRate(int courierId)
    {
        List<DO.Delivery> allDeliveries;
        lock (AdminManager.BlMutex) //stage 7
        {
            allDeliveries = s_dal.Delivery.ReadAll()
                .Where(d => d.CourierId == courierId && d.TimeEndOfDelivery.HasValue)
                .ToList();
        }

        if (!allDeliveries.Any())
            return null;

        var successfulDeliveries =
            allDeliveries.Count(d => d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered);

        return (successfulDeliveries * 100.0) / allDeliveries.Count;
    }

    /// <summary>
    /// Calculates the total distance covered by a courier in all their completed deliveries.
    /// </summary>
    /// <param name="courierId">Courier id.</param>
    /// <returns>
    /// The total distance.
    /// </returns>
    /// <exception cref="BlDoesNotExistException">
    /// Thrown when input is invalid.
    /// </exception>
    internal static double GetTotalDistance(int courierId)
    {
        DO.Courier courier;
        lock (AdminManager.BlMutex) //stage 7
        {
            courier = s_dal.Courier.Read(courierId)
                ?? throw new BlDoesNotExistException($"Courier {courierId} not found");
        }

        List<DO.Delivery> deliveries;
        lock (AdminManager.BlMutex) //stage 7
        {
            deliveries = s_dal.Delivery.ReadAll()
                .Where(d => d.CourierId == courierId && d.TimeEndOfDelivery.HasValue)
                .ToList();
        }

        double totalDistance = 0;

        foreach (var delivery in deliveries)
        {
            try
            {
                DO.Order? order;
                string? companyAddress;

                lock (AdminManager.BlMutex) //stage 7
                {
                    order = s_dal.Order.Read(delivery.OrderId);
                    companyAddress = s_dal.Config.CompanyAddress;
                }

                if (order == null || string.IsNullOrWhiteSpace(companyAddress))
                    continue;

                var distance = Tools.GetDistance(
                    companyAddress,
                    order.OrderAddress,
                    (DeliveryType)courier.TypeOfVehicle
                );

                if (distance.HasValue)
                    totalDistance += distance.Value;
            }
            catch
            {
                // Skip deliveries where distance can't be calculated
            }
        }

        return totalDistance;
    }

    /// <summary>
    /// Checks if a currently active delivery is running late based on the system configuration.
    /// </summary>
    /// <param name="deliveryId">Delivery id.</param>
    /// <returns>
    /// True if the delivery is late; otherwise, false.
    /// </returns>
    internal static bool IsDeliveryLate(int deliveryId)
    {
        DO.Delivery? delivery;
        lock (AdminManager.BlMutex) //stage 7
        {
            delivery = s_dal.Delivery.Read(deliveryId);
        }

        if (delivery == null || delivery.TimeEndOfDelivery.HasValue)
            return false;

        DO.Order? order;
        TimeSpan orderTakingTime;

        lock (AdminManager.BlMutex) //stage 7
        {
            order = s_dal.Order.Read(delivery.OrderId);
            orderTakingTime = s_dal.Config.OrderTakingTime;
        }

        if (order == null)
            return false;

        var maxDeliveryTime = order.CreationTime + orderTakingTime;
        return AdminManager.Now > maxDeliveryTime;
    }

    /// <summary>
    /// Retrieves a list of IDs for all currently active deliveries.
    /// </summary>
    /// <returns>
    /// Active delivery ids.
    /// </returns>
    internal static IEnumerable<int> GetActiveDeliveryIds()
    {
        lock (AdminManager.BlMutex) //stage 7
        {
            return s_dal.Delivery.ReadAll()
                .Where(d => !d.TimeEndOfDelivery.HasValue)
                .Select(d => d.Id)
                .ToList();
        }
    }

    /// <summary>
    /// Checks if a courier has any delivery history (used for deletion validation).
    /// </summary>
    /// <param name="courierId">Courier id.</param>
    /// <returns>
    /// True if delivery history exists; otherwise, false.
    /// </returns>
    internal static bool HasDeliveryHistory(int courierId)
    {
        lock (AdminManager.BlMutex) //stage 7
        {
            return s_dal.Delivery.ReadAll()
                .Any(d => d.CourierId == courierId);
        }
    }
}
