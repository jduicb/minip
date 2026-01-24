using BO;
using System.Diagnostics;
using System.Linq;
using DO;
using System.Threading.Tasks;

namespace Helpers;

/// <summary>
/// Internal BL manager for Order entity logic.
/// </summary>
internal static class OrderManager
{
    private static readonly DalApi.IDal s_dal = DalApi.Factory.Get;
    internal static readonly ObserverManager Observers = new();

    // Stage 7 - async mutex for periodic updates (no waiting)
    private static readonly AsyncMutex s_periodicMutex = new(); // stage 7

    #region DAL Exception Mapping Helpers

    private static Exception MapDalException(Exception ex) => ex switch
    {
        DalDoesNotExistException dne => new BlDoesNotExistException(dne.EntityId, dne.EntityType, dne),
        DalAlreadyExistsException ae => new BlAlreadyExistsException(ae.EntityId, ae.EntityType, ae),
        DalInvalidArgumentException ia => new BlInvalidArgumentException(ia.Message, ia),
        _ => ex
    };

    private static T WrapDal<T>(Func<T> action)
    {
        try
        {
            lock (AdminManager.BlMutex) //stage 7
                return action();
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalAlreadyExistsException or DalInvalidArgumentException)
        { throw MapDalException(ex); }
    }

    private static void WrapDal(Action action)
    {
        try
        {
            lock (AdminManager.BlMutex) //stage 7
                action();
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalAlreadyExistsException or DalInvalidArgumentException)
        { throw MapDalException(ex); }
    }

    #endregion

    #region Status Calculations

