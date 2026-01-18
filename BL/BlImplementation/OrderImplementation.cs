using BlApi;
using Helpers;
using System.Threading.Tasks;

namespace BlImplementation;

/// <summary>
/// Implementation of order and delivery operations.
/// Provides order management, delivery assignment, and courier delivery operations.
/// </summary>
internal class OrderImplementation : IOrder
{
    /// <summary>
    /// Retrieves summary statistics of all orders grouped by status and schedule status.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the summary.</param>
    /// <returns>
    /// Summary counts grouped by status and schedule status.
    /// </returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    public Dictionary<string, int> GetOrderSummary(int requesterId)
    {
        AdminManager.VerifyAdmin(requesterId);
        return OrderManager.GetOrderSummary();
    }

    /// <summary>
    /// Retrieves a filtered and sorted list of all orders for management view.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the list.</param>
    /// <param name="filterProperty">Optional property to filter by.</param>
    /// <param name="filterValue">Value to match when filtering.</param>
    /// <param name="sortProperty">Optional property to sort by.</param>
    /// <returns>
    /// Enumerable collection of order list items with calculated statuses.
    /// </returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    public IEnumerable<BO.OrderInList> GetOrderList(
        int requesterId,
        BO.OrderFilterProperty? filterProperty = null,
        object? filterValue = null,
        BO.OrderSortProperty? sortProperty = null)
    {
        AdminManager.VerifyAdmin(requesterId);
        return OrderManager.GetOrderList(filterProperty, filterValue, sortProperty);
    }

    /// <summary>
    /// Retrieves detailed information about a specific order including delivery history.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the details.</param>
    /// <param name="orderId">ID of the order to retrieve.</param>
    /// <returns>
    /// Full order details including deliveries and calculated statuses.
    /// </returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when order is not found.</exception>
    public BO.Order GetOrderDetails(int requesterId, int orderId)
    {
        AdminManager.VerifyAdmin(requesterId);
        return OrderManager.GetOrder(orderId);
    }

    /// <summary>
    /// Updates an existing order's information (only for open orders).
    /// </summary>
    /// <param name="requesterId">ID of user performing the update.</param>
    /// <param name="orderToUpdate">Order object with updated values.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails.</exception>
    /// <exception cref="BO.BlInvalidAddressException">Thrown when address geocoding fails.</exception>
    /// <exception cref="BO.BlOrderCannotBeUpdatedException">Thrown when order is not in "Open" status.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when order is not found.</exception>
    public void UpdateOrder(int requesterId, BO.Order orderToUpdate)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        OrderManager.UpdateOrder(orderToUpdate);
    }

    /// <summary>
    /// Updates an existing order's information (async version - non-blocking).
    /// </summary>
    public async Task UpdateOrderAsync(int requesterId, BO.Order orderToUpdate)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        await OrderManager.UpdateOrderAsync(orderToUpdate).ConfigureAwait(false);
    }

    /// <summary>
    /// Cancels an order (creates a cancellation delivery record).
    /// </summary>
    /// <param name="requesterId">ID of user performing cancellation.</param>
    /// <param name="orderId">ID of order to cancel.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlInvalidOperationException">Thrown when the order cannot be cancelled.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when order is not found.</exception>
    public void CancelOrder(int requesterId, int orderId)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        OrderManager.CancelOrder(orderId);
    }

    /// <summary>
    /// Deletes an order from the system (NOT SUPPORTED - always throws exception).
    /// </summary>
    /// <param name="requesterId">ID of user attempting deletion.</param>
    /// <param name="orderId">ID of order to delete.</param>
    /// <exception cref="BO.BlOperationNotSupportedException">Always thrown.</exception>
    public void DeleteOrder(int requesterId, int orderId)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        throw new BO.BlOperationNotSupportedException("Orders cannot be deleted from the system");
    }

    /// <summary>
    /// Adds a new order to the system with geocoded coordinates.
    /// </summary>
    /// <param name="requesterId">ID of user adding the order.</param>
    /// <param name="newOrder">Order object with initial values.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails.</exception>
    /// <exception cref="BO.BlInvalidAddressException">Thrown when address geocoding fails.</exception>
    public void AddOrder(int requesterId, BO.Order newOrder)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        OrderManager.CreateOrder(newOrder);
    }

    /// <summary>
    /// Adds a new order to the system with geocoded coordinates (async version - non-blocking).
    /// </summary>
    /// <param name="requesterId">ID of user adding the order.</param>
    /// <param name="newOrder">Order object with initial values.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails.</exception>
    /// <exception cref="BO.BlInvalidAddressException">Thrown when address geocoding fails.</exception>
    public async Task AddOrderAsync(int requesterId, BO.Order newOrder)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        await OrderManager.CreateOrderAsync(newOrder).ConfigureAwait(false);
    }

    /// <summary>
    /// Marks a delivery as finished by the courier.
    /// </summary>
    /// <param name="requesterId">ID of courier finishing the delivery.</param>
    /// <param name="deliveryId">ID of the delivery to finish.</param>
    /// <param name="finishType">How the delivery concluded.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not the assigned courier.</exception>
    /// <exception cref="BO.BlInvalidOperationException">Thrown when delivery is already finished.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when delivery is not found.</exception>
    public void FinishDelivery(int requesterId, int deliveryId, BO.DeliveryFinishType finishType)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        // Get the delivery to verify the courier
        var dal = DalApi.Factory.Get;
        var delivery = dal.Delivery.Read(deliveryId)
            ?? throw new BO.BlDoesNotExistException(deliveryId, typeof(DO.Delivery));

        // Verify that the requester is the assigned courier
        if (delivery.CourierId != requesterId && !AdminManager.IsAdmin(requesterId))
            throw new BO.BlAuthorizationException($"User {requesterId} is not authorized to finish delivery {deliveryId}");

        OrderManager.FinishDelivery(deliveryId, finishType);
    }

    /// <summary>
    /// Assigns an open order to a courier for delivery (creates new delivery record).
    /// </summary>
    /// <param name="requesterId">ID of courier selecting the order.</param>
    /// <param name="orderId">ID of order to deliver.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not an active courier.</exception>
    /// <exception cref="BO.BlCourierBusyException">Thrown when courier already has an active delivery.</exception>
    /// <exception cref="BO.BlOrderNotAvailableException">Thrown when order is not in "Open" status.</exception>
    /// <exception cref="BO.BlDistanceCalculationFailedException">Thrown when route distance calculation fails.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when order or courier is not found.</exception>
    public void SelectOrderForDelivery(int requesterId, int orderId)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        // Verify that requester is a valid courier (not admin)
        var dal = DalApi.Factory.Get;
        var courier = dal.Courier.Read(requesterId);
        
        if (courier == null)
        {
            // If not a courier, check if admin - admins cannot select orders for delivery
            if (AdminManager.IsAdmin(requesterId))
                throw new BO.BlAuthorizationException("Admins cannot select orders for delivery");
            else
                throw new BO.BlDoesNotExistException(requesterId, typeof(DO.Courier));
        }

        OrderManager.SelectOrderForDelivery(requesterId, orderId);
    }

    /// <summary>
    /// Assigns an open order to a courier for delivery (async version - non-blocking).
    /// </summary>
    /// <param name="requesterId">ID of courier selecting the order.</param>
    /// <param name="orderId">ID of order to deliver.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not an active courier.</exception>
    /// <exception cref="BO.BlCourierBusyException">Thrown when courier already has an active delivery.</exception>
    /// <exception cref="BO.BlOrderNotAvailableException">Thrown when order is not in "Open" status.</exception>
    /// <exception cref="BO.BlDistanceCalculationFailedException">Thrown when route distance calculation fails.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when order or courier is not found.</exception>
    public async Task SelectOrderForDeliveryAsync(int requesterId, int orderId)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        // Verify that requester is a valid courier (not admin)
        var dal = DalApi.Factory.Get;
        DO.Courier? courier;
        lock (AdminManager.BlMutex)
        {
            courier = dal.Courier.Read(requesterId);
        }
        
        if (courier == null)
        {
            // If not a courier, check if admin - admins cannot select orders for delivery
            if (AdminManager.IsAdmin(requesterId))
                throw new BO.BlAuthorizationException("Admins cannot select orders for delivery");
            else
                throw new BO.BlDoesNotExistException(requesterId, typeof(DO.Courier));
        }

        await OrderManager.SelectOrderForDeliveryAsync(requesterId, orderId).ConfigureAwait(false);
    }

    /// <summary>
    /// Retrieves delivery history for a specific courier.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the history.</param>
    /// <param name="courierId">ID of the courier whose history to retrieve.</param>
    /// <param name="orderTypeFilter">Optional filter by order type.</param>
    /// <param name="sortProperty">Optional property to sort by.</param>
    /// <returns>
    /// Enumerable collection of closed delivery records.
    /// </returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester lacks permission.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found.</exception>
    public IEnumerable<BO.ClosedDeliveryInList> GetClosedDeliveriesForCourier(
        int requesterId,
        int courierId,
        BO.OrderType? orderTypeFilter = null,
        BO.ClosedDeliverySortProperty? sortProperty = null)
    {
        // Admin or the courier themselves can view history
        if (!AdminManager.IsAdmin(requesterId) && requesterId != courierId)
            throw new BO.BlAuthorizationException($"User {requesterId} is not authorized to view courier {courierId} delivery history");

        // Verify courier exists - with lock for thread-safety (stage 7)
        var dal = DalApi.Factory.Get;
        lock (AdminManager.BlMutex)
        {
            _ = dal.Courier.Read(courierId)
                ?? throw new BO.BlDoesNotExistException(courierId, typeof(DO.Courier));
        }

        return OrderManager.GetClosedDeliveries(courierId, orderTypeFilter, sortProperty);
    }

    /// <summary>
    /// Retrieves available open orders for a specific courier based on their vehicle type and max distance.
    /// </summary>
    /// <param name="requesterId">ID of courier requesting available orders.</param>
    /// <param name="orderTypeFilter">Optional filter by order type.</param>
    /// <param name="sortProperty">Optional property to sort by.</param>
    /// <returns>
    /// Enumerable collection of open orders with calculated distances and estimated times.
    /// </returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not a courier.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found.</exception>
    public IEnumerable<BO.OpenOrderInList> GetOpenOrdersForCourier(
        int requesterId,
        BO.OrderType? orderTypeFilter = null,
        BO.OpenOrderSortProperty? sortProperty = null)
    {
        // Verify that requester is a courier - with lock for thread-safety (stage 7)
        var dal = DalApi.Factory.Get;
        DO.Courier? courier;
        lock (AdminManager.BlMutex)
        {
            courier = dal.Courier.Read(requesterId);
        }
        
        if (courier == null)
            throw new BO.BlDoesNotExistException(requesterId, typeof(DO.Courier));

        return OrderManager.GetOpenOrders(requesterId, orderTypeFilter, sortProperty);
    }

    /// <summary>
    /// Retrieves available open orders for a specific courier (async version - non-blocking).
    /// </summary>
    /// <param name="requesterId">ID of courier requesting available orders.</param>
    /// <param name="orderTypeFilter">Optional filter by order type.</param>
    /// <param name="sortProperty">Optional property to sort by.</param>
    /// <returns>
    /// Enumerable collection of open orders with calculated distances and estimated times.
    /// </returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not a courier.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found.</exception>
    public async Task<IEnumerable<BO.OpenOrderInList>> GetOpenOrdersForCourierAsync(
        int requesterId,
        BO.OrderType? orderTypeFilter = null,
        BO.OpenOrderSortProperty? sortProperty = null)
    {
        // Verify that requester is a courier - with lock for thread-safety (stage 7)
        var dal = DalApi.Factory.Get;
        DO.Courier? courier;
        lock (AdminManager.BlMutex)
        {
            courier = dal.Courier.Read(requesterId);
        }
        
        if (courier == null)
            throw new BO.BlDoesNotExistException(requesterId, typeof(DO.Courier));

        return await OrderManager.GetOpenOrdersAsync(requesterId, orderTypeFilter, sortProperty).ConfigureAwait(false);
    }

    #region IObservable Implementation

    /// <summary>
    /// Register observer for changes in order list
    /// </summary>
    public void AddObserver(Action listObserver)
    {
        OrderManager.Observers.AddListObserver(listObserver);
    }

    /// <summary>
    /// Register observer for changes in a specific order instance
    /// </summary>
    public void AddObserver(int id, Action observer)
    {
        OrderManager.Observers.AddObserver(id, observer);
    }

    /// <summary>
    /// Unregister observer for changes in order list
    /// </summary>
    public void RemoveObserver(Action listObserver)
    {
        OrderManager.Observers.RemoveListObserver(listObserver);
    }

    /// <summary>
    /// Unregister observer for changes in a specific order instance
    /// </summary>
    public void RemoveObserver(int id, Action observer)
    {
        OrderManager.Observers.RemoveObserver(id, observer);
    }

    #endregion
}
