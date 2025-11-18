using BO;
using System.Runtime.CompilerServices;

namespace Helpers;

/// <summary>
/// Internal BL manager for Order entity logic
/// </summary>
internal static class OrderManager //stage 4
{
    private static readonly DalApi.IDal s_dal = DalApi.Factory.Get; //stage 4

    #region Status Calculations

    /// <summary>
    /// Calculates the order status based on delivery history
    /// </summary>
    internal static OrderStatus CalculateOrderStatus(int orderId)
    {
        var deliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId).OrderByDescending(d => d.Id).ToList();

        if (!deliveries.Any())
            return OrderStatus.Open;

        var latestDelivery = deliveries.First();

        // If delivery is not finished, it's in treatment
        if (!latestDelivery.TimeEndOfDelivery.HasValue)
            return OrderStatus.InTreatment;

        // Check finish status
        return latestDelivery.StatusOfTheEndDelivery switch
        {
            DO.DeliveryStatus.Delivered => OrderStatus.Supplied,
            DO.DeliveryStatus.Cancelled => OrderStatus.Cancelled,
            DO.DeliveryStatus.Refused => OrderStatus.Refused,
            _ => OrderStatus.Open // Failed or CustomerNotFound - back to Open
        };
    }

    /// <summary>
    /// Calculates schedule status based on current time and deadlines.
    /// Thread-safe: accepts clock snapshot to ensure consistent calculations.
    /// </summary>
    /// <param name="creationTime">Order creation timestamp</param>
    /// <param name="endTime">Delivery end time (null if in progress)</param>
    /// <param name="orderStatus">Current order status</param>
    /// <param name="currentClock">Snapshot of current clock for consistent calculation</param>
    internal static ScheduleStatus CalculateScheduleStatus(DateTime creationTime, DateTime? endTime, OrderStatus orderStatus, DateTime currentClock)
    {
        var config = AdminManager.GetConfig();
        var maxDeliveryTime = creationTime + config.OrderTakingTime;
        var riskTime = maxDeliveryTime - config.RiskRange;

        DateTime checkTime = orderStatus switch
        {
            OrderStatus.Open or OrderStatus.InTreatment => currentClock,
            _ => endTime ?? currentClock // For completed orders, check end time
        };

        if (checkTime < riskTime)
            return ScheduleStatus.OnTime;
        else if (checkTime < maxDeliveryTime)
            return ScheduleStatus.InRisk;
        else
            return ScheduleStatus.Late;
    }

    #endregion

    #region Order CRUD

    /// <summary>
    /// Creates a new order
    /// </summary>
    internal static void CreateOrder(BO.Order order)
    {
        // Validate
        if (string.IsNullOrWhiteSpace(order.CustomerName))
            throw new BlInvalidArgumentException("Customer name is required");

        if (!CourierManager.IsValidPhone(order.CustomerPhone))
            throw new BlInvalidArgumentException("Phone number must be 10 digits starting with 05");

        // Geocode address
        try
        {
            var (lat, lon) = Tools.GetCoordinates(order.Address);
            order.Latitude = lat;
            order.Longitude = lon;
        }
        catch (Exception ex)
        {
            throw new BlInvalidAddressException($"Failed to geocode address: {order.Address}", ex);
        }

        var currentClock = AdminManager.GetConfig().Clock; // Single snapshot

        // Create DO.Order
        var doOrder = new DO.Order
        {
            TypeOfOrder = (DO.DeliveryType)order.OrderType,
            OrderDescription = order.Description,
            OrderAddress = order.Address,
            Latitude = order.Latitude,
            Longitude = order.Longitude,
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            CreationTime = currentClock
        };

        int id = s_dal.Order.Create(doOrder);
        order.OrderId = id;
    }

    /// <summary>
    /// Gets full order details
    /// </summary>
    internal static BO.Order GetOrder(int orderId)
    {
        var doOrder = s_dal.Order.Read(orderId)
            ?? throw new BlDoesNotExistException(orderId, typeof(DO.Order));

        var config = AdminManager.GetConfig();
        var currentClock = config.Clock; // Single snapshot for consistent calculations
        var orderStatus = CalculateOrderStatus(orderId);

        // Get all deliveries
        var deliveries = s_dal.Delivery.ReadAll(d => d.OrderId == orderId).OrderBy(d => d.Id).ToList();
        var deliveryList = deliveries.Select(d => GetDeliveryPerOrder(d)).ToList();

        // Calculate air distance
        double airDistance = 0;
        if (doOrder.Latitude.HasValue && doOrder.Longitude.HasValue && 
            config.Latitude.HasValue && config.Longitude.HasValue)
        {
            airDistance = Tools.GetAirDistance(
                config.Latitude.Value, config.Longitude.Value,
                doOrder.Latitude.Value, doOrder.Longitude.Value);
        }

        // Get latest delivery if in progress
        var activeDelivery = deliveries.FirstOrDefault(d => !d.TimeEndOfDelivery.HasValue);
        DateTime? expectedDeliveryTime = null;
        if (activeDelivery != null && activeDelivery.Distance.HasValue)
        {
            var courier = s_dal.Courier.Read(activeDelivery.CourierId);
            if (courier != null)
            {
                var avgSpeed = GetAvgSpeed((BO.DeliveryType)courier.TypeOfVehicle);
                var hours = activeDelivery.Distance.Value / avgSpeed;
                expectedDeliveryTime = activeDelivery.TimeStartOfDelivery.AddHours(hours);
            }
        }

        var maxDeliveryTime = doOrder.CreationTime + config.OrderTakingTime;
        var latestDelivery = deliveries.LastOrDefault();
        var scheduleStatus = CalculateScheduleStatus(doOrder.CreationTime, latestDelivery?.TimeEndOfDelivery, orderStatus, currentClock);

        var remainingTime = orderStatus == OrderStatus.Open || orderStatus == OrderStatus.InTreatment
            ? maxDeliveryTime - currentClock
            : TimeSpan.Zero;
        if (remainingTime < TimeSpan.Zero) remainingTime = TimeSpan.Zero;

        return new BO.Order
        {
            OrderId = doOrder.Id,
            OrderType = (BO.OrderType)doOrder.TypeOfOrder,
            Description = doOrder.OrderDescription,
            Address = doOrder.OrderAddress,
            Latitude = doOrder.Latitude,
            Longitude = doOrder.Longitude,
            AirDistance = airDistance,
            CustomerName = doOrder.CustomerName,
            CustomerPhone = doOrder.CustomerPhone,
            OrderCreationTime = doOrder.CreationTime,
            ExpectedDeliveryTime = expectedDeliveryTime,
            MaxDeliveryTime = maxDeliveryTime,
            OrderStatus = orderStatus,
            ScheduleStatus = scheduleStatus,
            RemainingTime = remainingTime,
            Deliveries = deliveryList.Any() ? deliveryList : null
        };
    }

    /// <summary>
    /// Updates an existing order
    /// </summary>
    internal static void UpdateOrder(BO.Order order)
    {
        var existingOrder = s_dal.Order.Read(order.OrderId)
            ?? throw new BlDoesNotExistException(order.OrderId, typeof(DO.Order));

        // Check if order can be updated (only Open orders)
        var orderStatus = CalculateOrderStatus(order.OrderId);
        if (orderStatus != OrderStatus.Open)
            throw new BlOrderCannotBeUpdatedException($"Order {order.OrderId} cannot be updated - status is {orderStatus}");

        // Validate
        if (string.IsNullOrWhiteSpace(order.CustomerName))
            throw new BlInvalidArgumentException("Customer name is required");

        if (!CourierManager.IsValidPhone(order.CustomerPhone))
            throw new BlInvalidArgumentException("Phone number must be 10 digits starting with 05");

        // If address changed, re-geocode
        if (existingOrder.OrderAddress != order.Address)
        {
            try
            {
                var (lat, lon) = Tools.GetCoordinates(order.Address);
                order.Latitude = lat;
                order.Longitude = lon;
            }
            catch (Exception ex)
            {
                throw new BlInvalidAddressException($"Failed to geocode address: {order.Address}", ex);
            }
        }

        var updatedOrder = new DO.Order
        {
            Id = order.OrderId,
            TypeOfOrder = existingOrder.TypeOfOrder, // Cannot change type
            OrderDescription = order.Description,
            OrderAddress = order.Address,
            Latitude = order.Latitude ?? existingOrder.Latitude,
            Longitude = order.Longitude ?? existingOrder.Longitude,
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            CreationTime = existingOrder.CreationTime // Cannot change
        };

        s_dal.Order.Update(updatedOrder);
    }

    /// <summary>
    /// Cancels an order by creating a cancellation delivery record
    /// </summary>
    internal static void CancelOrder(int orderId)
    {
        var order = s_dal.Order.Read(orderId)
            ?? throw new BlDoesNotExistException(orderId, typeof(DO.Order));

        var orderStatus = CalculateOrderStatus(orderId);

        // Can only cancel Open or InTreatment orders
        if (orderStatus != OrderStatus.Open && orderStatus != OrderStatus.InTreatment)
            throw new BlInvalidOperationException($"Order {orderId} cannot be cancelled - status is {orderStatus}");

        var currentClock = AdminManager.GetConfig().Clock; // Single snapshot

        // If in treatment, cancel the active delivery
        var activeDelivery = s_dal.Delivery.ReadAll(d => d.OrderId == orderId && !d.TimeEndOfDelivery.HasValue).FirstOrDefault();
        if (activeDelivery != null)
        {
            var cancelledDelivery = activeDelivery with
            {
                TimeEndOfDelivery = currentClock,
                StatusOfTheEndDelivery = DO.DeliveryStatus.Cancelled
            };
            s_dal.Delivery.Update(cancelledDelivery);
        }
        else
        {
            // Create a dummy cancellation delivery
            var cancellationDelivery = new DO.Delivery
            {
                OrderId = orderId,
                CourierId = 0, // Dummy courier ID for cancellation
                TypeOfDelivery = order.TypeOfOrder,
                TimeStartOfDelivery = currentClock,
                TimeEndOfDelivery = currentClock,
                StatusOfTheEndDelivery = DO.DeliveryStatus.Cancelled,
                Distance = null
            };
            s_dal.Delivery.Create(cancellationDelivery);
        }
    }

    #endregion

    #region Order Lists

    /// <summary>
    /// Gets order summary statistics
    /// </summary>
    internal static Dictionary<string, int> GetOrderSummary()
    {
        var orders = s_dal.Order.ReadAll().ToList();
        var summary = new Dictionary<string, int>();
        var currentClock = AdminManager.GetConfig().Clock; // Single snapshot

        foreach (var order in orders)
        {
            var orderStatus = CalculateOrderStatus(order.Id);
            var deliveries = s_dal.Delivery.ReadAll(d => d.OrderId == order.Id).ToList();
            var latestDelivery = deliveries.OrderByDescending(d => d.Id).FirstOrDefault();
            var scheduleStatus = CalculateScheduleStatus(order.CreationTime, latestDelivery?.TimeEndOfDelivery, orderStatus, currentClock);

            var key = $"{orderStatus}_{scheduleStatus}";
            if (!summary.ContainsKey(key))
                summary[key] = 0;
            summary[key]++;
        }

        return summary;
    }

    /// <summary>
    /// Gets filtered and sorted order list
    /// </summary>
    internal static IEnumerable<BO.OrderInList> GetOrderList(
        BO.OrderFilterProperty? filterProperty,
        object? filterValue,
        BO.OrderSortProperty? sortProperty)
    {
        var orders = s_dal.Order.ReadAll();
        var config = AdminManager.GetConfig();
        var currentClock = config.Clock; // Single snapshot

        var orderList = orders.Select(o =>
        {
            var orderStatus = CalculateOrderStatus(o.Id);
            var deliveries = s_dal.Delivery.ReadAll(d => d.OrderId == o.Id).ToList();
            var latestDelivery = deliveries.OrderByDescending(d => d.Id).FirstOrDefault();
            var scheduleStatus = CalculateScheduleStatus(o.CreationTime, latestDelivery?.TimeEndOfDelivery, orderStatus, currentClock);

            double airDistance = 0;
            if (o.Latitude.HasValue && o.Longitude.HasValue &&
                config.Latitude.HasValue && config.Longitude.HasValue)
            {
                airDistance = Tools.GetAirDistance(
                    config.Latitude.Value, config.Longitude.Value,
                    o.Latitude.Value, o.Longitude.Value);
            }

            var maxDeliveryTime = o.CreationTime + config.OrderTakingTime;
            var remainingTime = orderStatus == OrderStatus.Open || orderStatus == OrderStatus.InTreatment
                ? maxDeliveryTime - currentClock
                : TimeSpan.Zero;
            if (remainingTime < TimeSpan.Zero) remainingTime = TimeSpan.Zero;

            TimeSpan completionTime = TimeSpan.Zero;
            if (latestDelivery?.TimeEndOfDelivery.HasValue == true)
                completionTime = latestDelivery.TimeEndOfDelivery.Value - o.CreationTime;

            return new BO.OrderInList
            {
                DeliveryId = latestDelivery?.Id,
                OrderId = o.Id,
                OrderType = (BO.OrderType)o.TypeOfOrder,
                AirDistance = airDistance,
                OrderStatus = orderStatus,
                ScheduleStatus = scheduleStatus,
                RemainingTime = remainingTime,
                CompletionTime = completionTime,
                TotalDeliveries = deliveries.Count
            };
        }).ToList();

        // Apply filter
        if (filterProperty.HasValue && filterValue != null)
        {
            orderList = filterProperty.Value switch
            {
                BO.OrderFilterProperty.OrderStatus => orderList.Where(o => o.OrderStatus == (BO.OrderStatus)filterValue).ToList(),
                BO.OrderFilterProperty.ScheduleStatus => orderList.Where(o => o.ScheduleStatus == (BO.ScheduleStatus)filterValue).ToList(),
                BO.OrderFilterProperty.OrderType => orderList.Where(o => o.OrderType == (BO.OrderType)filterValue).ToList(),
                BO.OrderFilterProperty.Address => orderList.Where(o =>
                {
                    var fullOrder = s_dal.Order.Read(o.OrderId);
                    return fullOrder != null && fullOrder.OrderAddress.Contains(filterValue.ToString()!, StringComparison.OrdinalIgnoreCase);
                }).ToList(),
                BO.OrderFilterProperty.CustomerName => orderList.Where(o =>
                {
                    var fullOrder = s_dal.Order.Read(o.OrderId);
                    return fullOrder != null && fullOrder.CustomerName.Contains(filterValue.ToString()!, StringComparison.OrdinalIgnoreCase);
                }).ToList(),
                _ => orderList
            };
        }

        // Apply sorting
        return (sortProperty ?? BO.OrderSortProperty.OrderStatus) switch
        {
            BO.OrderSortProperty.Id => orderList.OrderBy(o => o.OrderId),
            BO.OrderSortProperty.OrderStatus => orderList.OrderBy(o => o.OrderStatus),
            BO.OrderSortProperty.ScheduleStatus => orderList.OrderBy(o => o.ScheduleStatus),
            BO.OrderSortProperty.OrderType => orderList.OrderBy(o => o.OrderType),
            BO.OrderSortProperty.AirDistance => orderList.OrderBy(o => o.AirDistance),
            BO.OrderSortProperty.RemainingTime => orderList.OrderBy(o => o.RemainingTime),
            BO.OrderSortProperty.CreationTime => orderList.OrderByDescending(o => s_dal.Order.Read(o.OrderId)!.CreationTime),
            _ => orderList.OrderBy(o => o.OrderStatus)
        };
    }

    #endregion

    #region Delivery Operations

    /// <summary>
    /// Selects an order for delivery (creates delivery record)
    /// </summary>
    internal static void SelectOrderForDelivery(int courierId, int orderId)
    {
        // Verify courier exists and is active
        var courier = s_dal.Courier.Read(courierId)
            ?? throw new BlDoesNotExistException(courierId, typeof(DO.Courier));

        if (!courier.Active)
            throw new BlAuthorizationException($"Courier {courierId} is not active");

        // Check if courier already has active delivery
        var hasActiveDelivery = s_dal.Delivery.ReadAll(d => d.CourierId == courierId && !d.TimeEndOfDelivery.HasValue).Any();
        if (hasActiveDelivery)
            throw new BlCourierBusyException($"Courier {courierId} already has an active delivery");

        // Verify order exists and is Open
        var order = s_dal.Order.Read(orderId)
            ?? throw new BlDoesNotExistException(orderId, typeof(DO.Order));

        var orderStatus = CalculateOrderStatus(orderId);
        if (orderStatus != OrderStatus.Open)
            throw new BlOrderNotAvailableException($"Order {orderId} is not available - status is {orderStatus}");

        // Calculate distance
        var config = AdminManager.GetConfig();
        var currentClock = config.Clock; // Single snapshot
        double? distance = null;
        if (config.CompanyAddress != null)
        {
            distance = Tools.GetDistance(config.CompanyAddress, order.OrderAddress, (BO.DeliveryType)courier.TypeOfVehicle);
            if (distance == null)
                throw new BlDistanceCalculationFailedException($"Failed to calculate distance for order {orderId}");
        }

        // Create delivery
        var delivery = new DO.Delivery
        {
            OrderId = orderId,
            CourierId = courierId,
            TypeOfDelivery = order.TypeOfOrder,
            TimeStartOfDelivery = currentClock,
            Distance = distance,
            StatusOfTheEndDelivery = DO.DeliveryStatus.Created,
            TimeEndOfDelivery = null
        };

        s_dal.Delivery.Create(delivery);
    }

    /// <summary>
    /// Finishes a delivery
    /// </summary>
    internal static void FinishDelivery(int deliveryId, BO.DeliveryFinishType finishType)
    {
        var delivery = s_dal.Delivery.Read(deliveryId)
            ?? throw new BlDoesNotExistException(deliveryId, typeof(DO.Delivery));

        if (delivery.TimeEndOfDelivery.HasValue)
            throw new BlInvalidOperationException($"Delivery {deliveryId} is already finished");

        var status = finishType switch
        {
            BO.DeliveryFinishType.Supplied => DO.DeliveryStatus.Delivered,
            BO.DeliveryFinishType.CustomerNotFound => DO.DeliveryStatus.Failed,
            BO.DeliveryFinishType.CustomerRefused => DO.DeliveryStatus.Refused,
            BO.DeliveryFinishType.Cancelled => DO.DeliveryStatus.Cancelled,
            BO.DeliveryFinishType.Failed => DO.DeliveryStatus.Failed,
            _ => DO.DeliveryStatus.Failed
        };

        var currentClock = AdminManager.GetConfig().Clock; // Single snapshot

        var updatedDelivery = delivery with
        {
            TimeEndOfDelivery = currentClock,
            StatusOfTheEndDelivery = status
        };

        s_dal.Delivery.Update(updatedDelivery);
    }

    #endregion

    #region Helper Methods

    private static double GetAvgSpeed(BO.DeliveryType deliveryType)
    {
        var config = AdminManager.GetConfig();
        return deliveryType switch
        {
            BO.DeliveryType.Car => config.AvgSpeedCar,
            BO.DeliveryType.Motorcycle => config.AvgSpeedBike,
            BO.DeliveryType.Bicycle => config.AvgSpeedBicycle,
            BO.DeliveryType.Foot => config.AvgSpeedOnFoot,
            _ => config.AvgSpeedCar
        };
    }

    private static BO.DeliveryPerOrderInList GetDeliveryPerOrder(DO.Delivery delivery)
    {
        var courier = s_dal.Courier.Read(delivery.CourierId);
        var courierName = courier?.FullName ?? "Unknown";

        return new BO.DeliveryPerOrderInList
        {
            DeliveryId = delivery.Id,
            CourierId = delivery.CourierId,
            CourierName = courierName,
            DeliveryType = (BO.DeliveryType)delivery.TypeOfDelivery,
            StartTime = delivery.TimeStartOfDelivery,
            FinishType = delivery.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered ? BO.DeliveryFinishType.Supplied :
                        delivery.StatusOfTheEndDelivery == DO.DeliveryStatus.Refused ? BO.DeliveryFinishType.CustomerRefused :
                        delivery.StatusOfTheEndDelivery == DO.DeliveryStatus.Cancelled ? BO.DeliveryFinishType.Cancelled :
                        delivery.StatusOfTheEndDelivery == DO.DeliveryStatus.Failed ? BO.DeliveryFinishType.Failed :
                        null,
            EndTime = delivery.TimeEndOfDelivery
        };
    }

    internal static BO.OrderInProgress GetOrderInProgress(int deliveryId)
    {
        var delivery = s_dal.Delivery.Read(deliveryId)
            ?? throw new BlDoesNotExistException(deliveryId, typeof(DO.Delivery));

        var order = s_dal.Order.Read(delivery.OrderId)
            ?? throw new BlDoesNotExistException(delivery.OrderId, typeof(DO.Order));

        var config = AdminManager.GetConfig();
        var currentClock = config.Clock; // Single snapshot
        var courier = s_dal.Courier.Read(delivery.CourierId);

        double airDistance = 0;
        if (order.Latitude.HasValue && order.Longitude.HasValue &&
            config.Latitude.HasValue && config.Longitude.HasValue)
        {
            airDistance = Tools.GetAirDistance(
                config.Latitude.Value, config.Longitude.Value,
                order.Latitude.Value, order.Longitude.Value);
        }

        DateTime expectedDeliveryTime = delivery.TimeStartOfDelivery;
        if (delivery.Distance.HasValue && courier != null)
        {
            var avgSpeed = GetAvgSpeed((BO.DeliveryType)courier.TypeOfVehicle);
            var hours = delivery.Distance.Value / avgSpeed;
            expectedDeliveryTime = delivery.TimeStartOfDelivery.AddHours(hours);
        }

        var maxDeliveryTime = order.CreationTime + config.OrderTakingTime;
        var scheduleStatus = CalculateScheduleStatus(order.CreationTime, null, OrderStatus.InTreatment, currentClock);
        var remainingTime = maxDeliveryTime - currentClock;
        if (remainingTime < TimeSpan.Zero) remainingTime = TimeSpan.Zero;

        return new BO.OrderInProgress
        {
            DeliveryId = delivery.Id,
            OrderId = order.Id,
            OrderType = (BO.OrderType)order.TypeOfOrder,
            Description = order.OrderDescription,
            Address = order.OrderAddress,
            AirDistance = airDistance,
            ActualDistance = delivery.Distance,
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            OrderCreationTime = order.CreationTime,
            DeliveryStartTime = delivery.TimeStartOfDelivery,
            ExpectedDeliveryTime = expectedDeliveryTime,
            MaxDeliveryTime = maxDeliveryTime,
            OrderStatus = OrderStatus.InTreatment,
            ScheduleStatus = scheduleStatus,
            RemainingTime = remainingTime
        };
    }

    internal static IEnumerable<BO.ClosedDeliveryInList> GetClosedDeliveries(
        int courierId,
        BO.OrderType? orderTypeFilter,
        BO.ClosedDeliverySortProperty? sortProperty)
    {
        var deliveries = s_dal.Delivery.ReadAll(d => d.CourierId == courierId && d.TimeEndOfDelivery.HasValue);

        var deliveryList = deliveries
            .Select(d =>
            {
                var order = s_dal.Order.Read(d.OrderId);
                if (order == null) return null;

                var completionTime = d.TimeEndOfDelivery.HasValue
                    ? d.TimeEndOfDelivery.Value - d.TimeStartOfDelivery
                    : TimeSpan.Zero;

                return new BO.ClosedDeliveryInList
                {
                    DeliveryId = d.Id,
                    OrderId = d.OrderId,
                    OrderType = (BO.OrderType)order.TypeOfOrder,
                    Address = order.OrderAddress,
                    DeliveryType = (BO.DeliveryType)d.TypeOfDelivery,
                    ActualDistance = d.Distance,
                    CompletionTime = completionTime,
                    FinishType = d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered ? BO.DeliveryFinishType.Supplied :
                                d.StatusOfTheEndDelivery == DO.DeliveryStatus.Refused ? BO.DeliveryFinishType.CustomerRefused :
                                d.StatusOfTheEndDelivery == DO.DeliveryStatus.Cancelled ? BO.DeliveryFinishType.Cancelled :
                                BO.DeliveryFinishType.Failed
                };
            })
            .OfType<BO.ClosedDeliveryInList>()  // Safe filtering of nulls
            .ToList();

        // Apply filter
        if (orderTypeFilter.HasValue)
            deliveryList = deliveryList.Where(d => d.OrderType == orderTypeFilter.Value).ToList();

        // Apply sorting
        return (sortProperty ?? BO.ClosedDeliverySortProperty.DeliveryId) switch
        {
            BO.ClosedDeliverySortProperty.DeliveryId => deliveryList.OrderByDescending(d => d.DeliveryId),
            BO.ClosedDeliverySortProperty.OrderId => deliveryList.OrderBy(d => d.OrderId),
            BO.ClosedDeliverySortProperty.OrderType => deliveryList.OrderBy(d => d.OrderType),
            BO.ClosedDeliverySortProperty.DeliveryType => deliveryList.OrderBy(d => d.DeliveryType),
            BO.ClosedDeliverySortProperty.StartTime => deliveryList.OrderByDescending(d => 
            {
                var delivery = s_dal.Delivery.Read(d.DeliveryId);
                return delivery?.TimeStartOfDelivery ?? DateTime.MinValue;
            }),
            BO.ClosedDeliverySortProperty.CompletionTime => deliveryList.OrderBy(d => d.CompletionTime),
            BO.ClosedDeliverySortProperty.FinishType => deliveryList.OrderBy(d => d.FinishType),
            BO.ClosedDeliverySortProperty.ActualDistance => deliveryList.OrderBy(d => d.ActualDistance ?? 0),
            _ => deliveryList.OrderByDescending(d => d.DeliveryId)
        };
    }

    internal static IEnumerable<BO.OpenOrderInList> GetOpenOrders(
        int courierId,
        BO.OrderType? orderTypeFilter,
        BO.OpenOrderSortProperty? sortProperty)
    {
        // Get courier
        var courier = s_dal.Courier.Read(courierId)
            ?? throw new BlDoesNotExistException(courierId, typeof(DO.Courier));

        var config = AdminManager.GetConfig();
        var currentClock = config.Clock; // Single snapshot

        // Get all open orders
        var allOrders = s_dal.Order.ReadAll();
        var openOrders = allOrders.Where(o => CalculateOrderStatus(o.Id) == OrderStatus.Open).ToList();

        var orderList = openOrders
            .Select(o =>
            {
                double airDistance = 0;
                if (o.Latitude.HasValue && o.Longitude.HasValue &&
                    config.Latitude.HasValue && config.Longitude.HasValue)
                {
                    airDistance = Tools.GetAirDistance(
                        config.Latitude.Value, config.Longitude.Value,
                        o.Latitude.Value, o.Longitude.Value);
                }

                // Filter by distance
                if (courier.MaxDistance.HasValue && airDistance > courier.MaxDistance.Value)
                    return null;
                if (config.MaxDeliveryDistance.HasValue && airDistance > config.MaxDeliveryDistance.Value)
                    return null;

                // Calculate actual distance and estimated time
                double? actualDistance = null;
                TimeSpan? estimatedTime = null;
                if (config.CompanyAddress != null)
                {
                    actualDistance = Tools.GetDistance(config.CompanyAddress, o.OrderAddress, (BO.DeliveryType)courier.TypeOfVehicle);
                    if (actualDistance.HasValue)
                    {
                        var avgSpeed = GetAvgSpeed((BO.DeliveryType)courier.TypeOfVehicle);
                        var hours = actualDistance.Value / avgSpeed;
                        estimatedTime = TimeSpan.FromHours(hours);
                    }
                }

                var maxDeliveryTime = o.CreationTime + config.OrderTakingTime;
                var scheduleStatus = CalculateScheduleStatus(o.CreationTime, null, OrderStatus.Open, currentClock);
                var remainingTime = maxDeliveryTime - currentClock;
                if (remainingTime < TimeSpan.Zero) remainingTime = TimeSpan.Zero;

                return new BO.OpenOrderInList
                {
                    CourierId = courierId,
                    OrderId = o.Id,
                    OrderType = (BO.OrderType)o.TypeOfOrder,
                    Address = o.OrderAddress,
                    AirDistance = airDistance,
                    ActualDistance = actualDistance,
                    EstimatedTime = estimatedTime,
                    ScheduleStatus = scheduleStatus,
                    RemainingTime = remainingTime,
                    MaxDeliveryTime = maxDeliveryTime
                };
            })
            .OfType<BO.OpenOrderInList>()  // Safe filtering of nulls
            .ToList();

        // Apply filter
        if (orderTypeFilter.HasValue)
            orderList = orderList.Where(o => o.OrderType == orderTypeFilter.Value).ToList();

        // Apply sorting
        return (sortProperty ?? BO.OpenOrderSortProperty.RemainingTime) switch
        {
            BO.OpenOrderSortProperty.Id => orderList.OrderBy(o => o.OrderId),
            BO.OpenOrderSortProperty.OrderType => orderList.OrderBy(o => o.OrderType),
            BO.OpenOrderSortProperty.AirDistance => orderList.OrderBy(o => o.AirDistance),
            BO.OpenOrderSortProperty.ActualDistance => orderList.OrderBy(o => o.ActualDistance ?? double.MaxValue),
            BO.OpenOrderSortProperty.EstimatedTime => orderList.OrderBy(o => o.EstimatedTime ?? TimeSpan.MaxValue),
            BO.OpenOrderSortProperty.ScheduleStatus => orderList.OrderBy(o => o.ScheduleStatus),
            BO.OpenOrderSortProperty.RemainingTime => orderList.OrderBy(o => o.RemainingTime),
            _ => orderList.OrderBy(o => o.RemainingTime)
        };
    }

    #endregion
}