    /// <summary>
    /// Calculates the current status of an order based on its delivery history.
    /// </summary>
    /// <param name="orderId">Order id.</param>
    /// <returns>
    /// The order status.
    /// </returns>
    internal static BO.OrderStatus CalculateOrderStatus(int orderId)
    {
        try
        {
            var deliveries = WrapDal(() => s_dal.Delivery.ReadAll(d => d.OrderId == orderId).ToList())
                .OrderByDescending(d => d.Id).ToList();

            if (!deliveries.Any()) return BO.OrderStatus.Open;
            var latest = deliveries.First();
            if (!latest.TimeEndOfDelivery.HasValue) return BO.OrderStatus.InTreatment;

            return latest.StatusOfTheEndDelivery switch
            {
                DO.DeliveryStatus.Delivered => BO.OrderStatus.Supplied,
                DO.DeliveryStatus.Cancelled => BO.OrderStatus.Cancelled,
                DO.DeliveryStatus.Refused => BO.OrderStatus.Refused,
                _ => BO.OrderStatus.Open
            };
        }
        catch (Exception ex) when (ex is DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
    }

    /// <summary>
    /// Calculates the current status of an order based on a pre-fetched list of deliveries.
    /// /// </summary>
    /// <param name="deliveries">Delivery list.</param>
    /// <returns>
    /// The order status.
    /// </returns>
    internal static BO.OrderStatus CalculateOrderStatus(List<DO.Delivery> deliveries)
    {
        var ordered = deliveries.OrderByDescending(d => d.Id).ToList();
        if (!ordered.Any()) return BO.OrderStatus.Open;
        var latest = ordered.First();
        if (!latest.TimeEndOfDelivery.HasValue) return BO.OrderStatus.InTreatment;

        return latest.StatusOfTheEndDelivery switch
        {
            DO.DeliveryStatus.Delivered => BO.OrderStatus.Supplied,
            DO.DeliveryStatus.Cancelled => BO.OrderStatus.Cancelled,
            DO.DeliveryStatus.Refused => BO.OrderStatus.Refused,
            _ => BO.OrderStatus.Open
        };
    }

    /// <summary>
    /// Calculates the schedule status (OnTime/InRisk/Late) of an order.
    /// </summary>
    /// <param name="creationTime">Order creation time.</param>
    /// <param name="endTime">Order end time.</param>
    /// <param name="orderStatus">Order status.</param>
    /// <param name="currentClock">Current clock value.</param>
    /// <returns>
    /// The schedule status.
    /// </returns>
    internal static BO.ScheduleStatus CalculateScheduleStatus(DateTime creationTime, DateTime? endTime, BO.OrderStatus orderStatus, DateTime currentClock)
    {
        var config = AdminManager.GetConfig();
        var maxDeliveryTime = (DateTime.MaxValue - creationTime > config.OrderTakingTime)
            ? creationTime + config.OrderTakingTime
            : DateTime.MaxValue;
        var riskTime = maxDeliveryTime - config.RiskRange;

        DateTime checkTime = orderStatus switch
        {
            BO.OrderStatus.Open or BO.OrderStatus.InTreatment => currentClock,
            _ => endTime ?? currentClock
        };

        if (checkTime < riskTime) return BO.ScheduleStatus.OnTime;
        if (checkTime < maxDeliveryTime) return BO.ScheduleStatus.InRisk;
        return BO.ScheduleStatus.Late;
    }

    #endregion

    #region Order CRUD

    /// <summary>
    /// Creates a new order in the system (async version - uses network geocoding).
    /// </summary>
    /// <param name="order">Order data.</param>
    internal static async Task CreateOrderAsync(BO.Order order)
    {
        int orderId;
        
        try
        {
            if (string.IsNullOrWhiteSpace(order.CustomerName))
                throw new BlInvalidArgumentException("Customer name is required");
            if (!CourierManager.IsValidPhone(order.CustomerPhone))
                throw new BlInvalidArgumentException("Phone number must be 10 digits starting with 05");

            double lat, lon;
            try
            {
                (lat, lon) = await Tools.GetCoordinatesAsync(order.Address).ConfigureAwait(false);
                order.Latitude = lat;
                order.Longitude = lon;
            }
            catch (Exception ex)
            {
                throw new BlInvalidAddressException($"Failed to geocode address: {order.Address}", ex);
            }

            var clock = AdminManager.GetConfig().Clock;
            var doOrder = new DO.Order
            {
                TypeOfOrder = (DO.DeliveryType)order.OrderType,
                OrderDescription = order.Description,
                OrderAddress = order.Address,
                Latitude = lat,
                Longitude = lon,
                CustomerName = order.CustomerName,
                CustomerPhone = order.CustomerPhone,
                Volume = order.Volume,
                Weight = order.Weight,
                IsFragile = order.IsFragile,
                CreationTime = clock
            };

            orderId = WrapDal(() => s_dal.Order.Create(doOrder));
            order.Id = orderId;
        }
        catch (Exception ex) when (ex is DalInvalidArgumentException or DalAlreadyExistsException)
        {
            throw MapDalException(ex);
        }
        
        // Notify observers outside lock - stage 7
        Observers.NotifyItemUpdated(orderId);
        Observers.NotifyListUpdated();
        // No courier affected here
    }

    /// <summary>
    /// Creates a new order in the system.
    /// </summary>
    /// <param name="order">Order data.</param>
    internal static void CreateOrder(BO.Order order)
    {
        int orderId;
        
        try
        {
            if (string.IsNullOrWhiteSpace(order.CustomerName))
                throw new BlInvalidArgumentException("Customer name is required");
            if (!CourierManager.IsValidPhone(order.CustomerPhone))
                throw new BlInvalidArgumentException("Phone number must be 10 digits starting with 05");

            double lat, lon;
            try
            {
                (lat, lon) = Tools.GetCoordinates(order.Address);
                order.Latitude = lat;
                order.Longitude = lon;
            }
            catch (Exception ex)
            {
                throw new BlInvalidAddressException($"Failed to geocode address: {order.Address}", ex);
            }

            var clock = AdminManager.GetConfig().Clock;
            var doOrder = new DO.Order
            {
                TypeOfOrder = (DO.DeliveryType)order.OrderType,
                OrderDescription = order.Description,
                OrderAddress = order.Address,
                Latitude = lat,
                Longitude = lon,
                CustomerName = order.CustomerName,
                CustomerPhone = order.CustomerPhone,
                Volume = order.Volume,
                Weight = order.Weight,
                IsFragile = order.IsFragile,
                CreationTime = clock
            };

            orderId = WrapDal(() => s_dal.Order.Create(doOrder));
            order.Id = orderId;
        }
        catch (Exception ex) when (ex is DalInvalidArgumentException or DalAlreadyExistsException)
        {
            throw MapDalException(ex);
        }
        
        // Notify observers outside lock - stage 7
        Observers.NotifyItemUpdated(orderId);
        Observers.NotifyListUpdated();
        // No courier affected here
    }

    /// <summary>
    /// Retrieves full order details including deliveries and calculated statuses.
    /// </summary>
    /// <param name="orderId">Order id.</param>
    /// <returns>
    /// The order details.
    /// </returns>
    internal static BO.Order GetOrder(int orderId)
    {
        try
        {
            var doOrder = WrapDal(() => s_dal.Order.Read(orderId))
                ?? throw new BlDoesNotExistException(orderId, typeof(DO.Order));

            var config = AdminManager.GetConfig();
            var clock = config.Clock;
            var status = CalculateOrderStatus(orderId);
            var deliveries = WrapDal(() => s_dal.Delivery.ReadAll(d => d.OrderId == orderId).ToList())
                .OrderBy(d => d.Id).ToList();
            var deliveryList = from d in deliveries
                               let courier = WrapDal(() => s_dal.Courier.Read(d.CourierId))
                               select new BO.DeliveryPerOrderInList
                               {
                                   DeliveryId = d.Id,
                                   CourierId = d.CourierId == 0 ? null : d.CourierId,
                                   CourierName = courier?.FullName ?? "Unknown",
                                   DeliveryType = (BO.DeliveryType)d.TypeOfDelivery,
                                   StartTime = d.TimeStartOfDelivery,
                                   FinishType = d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered ? BO.DeliveryFinishType.Supplied :
                                                d.StatusOfTheEndDelivery == DO.DeliveryStatus.Refused ? BO.DeliveryFinishType.CustomerRefused :
                                                d.StatusOfTheEndDelivery == DO.DeliveryStatus.Cancelled ? BO.DeliveryFinishType.Cancelled :
                                                d.StatusOfTheEndDelivery == DO.DeliveryStatus.Failed ? BO.DeliveryFinishType.Failed : null,
                                   EndTime = d.TimeEndOfDelivery
                               };
            var deliveryListMaterialized = deliveryList.ToList();

            double airDistance = 0;
            if (config.Latitude.HasValue && config.Longitude.HasValue && HasValidCoords(doOrder.Latitude, doOrder.Longitude))
                airDistance = Tools.GetAirDistance(config.Latitude.Value, config.Longitude.Value, doOrder.Latitude, doOrder.Longitude);

            var activeDelivery = deliveries.FirstOrDefault(d => !d.TimeEndOfDelivery.HasValue);
            DateTime expectedDeliveryTime;

            if (activeDelivery != null && activeDelivery.Distance.HasValue)
            {
                var courier = WrapDal(() => s_dal.Courier.Read(activeDelivery.CourierId));
                if (courier != null)
                {
                    var avgSpeed = GetAvgSpeed((BO.DeliveryType)courier.TypeOfVehicle);
                    if (avgSpeed > 0 && activeDelivery.Distance.Value >= 0)
                    {
                        double hours = activeDelivery.Distance.Value / avgSpeed;

                        if (hours > 0 && hours < 8760)
                            expectedDeliveryTime = activeDelivery.TimeStartOfDelivery.AddHours(hours);
                        else
                            expectedDeliveryTime = (DateTime.MaxValue - doOrder.CreationTime > config.OrderTakingTime)
                                ? doOrder.CreationTime + config.OrderTakingTime
                                : DateTime.MaxValue;
                    }
                    else
                    {
                        expectedDeliveryTime = (DateTime.MaxValue - doOrder.CreationTime > config.OrderTakingTime)
                            ? doOrder.CreationTime + config.OrderTakingTime
                            : DateTime.MaxValue;
                    }
                }
                else
                {
                    expectedDeliveryTime = (DateTime.MaxValue - doOrder.CreationTime > config.OrderTakingTime)
                        ? doOrder.CreationTime + config.OrderTakingTime
                        : DateTime.MaxValue;
                }
            }
            else
            {
                expectedDeliveryTime = (DateTime.MaxValue - doOrder.CreationTime > config.OrderTakingTime)
                    ? doOrder.CreationTime + config.OrderTakingTime
                    : DateTime.MaxValue;
            }

            var maxDeliveryTime = (DateTime.MaxValue - doOrder.CreationTime > config.OrderTakingTime)
                ? doOrder.CreationTime + config.OrderTakingTime
                : DateTime.MaxValue;

            var latestDelivery = deliveries.LastOrDefault();
            var scheduleStatus = CalculateScheduleStatus(doOrder.CreationTime, latestDelivery?.TimeEndOfDelivery, status, clock);

            var remaining = (status == BO.OrderStatus.Open || status == BO.OrderStatus.InTreatment) ? maxDeliveryTime - clock : TimeSpan.Zero;
            if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;

            return new BO.Order
            {
                Id = doOrder.Id,
                OrderType = (BO.OrderType)doOrder.TypeOfOrder,
                Description = doOrder.OrderDescription,
                Address = doOrder.OrderAddress,
                Latitude = doOrder.Latitude,
                Longitude = doOrder.Longitude,
                AirDistance = airDistance,
                CustomerName = doOrder.CustomerName,
                CustomerPhone = doOrder.CustomerPhone,
                Volume = doOrder.Volume,
                Weight = doOrder.Weight,
                IsFragile = doOrder.IsFragile,
                OrderCreationTime = doOrder.CreationTime,
                ExpectedDeliveryTime = expectedDeliveryTime,
                MaxDeliveryTime = maxDeliveryTime,
                OrderStatus = status,
                ScheduleStatus = scheduleStatus,
                RemainingTime = remaining,
                Deliveries = deliveryListMaterialized.Any() ? deliveryListMaterialized : null
            };
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
    }

    /// <summary>
    /// Updates an existing order's information (async version - uses network geocoding).
    /// </summary>
    /// <param name="order">Order data.</param>
    internal static async Task UpdateOrderAsync(BO.Order order)
    {
        try
        {
            var existingOrder = WrapDal(() => s_dal.Order.Read(order.Id))
                ?? throw new BlDoesNotExistException(order.Id, typeof(DO.Order));

            var status = CalculateOrderStatus(order.Id);
            if (status != BO.OrderStatus.Open)
                throw new BlOrderCannotBeUpdatedException($"Order {order.Id} cannot be updated - status is {status}");

            if (string.IsNullOrWhiteSpace(order.CustomerName))
                throw new BlInvalidArgumentException("Customer name is required");
            if (!CourierManager.IsValidPhone(order.CustomerPhone))
                throw new BlInvalidArgumentException("Phone number must be 10 digits starting with 05");

            double lat, lon;
            if (existingOrder.OrderAddress != order.Address)
            {
                try
                {
                    (lat, lon) = await Tools.GetCoordinatesAsync(order.Address).ConfigureAwait(false);
                    order.Latitude = lat;
                    order.Longitude = lon;
                }
                catch (Exception ex)
                {
                    // Defensive: if geocoding fails during update, clear coordinates so simulator skips this order
                    Debug.WriteLine($"?? UpdateOrderAsync: Geocoding failed for '{order.Address}': {ex.Message}");
                    lat = 0;
                    lon = 0;
                    order.Latitude = 0;
                    order.Longitude = 0;
                }
            }
            else
            {
                lat = existingOrder.Latitude;
                lon = existingOrder.Longitude;
            }

            var updatedOrder = existingOrder with
            {
                TypeOfOrder = (DO.DeliveryType)order.OrderType,
                OrderDescription = order.Description,
                OrderAddress = order.Address,
                Latitude = lat,
                Longitude = lon,
                CustomerName = order.CustomerName,
                CustomerPhone = order.CustomerPhone,
                Volume = order.Volume,
                Weight = order.Weight,
                IsFragile = order.IsFragile
            };

            WrapDal(() => s_dal.Order.Update(updatedOrder));
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
        
        // Notify observers outside lock - stage 7
        Observers.NotifyItemUpdated(order.Id);
        Observers.NotifyListUpdated();
        // No courier affected here
    }

    /// <summary>
    /// Updates an existing order's information.
    /// </summary>
    /// <param name="order">Order data.</param>
    internal static void UpdateOrder(BO.Order order)
    {
        try
        {
            var existingOrder = WrapDal(() => s_dal.Order.Read(order.Id))
                ?? throw new BlDoesNotExistException(order.Id, typeof(DO.Order));

            var status = CalculateOrderStatus(order.Id);
            if (status != BO.OrderStatus.Open)
                throw new BlOrderCannotBeUpdatedException($"Order {order.Id} cannot be updated - status is {status}");

            if (string.IsNullOrWhiteSpace(order.CustomerName))
                throw new BlInvalidArgumentException("Customer name is required");
            if (!CourierManager.IsValidPhone(order.CustomerPhone))
                throw new BlInvalidArgumentException("Phone number must be 10 digits starting with 05");

            double lat, lon;
            if (existingOrder.OrderAddress != order.Address)
            {
                try
                {
                    // Use cache-only synchronous geocoding to avoid sync-over-async deadlock
                    (lat, lon) = Tools.GetCoordinatesSync(order.Address);
                    order.Latitude = lat;
                    order.Longitude = lon;
                }
                catch (Exception ex)
                {
                    throw new BlInvalidAddressException($"Failed to geocode address: {order.Address}", ex);
                }
            }
            else
            {
                lat = existingOrder.Latitude;
                lon = existingOrder.Longitude;
            }

            var updatedOrder = existingOrder with
            {
                TypeOfOrder = (DO.DeliveryType)order.OrderType,
                OrderDescription = order.Description,
                OrderAddress = order.Address,
                Latitude = lat,
                Longitude = lon,
                CustomerName = order.CustomerName,
                CustomerPhone = order.CustomerPhone,
                Volume = order.Volume,
                Weight = order.Weight,
                IsFragile = order.IsFragile
            };

            WrapDal(() => s_dal.Order.Update(updatedOrder));
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
        
        // Notify observers outside lock - stage 7
        Observers.NotifyItemUpdated(order.Id);
        Observers.NotifyListUpdated();
        // No courier affected here
    }

    /// <summary>
    /// Cancels an order by updating its active delivery or creating a cancellation record.
    /// </summary>
    /// <param name="orderId">Order id.</param>
    internal static void CancelOrder(int orderId)
    {
        int? affectedCourierId = null;

        try
        {
            var order = WrapDal(() => s_dal.Order.Read(orderId))
                ?? throw new BlDoesNotExistException(orderId, typeof(DO.Order));

            var status = CalculateOrderStatus(orderId);
            if (status != BO.OrderStatus.Open && status != BO.OrderStatus.InTreatment)
                throw new BlInvalidOperationException($"Order {orderId} cannot be cancelled - status is {status}");

            var clock = AdminManager.GetConfig().Clock;

            var activeDelivery = WrapDal(() => s_dal.Delivery
                    .ReadAll(d => d.OrderId == orderId && !d.TimeEndOfDelivery.HasValue).ToList())
                .FirstOrDefault();

            if (activeDelivery != null)
            {
                affectedCourierId = activeDelivery.CourierId;
                var cancelled = activeDelivery with { TimeEndOfDelivery = clock, StatusOfTheEndDelivery = DO.DeliveryStatus.Cancelled };
                WrapDal(() => s_dal.Delivery.Update(cancelled));
            }
            else
            {
                var cancellationDelivery = new DO.Delivery
                {
                    OrderId = orderId,
                    CourierId = 0,
                    TypeOfDelivery = order.TypeOfOrder,
                    TimeStartOfDelivery = clock,
                    TimeEndOfDelivery = clock,
                    StatusOfTheEndDelivery = DO.DeliveryStatus.Cancelled,
                    Distance = null
                };
                WrapDal(() => s_dal.Delivery.Create(cancellationDelivery));
            }
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
        
        // Notify observers outside lock - stage 7
        Observers.NotifyItemUpdated(orderId);
        Observers.NotifyListUpdated();
        // Notify courier observers (different manager)
        if (affectedCourierId.HasValue)
            CourierManager.Observers.NotifyItemUpdated(affectedCourierId.Value);
    }

    #endregion

    #region Order Lists

    /// <summary>
    /// Retrieves summary statistics of all orders.
    /// </summary>
    /// <returns>
    /// Order summary data.
    /// </returns>
    internal static Dictionary<string, int> GetOrderSummary()
    {
        try
        {
            var orders = WrapDal(() => s_dal.Order.ReadAll().ToList());
            var clock = AdminManager.GetConfig().Clock;
            var allDeliveries = WrapDal(() => s_dal.Delivery.ReadAll().ToList());

            var summaryQuery = from o in orders
                               let deliveries = allDeliveries.Where(d => d.OrderId == o.Id).ToList()
                               let latest = deliveries.OrderByDescending(d => d.Id).FirstOrDefault()
                               let status = CalculateOrderStatus(deliveries)
                               let schedule = CalculateScheduleStatus(o.CreationTime, latest?.TimeEndOfDelivery, status, clock)
                               group o by new { status, schedule } into g
                               select new { Key = $"{g.Key.status}_{g.Key.schedule}", Count = g.Count() };

            return summaryQuery.ToDictionary(x => x.Key, x => x.Count);
        }
        catch (Exception ex) when (ex is DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
    }

    /// <summary>
    /// Retrieves a list of orders with optional filtering and sorting.
    /// </summary>
    /// <param name="filterProperty">Filter property.</param>
    /// <param name="filterValue">Filter value.</param>
    /// <param name="sortProperty">Sort property.</param>
    /// <returns>
    /// Order list.
    /// </returns>
    internal static IEnumerable<BO.OrderInList> GetOrderList(BO.OrderFilterProperty? filterProperty, object? filterValue, BO.OrderSortProperty? sortProperty)
    {
        try
        {
            var config = AdminManager.GetConfig();
            var clock = config.Clock;

            var orders = WrapDal(() => s_dal.Order.ReadAll().ToList());
            var allDeliveries = WrapDal(() => s_dal.Delivery.ReadAll().ToList());

            var baseQuery = from o in orders
                            let deliveries = allDeliveries.Where(d => d.OrderId == o.Id).ToList()
                            let latest = deliveries.OrderByDescending(d => d.Id).FirstOrDefault()
                            let status = CalculateOrderStatus(deliveries)
                            let schedule = CalculateScheduleStatus(o.CreationTime, latest?.TimeEndOfDelivery, status, clock)
                            let airDistance = (config.Latitude.HasValue && config.Longitude.HasValue && HasValidCoords(o.Latitude, o.Longitude))
                                ? Tools.GetAirDistance(config.Latitude.Value, config.Longitude.Value, o.Latitude, o.Longitude)
                                : 0
                            let maxDeliveryTime = (DateTime.MaxValue - o.CreationTime > config.OrderTakingTime)
                                ? o.CreationTime + config.OrderTakingTime
                                : DateTime.MaxValue
                            let remainingTime = (status == BO.OrderStatus.Open || status == BO.OrderStatus.InTreatment)
                                ? (maxDeliveryTime - clock < TimeSpan.Zero ? TimeSpan.Zero : maxDeliveryTime - clock)
                                : TimeSpan.Zero
                            let completionTime = latest?.TimeEndOfDelivery.HasValue == true ? latest.TimeEndOfDelivery!.Value - o.CreationTime : TimeSpan.Zero
                            select new BO.OrderInList
                            {
                                DeliveryId = latest?.Id,
                                OrderId = o.Id,
                                OrderType = (BO.OrderType)o.TypeOfOrder,
                                AirDistance = airDistance,
                                OrderStatus = status,
                                ScheduleStatus = schedule,
                                RemainingTime = remainingTime,
                                CompletionTime = completionTime,
                                TotalDeliveries = deliveries.Count
                            };

            var materialized = baseQuery.ToList();

            if (filterProperty.HasValue && filterValue != null)
            {
                materialized = filterProperty.Value switch
                {
                    BO.OrderFilterProperty.OrderStatus => materialized.Where(o => o.OrderStatus.Equals(filterValue)).ToList(),
                    BO.OrderFilterProperty.ScheduleStatus => materialized.Where(o => o.ScheduleStatus.Equals(filterValue)).ToList(),
                    BO.OrderFilterProperty.OrderType => materialized.Where(o => o.OrderType.Equals(filterValue)).ToList(),
                    BO.OrderFilterProperty.Address => materialized.Where(o =>
                    {
                        var originalOrder = orders.FirstOrDefault(ord => ord.Id == o.OrderId);
                        return originalOrder != null &&
                               originalOrder.OrderAddress.Contains(filterValue.ToString()!, StringComparison.OrdinalIgnoreCase);
                    }).ToList(),
                    BO.OrderFilterProperty.CustomerName => materialized.Where(o =>
                    {
                        var originalOrder = orders.FirstOrDefault(ord => ord.Id == o.OrderId);
                        return originalOrder != null &&
                               originalOrder.CustomerName.Contains(filterValue.ToString()!, StringComparison.OrdinalIgnoreCase);
                    }).ToList(),
                    _ => materialized
                };
            }

            IEnumerable<BO.OrderInList> sorted = sortProperty switch
            {
                BO.OrderSortProperty.Id => materialized.OrderBy(o => o.OrderId),
                BO.OrderSortProperty.OrderStatus => materialized.OrderBy(o => o.OrderStatus),
                BO.OrderSortProperty.ScheduleStatus => materialized.OrderBy(o => o.ScheduleStatus),
                BO.OrderSortProperty.OrderType => materialized.OrderBy(o => o.OrderType),
                BO.OrderSortProperty.AirDistance => materialized.OrderBy(o => o.AirDistance),
                BO.OrderSortProperty.RemainingTime => materialized.OrderBy(o => o.RemainingTime),
                BO.OrderSortProperty.CreationTime => materialized.OrderBy(o =>
                {
                    var originalOrder = orders.FirstOrDefault(ord => ord.Id == o.OrderId);
                    return originalOrder?.CreationTime ?? DateTime.MinValue;
                }).ThenByDescending(o => o.OrderId),
                _ => materialized.OrderBy(o => o.OrderStatus)
            };

            return sorted.ToList();
        }
        catch (Exception ex) when (ex is DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
    }

    #endregion

    #region Delivery Operations

    /// <summary>
    /// Assigns an order to a courier for delivery (async version - uses network distance calculation).
    /// </summary>
    /// <param name="courierId">Courier id.</param>
    /// <param name="orderId">Order id.</param>
    internal static async Task SelectOrderForDeliveryAsync(int courierId, int orderId)
    {
        try
        {
            var courier = WrapDal(() => s_dal.Courier.Read(courierId))
                ?? throw new BlDoesNotExistException(courierId, typeof(DO.Courier));
            if (!courier.Active) throw new BlAuthorizationException($"Courier {courierId} is not active");

            var hasActive = WrapDal(() => s_dal.Delivery
                    .ReadAll(d => d.CourierId == courierId && !d.TimeEndOfDelivery.HasValue).ToList())
                .Any();
            if (hasActive) throw new BlCourierBusyException($"Courier {courierId} already has an active delivery");

            var order = WrapDal(() => s_dal.Order.Read(orderId))
                ?? throw new BlDoesNotExistException(orderId, typeof(DO.Order));

            var status = CalculateOrderStatus(orderId);
            if (status != BO.OrderStatus.Open) throw new BlOrderNotAvailableException($"Order {orderId} is not available - status is {status}");

            var config = AdminManager.GetConfig();
            var clock = config.Clock;

            double? distance = null;
            if (config.CompanyAddress != null)
            {
                try
                {
                    distance = await Tools.GetDistanceAsync(
                        config.CompanyAddress,
                        order.OrderAddress,
                        (BO.DeliveryType)courier.TypeOfVehicle).ConfigureAwait(false);

                    if (!distance.HasValue)
                    {
                        // Fallback to air distance calculation if robust routing fails
                        if (config.Latitude.HasValue && config.Longitude.HasValue && HasValidCoords(order.Latitude, order.Longitude))
                        {
                            // Use air distance multipled by 1.3 to estimate road distance
                            distance = Tools.GetAirDistance(config.Latitude.Value, config.Longitude.Value, order.Latitude, order.Longitude) * 1.3;
                        }
                        else
                        {
                            throw new BlDistanceCalculationFailedException(
                                $"Could not calculate distance for order {orderId}. " +
                                $"From: {config.CompanyAddress}, To: {order.OrderAddress}");
                        }
                    }

                    if (courier.MaxDistance.HasValue && distance.Value > courier.MaxDistance.Value)
                        throw new BlOrderNotAvailableException(
                            $"Order distance ({distance.Value:F2} km) exceeds courier max distance ({courier.MaxDistance.Value:F2} km)");

                    if (config.MaxDeliveryDistance.HasValue && distance.Value > config.MaxDeliveryDistance.Value)
                        throw new BlOrderNotAvailableException(
                            $"Order distance ({distance.Value:F2} km) exceeds system max distance ({config.MaxDeliveryDistance.Value:F2} km)");
                }
                catch (BO.BlInvalidAddressException ex)
                {
                    throw new BlOrderNotAvailableException(
                        $"Order {orderId} has invalid address and cannot be delivered", ex);
                }
                catch (BO.BlDistanceCalculationFailedException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new BlDistanceCalculationFailedException(
                        $"Unexpected error calculating distance for order {orderId}", ex);
                }
            }
            else
            {
                throw new BlInvalidOperationException(
                    "Company address is not configured. Cannot calculate delivery distances.");
            }

            var delivery = new DO.Delivery
            {
                OrderId = orderId,
                CourierId = courierId,
                TypeOfDelivery = order.TypeOfOrder,
                TimeStartOfDelivery = clock,
                Distance = distance,
                StatusOfTheEndDelivery = DO.DeliveryStatus.Created,
                TimeEndOfDelivery = null
            };

            WrapDal(() => s_dal.Delivery.Create(delivery));
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException or DalAlreadyExistsException)
        {
            throw MapDalException(ex);
        }
        
        // Notify observers outside lock - stage 7
        Observers.NotifyItemUpdated(orderId);
        Observers.NotifyListUpdated();
        // Notify courier observers (different manager)
        CourierManager.Observers.NotifyItemUpdated(courierId);
    }

    /// <summary>
    /// Assigns an order to a courier for delivery.
    /// </summary>
    /// <param name="courierId">Courier id.</param>
    /// <param name="orderId">Order id.</param>
    internal static void SelectOrderForDelivery(int courierId, int orderId)
    {
        try
        {
            var courier = WrapDal(() => s_dal.Courier.Read(courierId))
                ?? throw new BlDoesNotExistException(courierId, typeof(DO.Courier));
            if (!courier.Active) throw new BlAuthorizationException($"Courier {courierId} is not active");

            var hasActive = WrapDal(() => s_dal.Delivery
                    .ReadAll(d => d.CourierId == courierId && !d.TimeEndOfDelivery.HasValue).ToList())
                .Any();
            if (hasActive) throw new BlCourierBusyException($"Courier {courierId} already has an active delivery");

            var order = WrapDal(() => s_dal.Order.Read(orderId))
                ?? throw new BlDoesNotExistException(orderId, typeof(DO.Order));

            var status = CalculateOrderStatus(orderId);
            if (status != BO.OrderStatus.Open) throw new BlOrderNotAvailableException($"Order {orderId} is not available - status is {status}");

            var config = AdminManager.GetConfig();
            var clock = config.Clock;

            double? distance = null;
            if (config.CompanyAddress != null)
            {
                try
                {
                    distance = Tools.GetDistance(
                        config.CompanyAddress,
                        order.OrderAddress,
                        (BO.DeliveryType)courier.TypeOfVehicle);

                    if (!distance.HasValue)
                    {
                        // Fallback to air distance calculation if robust routing fails
                        if (config.Latitude.HasValue && config.Longitude.HasValue && HasValidCoords(order.Latitude, order.Longitude))
                        {
                            // Use air distance multipled by 1.3 to estimate road distance
                            distance = Tools.GetAirDistance(config.Latitude.Value, config.Longitude.Value, order.Latitude, order.Longitude) * 1.3;
                        }
                        else
                        {
                            throw new BlDistanceCalculationFailedException(
                                $"Could not calculate distance for order {orderId}. " +
                                $"From: {config.CompanyAddress}, To: {order.OrderAddress}");
                        }
                    }

                    if (courier.MaxDistance.HasValue && distance.Value > courier.MaxDistance.Value)
                        throw new BlOrderNotAvailableException(
                            $"Order distance ({distance.Value:F2} km) exceeds courier max distance ({courier.MaxDistance.Value:F2} km)");

                    if (config.MaxDeliveryDistance.HasValue && distance.Value > config.MaxDeliveryDistance.Value)
                        throw new BlOrderNotAvailableException(
                            $"Order distance ({distance.Value:F2} km) exceeds system max distance ({config.MaxDeliveryDistance.Value:F2} km)");
                }
                catch (BO.BlInvalidAddressException ex)
                {
                    throw new BlOrderNotAvailableException(
                        $"Order {orderId} has invalid address and cannot be delivered", ex);
                }
                catch (BO.BlDistanceCalculationFailedException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new BlDistanceCalculationFailedException(
                        $"Unexpected error calculating distance for order {orderId}", ex);
                }
            }
            else
            {
                throw new BlInvalidOperationException(
                    "Company address is not configured. Cannot calculate delivery distances.");
            }

            var delivery = new DO.Delivery
            {
                OrderId = orderId,
                CourierId = courierId,
                TypeOfDelivery = order.TypeOfOrder,
                TimeStartOfDelivery = clock,
                Distance = distance,
                StatusOfTheEndDelivery = DO.DeliveryStatus.Created,
                TimeEndOfDelivery = null
            };

            WrapDal(() => s_dal.Delivery.Create(delivery));
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException or DalAlreadyExistsException)
        {
            throw MapDalException(ex);
        }
        
        // Notify observers outside lock - stage 7
        Observers.NotifyItemUpdated(orderId);
        Observers.NotifyListUpdated();
        // Notify courier observers (different manager)
        CourierManager.Observers.NotifyItemUpdated(courierId);
    }

    /// <summary>
    /// Marks a delivery as finished.
    /// </summary>
    /// <param name="deliveryId">Delivery id.</param>
    /// <param name="finishType">Finish type.</param>
    internal static void FinishDelivery(int deliveryId, BO.DeliveryFinishType finishType)
    {
        int affectedOrderId;
        int affectedCourierId = 0;
        
        try
        {
            var delivery = WrapDal(() => s_dal.Delivery.Read(deliveryId))
                ?? throw new BlDoesNotExistException(deliveryId, typeof(DO.Delivery));
            if (delivery.TimeEndOfDelivery.HasValue)
                throw new BlInvalidOperationException($"Delivery {deliveryId} is already finished");

            affectedOrderId = delivery.OrderId;
            affectedCourierId = delivery.CourierId;

            var status = finishType switch
            {
                BO.DeliveryFinishType.Supplied => DO.DeliveryStatus.Delivered,
                BO.DeliveryFinishType.CustomerNotFound => DO.DeliveryStatus.Failed,
                BO.DeliveryFinishType.CustomerRefused => DO.DeliveryStatus.Refused,
                BO.DeliveryFinishType.Cancelled => DO.DeliveryStatus.Cancelled,
                BO.DeliveryFinishType.Failed => DO.DeliveryStatus.Failed,
                _ => DO.DeliveryStatus.Failed
            };

            var clock = AdminManager.GetConfig().Clock;
            var updated = delivery with { TimeEndOfDelivery = clock, StatusOfTheEndDelivery = status };

            WrapDal(() => s_dal.Delivery.Update(updated));
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
        
        // Notify observers outside lock - stage 7
        Observers.NotifyItemUpdated(affectedOrderId);
        Observers.NotifyListUpdated();
        if (affectedCourierId != 0)
            CourierManager.Observers.NotifyItemUpdated(affectedCourierId);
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

    private static async Task<double?> CalculateActualDistanceAsync(string? fromAddress, string? toAddress, BO.DeliveryType deliveryType)
    {
        if (string.IsNullOrWhiteSpace(fromAddress) || string.IsNullOrWhiteSpace(toAddress))
            return null;

        try { return await Tools.GetDistanceAsync(fromAddress!, toAddress!, deliveryType).ConfigureAwait(false); }
        catch { return null; }
    }

    private static double? CalculateActualDistance(string? fromAddress, string? toAddress, BO.DeliveryType deliveryType)
    {
        if (string.IsNullOrWhiteSpace(fromAddress) || string.IsNullOrWhiteSpace(toAddress))
            return null;

        try { return Tools.GetDistance(fromAddress!, toAddress!, deliveryType); }
        catch { return null; }
    }

    /// <summary>
    /// Checks whether coordinates are valid (non-zero and within valid latitude/longitude ranges).
    /// </summary>
    /// <param name="lat">Latitude value.</param>
    /// <param name="lon">Longitude value.</param>
    /// <returns>
    /// True if coordinates are valid; otherwise, false.
    /// </returns>
    private static bool HasValidCoords(double lat, double lon)
        => lat != 0 && lon != 0 && lat >= -90 && lat <= 90 && lon >= -180 && lon <= 180;

    /// <summary>
    /// Generates the OrderInProgress view for a specific delivery.
    /// </summary>
    /// <param name="deliveryId">Delivery id.</param>
    /// <returns>
    /// The order in progress data.
    /// </returns>
    internal static BO.OrderInProgress GetOrderInProgress(int deliveryId)
    {
        try
        {
            var delivery = WrapDal(() => s_dal.Delivery.Read(deliveryId))
                ?? throw new BlDoesNotExistException(deliveryId, typeof(DO.Delivery));
            var order = WrapDal(() => s_dal.Order.Read(delivery.OrderId))
                ?? throw new BlDoesNotExistException(delivery.OrderId, typeof(DO.Order));
            var config = AdminManager.GetConfig();
            var clock = config.Clock;
            var courier = WrapDal(() => s_dal.Courier.Read(delivery.CourierId));

            double airDistance = 0;
            if (config.Latitude.HasValue && config.Longitude.HasValue && HasValidCoords(order.Latitude, order.Longitude))
                airDistance = Tools.GetAirDistance(config.Latitude.Value, config.Longitude.Value, order.Latitude, order.Longitude);

            DateTime expected = delivery.TimeStartOfDelivery;
            if (delivery.Distance.HasValue && courier != null)
            {
                var avgSpeed = GetAvgSpeed((BO.DeliveryType)courier.TypeOfVehicle);
                if (avgSpeed > 0 && delivery.Distance.Value >= 0)
                {
                    double hours = delivery.Distance.Value / avgSpeed;
                    if (hours > 0 && hours < 8760)
                        expected = delivery.TimeStartOfDelivery.AddHours(hours);
                }
            }

            var maxDeliveryTime = (DateTime.MaxValue - order.CreationTime > config.OrderTakingTime)
                ? order.CreationTime + config.OrderTakingTime
                : DateTime.MaxValue;

            var scheduleStatus = CalculateScheduleStatus(order.CreationTime, null, BO.OrderStatus.InTreatment, clock);
            var remaining = maxDeliveryTime - clock;
            if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;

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
                ExpectedDeliveryTime = expected,
                MaxDeliveryTime = maxDeliveryTime,
                OrderStatus = BO.OrderStatus.InTreatment,
                ScheduleStatus = scheduleStatus,
                RemainingTime = remaining
            };
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
    }

    /// <summary>
    /// Retrieves a courier's delivery history.
    /// </summary>
    /// <param name="courierId">Courier id.</param>
    /// <param name="orderTypeFilter">Order type filter.</param>
    /// <param name="sortProperty">Sort property.</param>
    /// <returns>
    /// Delivery history list.
    /// </returns>
    internal static IEnumerable<BO.ClosedDeliveryInList> GetClosedDeliveries(int courierId, BO.OrderType? orderTypeFilter, BO.ClosedDeliverySortProperty? sortProperty)
    {
        try
        {
            var deliveries = WrapDal(() => s_dal.Delivery
                .ReadAll(d => d.CourierId == courierId && d.TimeEndOfDelivery.HasValue).ToList());

            var orderIds = deliveries.Select(d => d.OrderId).Distinct().ToList();

            var allOrders = WrapDal(() => s_dal.Order.ReadAll().ToList())
                .Where(o => orderIds.Contains(o.Id)).ToList();

            var baseQuery = from d in deliveries
                            let order = allOrders.FirstOrDefault(o => o.Id == d.OrderId)
                            where order != null
                            let completion = d.TimeEndOfDelivery!.Value - d.TimeStartOfDelivery
                            select new BO.ClosedDeliveryInList
                            {
                                DeliveryId = d.Id,
                                OrderId = d.OrderId,
                                OrderType = (BO.OrderType)order!.TypeOfOrder,
                                Address = order.OrderAddress,
                                DeliveryType = (BO.DeliveryType)d.TypeOfDelivery,
                                ActualDistance = d.Distance,
                                StartTime = d.TimeStartOfDelivery,
                                CompletionTime = completion,
                                FinishType = d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered ? BO.DeliveryFinishType.Supplied :
                                             d.StatusOfTheEndDelivery == DO.DeliveryStatus.Refused ? BO.DeliveryFinishType.CustomerRefused :
                                             d.StatusOfTheEndDelivery == DO.DeliveryStatus.Cancelled ? BO.DeliveryFinishType.Cancelled :
                                             BO.DeliveryFinishType.Failed
                            };
            var list = baseQuery.ToList();

            if (orderTypeFilter.HasValue)
                list = list.Where(d => d.OrderType == orderTypeFilter.Value).ToList();

            IEnumerable<BO.ClosedDeliveryInList> sorted = sortProperty switch
            {
                BO.ClosedDeliverySortProperty.DeliveryId => list.OrderByDescending(d => d.DeliveryId),
                BO.ClosedDeliverySortProperty.OrderId => list.OrderBy(d => d.OrderId),
                BO.ClosedDeliverySortProperty.OrderType => list.OrderBy(d => d.OrderType),
                BO.ClosedDeliverySortProperty.DeliveryType => list.OrderBy(d => d.DeliveryType),
                BO.ClosedDeliverySortProperty.StartTime => list.OrderByDescending(d => d.StartTime),
                BO.ClosedDeliverySortProperty.CompletionTime => list.OrderBy(d => d.CompletionTime),
                BO.ClosedDeliverySortProperty.FinishType => list.OrderBy(d => d.FinishType),
                BO.ClosedDeliverySortProperty.ActualDistance => list.OrderBy(d => d.ActualDistance ?? 0),
                _ => list.OrderByDescending(d => d.DeliveryId)
            };

            return sorted.ToList();
        }
        catch (Exception ex) when (ex is DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
    }

    /// <summary>
    /// Retrieves available open orders for a courier (async version - uses network distance calculation).
    /// </summary>
    /// <param name="courierId">Courier id.</param>
    /// <param name="orderTypeFilter">Order type filter.</param>
    /// <param name="sortProperty">Sort property.</param>
    /// <returns>
    /// Open order list.
    /// </returns>
    internal static async Task<IEnumerable<BO.OpenOrderInList>> GetOpenOrdersAsync(int courierId, BO.OrderType? orderTypeFilter, BO.OpenOrderSortProperty? sortProperty)
    {
        try
        {
            var courier = WrapDal(() => s_dal.Courier.Read(courierId))
                ?? throw new BlDoesNotExistException(courierId, typeof(DO.Courier));

            var config = AdminManager.GetConfig();
            var clock = config.Clock;

            var allOrders = WrapDal(() => s_dal.Order.ReadAll().ToList());
            var allDeliveries = WrapDal(() => s_dal.Delivery.ReadAll().ToList());

            var openOrders = allOrders.Where(o =>
            {
                var orderDeliveries = allDeliveries.Where(d => d.OrderId == o.Id).ToList();
                return CalculateOrderStatus(orderDeliveries) == BO.OrderStatus.Open;
            }).ToList();

            var list = new List<BO.OpenOrderInList>();

            foreach (var o in openOrders)
            {
                double airDistance = (config.Latitude.HasValue && config.Longitude.HasValue && HasValidCoords(o.Latitude, o.Longitude))
                    ? Tools.GetAirDistance(config.Latitude.Value, config.Longitude.Value, o.Latitude, o.Longitude)
                    : 0;

                // Filter by air distance first
                if ((courier.MaxDistance.HasValue && airDistance > courier.MaxDistance.Value) ||
                    (config.MaxDeliveryDistance.HasValue && airDistance > config.MaxDeliveryDistance.Value))
                    continue;

                // Calculate actual distance asynchronously
                double? actualDistance = await CalculateActualDistanceAsync(config.CompanyAddress, o.OrderAddress, (BO.DeliveryType)courier.TypeOfVehicle).ConfigureAwait(false);

                TimeSpan? estimatedTime = actualDistance.HasValue
                    ? TimeSpan.FromHours(actualDistance.Value / GetAvgSpeed((BO.DeliveryType)courier.TypeOfVehicle))
                    : null;

                var maxDeliveryTime = (DateTime.MaxValue - o.CreationTime > config.OrderTakingTime)
                    ? o.CreationTime + config.OrderTakingTime
                    : DateTime.MaxValue;

                var scheduleStatus = CalculateScheduleStatus(o.CreationTime, null, BO.OrderStatus.Open, clock);
                var remaining = maxDeliveryTime - clock < TimeSpan.Zero ? TimeSpan.Zero : maxDeliveryTime - clock;

                list.Add(new BO.OpenOrderInList
                {
                    CourierId = courierId,
                    OrderId = o.Id,
                    OrderType = (BO.OrderType)o.TypeOfOrder,
                    Volume = o.Volume,
                    Weight = o.Weight,
                    IsFragile = o.IsFragile,
                    Address = o.OrderAddress,
                    AirDistance = airDistance,
                    ActualDistance = actualDistance,
                    EstimatedTime = estimatedTime,
                    ScheduleStatus = scheduleStatus,
                    RemainingTime = remaining,
                    MaxDeliveryTime = maxDeliveryTime
                });
            }

            if (orderTypeFilter.HasValue)
                list = list.Where(o => o.OrderType == orderTypeFilter.Value).ToList();

            IEnumerable<BO.OpenOrderInList> sorted = sortProperty switch
            {
                BO.OpenOrderSortProperty.Id => list.OrderBy(o => o.OrderId),
                BO.OpenOrderSortProperty.OrderType => list.OrderBy(o => o.OrderType),
                BO.OpenOrderSortProperty.AirDistance => list.OrderBy(o => o.AirDistance),
                BO.OpenOrderSortProperty.ActualDistance => list.OrderBy(o => o.ActualDistance ?? double.MaxValue),
                BO.OpenOrderSortProperty.EstimatedTime => list.OrderBy(o => o.EstimatedTime ?? TimeSpan.MaxValue),
                BO.OpenOrderSortProperty.ScheduleStatus => list.OrderBy(o => o.ScheduleStatus),
                BO.OpenOrderSortProperty.RemainingTime => list.OrderBy(o => o.RemainingTime),
                _ => list.OrderBy(o => o.RemainingTime)
            };

            return sorted.ToList();
        }
        catch (Exception ex) when (ex is DalInvalidArgumentException or DalDoesNotExistException)
        {
            throw MapDalException(ex);
        }
    }

    /// <summary>
    /// Retrieves available open orders for a courier.
    /// </summary>
    /// <param name="courierId">Courier id.</param>
    /// <param name="orderTypeFilter">Order type filter.</param>
    /// <param name="sortProperty">Sort property.</param>
    /// <returns>
    /// Open order list.
    /// </returns>
    internal static IEnumerable<BO.OpenOrderInList> GetOpenOrders(int courierId, BO.OrderType? orderTypeFilter, BO.OpenOrderSortProperty? sortProperty)
    {
        try
        {
            var courier = WrapDal(() => s_dal.Courier.Read(courierId))
                ?? throw new BlDoesNotExistException(courierId, typeof(DO.Courier));

            var config = AdminManager.GetConfig();
            var clock = config.Clock;

            var allOrders = WrapDal(() => s_dal.Order.ReadAll().ToList());
            var allDeliveries = WrapDal(() => s_dal.Delivery.ReadAll().ToList());

            var openOrders = allOrders.Where(o =>
            {
                var orderDeliveries = allDeliveries.Where(d => d.OrderId == o.Id).ToList();
                return CalculateOrderStatus(orderDeliveries) == BO.OrderStatus.Open;
            }).ToList();

            var projected = from o in openOrders
                            let airDistance = (config.Latitude.HasValue && config.Longitude.HasValue && HasValidCoords(o.Latitude, o.Longitude))
                                ? Tools.GetAirDistance(config.Latitude.Value, config.Longitude.Value, o.Latitude, o.Longitude)
                                : 0
                            where (!courier.MaxDistance.HasValue || airDistance <= courier.MaxDistance.Value) &&
                                  (!config.MaxDeliveryDistance.HasValue || airDistance <= config.MaxDeliveryDistance.Value)
                            let actualDistance = CalculateActualDistance(config.CompanyAddress, o.OrderAddress, (BO.DeliveryType)courier.TypeOfVehicle)
                            let estimatedTime = actualDistance.HasValue
                                ? TimeSpan.FromHours(actualDistance.Value / GetAvgSpeed((BO.DeliveryType)courier.TypeOfVehicle))
                                : (TimeSpan?)null
                            let maxDeliveryTime = (DateTime.MaxValue - o.CreationTime > config.OrderTakingTime)
                                ? o.CreationTime + config.OrderTakingTime
                                : DateTime.MaxValue
                            let scheduleStatus = CalculateScheduleStatus(o.CreationTime, null, BO.OrderStatus.Open, clock)
                            let remaining = maxDeliveryTime - clock < TimeSpan.Zero ? TimeSpan.Zero : maxDeliveryTime - clock
                            select new BO.OpenOrderInList
                            {
                                CourierId = courierId,
                                OrderId = o.Id,
                                OrderType = (BO.OrderType)o.TypeOfOrder,
                                Volume = o.Volume,
                                Weight = o.Weight,
                                IsFragile = o.IsFragile,
                                Address = o.OrderAddress,
                                AirDistance = airDistance,
                                ActualDistance = actualDistance,
                                EstimatedTime = estimatedTime,
                                ScheduleStatus = scheduleStatus,
                                RemainingTime = remaining,
                                MaxDeliveryTime = maxDeliveryTime
                            };

            var list = projected.ToList();

            if (orderTypeFilter.HasValue)
                list = list.Where(o => o.OrderType == orderTypeFilter.Value).ToList();

            IEnumerable<BO.OpenOrderInList> sorted = sortProperty switch
            {
                BO.OpenOrderSortProperty.Id => list.OrderBy(o => o.OrderId),
                BO.OpenOrderSortProperty.OrderType => list.OrderBy(o => o.OrderType),
                BO.OpenOrderSortProperty.AirDistance => list.OrderBy(o => o.AirDistance),
                BO.OpenOrderSortProperty.ActualDistance => list.OrderBy(o => o.ActualDistance ?? double.MaxValue),
                BO.OpenOrderSortProperty.EstimatedTime => list.OrderBy(o => o.EstimatedTime ?? TimeSpan.MaxValue),
                BO.OpenOrderSortProperty.ScheduleStatus => list.OrderBy(o => o.ScheduleStatus),
                BO.OpenOrderSortProperty.RemainingTime => list.OrderBy(o => o.RemainingTime),
                _ => list.OrderBy(o => o.RemainingTime)
            };

            return sorted.ToList();
        }
        catch (Exception ex) when (ex is DalInvalidArgumentException or DalDoesNotExistException)
        {
            throw MapDalException(ex);
        }
    }

    #endregion

    #region Periodic Updates

    internal static void PeriodicOrdersUpdate(DateTime oldClock, DateTime newClock)
    {
        if (s_periodicMutex.CheckAndSetInProgress())
            return;

        try
        {
            bool anyUpdated = false;
            var updatedOrderIds = new HashSet<int>();
            var updatedCourierIds = new HashSet<int>();
            
            try
            {
                var config = AdminManager.GetConfig();

                var allOrders = WrapDal(() => s_dal.Order.ReadAll().ToList());
                var allDeliveries = WrapDal(() => s_dal.Delivery.ReadAll().ToList());

                var activeOrders = from o in allOrders
                                   let deliveries = allDeliveries.Where(d => d.OrderId == o.Id).ToList()
                                   let status = CalculateOrderStatus(deliveries)
                                   where status == BO.OrderStatus.Open || status == BO.OrderStatus.InTreatment
                                   select new { Order = o, Status = status, Deliveries = deliveries };

                // Materialize the query to avoid deferred LINQ execution while doing DAL operations
                var activeList = activeOrders.ToList();

                foreach (var item in activeList)
                {
                    var maxDeliveryTime = item.Order.CreationTime + config.OrderTakingTime;
                    var riskTime = maxDeliveryTime - config.RiskRange;

                    var oldScheduleStatus = CalculateScheduleStatus(item.Order.CreationTime, null, item.Status, oldClock);
                    var newScheduleStatus = CalculateScheduleStatus(item.Order.CreationTime, null, item.Status, newClock);

                    if (oldScheduleStatus != newScheduleStatus)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            $"Order #{item.Order.Id} schedule status changed: {oldScheduleStatus} ? {newScheduleStatus}");

                        anyUpdated = true;

                        // Update DAL under short lock and collect ids for notification
                        lock (AdminManager.BlMutex)
                        {
                            s_dal.Order.Update(item.Order);
                        }

                        updatedOrderIds.Add(item.Order.Id);

                        // If this order currently has an active delivery, notify its courier as well
                        var activeDeliveryForOrder = item.Deliveries.FirstOrDefault(d => !d.TimeEndOfDelivery.HasValue);
                        if (activeDeliveryForOrder != null && activeDeliveryForOrder.CourierId != 0)
                            updatedCourierIds.Add(activeDeliveryForOrder.CourierId);
                    }

                    if (newScheduleStatus == BO.ScheduleStatus.Late &&
                        item.Status == BO.OrderStatus.Open &&
                        newClock > maxDeliveryTime.AddHours(24))
                    {
                        System.Diagnostics.Debug.WriteLine(
                            $"Order #{item.Order.Id} is severely overdue (24+ hours late).");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error in PeriodicOrdersUpdate: {ex.GetType().Name}: {ex.Message}");
            }

            // Notify observers outside lock - stage 7
            foreach (var id in updatedOrderIds)
                Observers.NotifyItemUpdated(id);

            // Also notify courier observers for affected couriers
            foreach (var cid in updatedCourierIds)
                CourierManager.Observers.NotifyItemUpdated(cid);
            
            if (anyUpdated)
                Observers.NotifyListUpdated();
        }
        finally
        {
            s_periodicMutex.UnsetInProgress();
        }
    }

    #endregion
}
