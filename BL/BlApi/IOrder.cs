namespace BlApi;

/// <summary>
/// Business logic service interface for Order and Delivery entity operations.
/// Provides order management, delivery assignment, and courier delivery operations.
/// </summary>
public interface IOrder : IObservable
{
    /// <summary>
    /// Retrieves summary statistics of all orders grouped by status and schedule status.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the summary.</param>
    /// <returns>
    /// Summary counts grouped by status and schedule status.
    /// </returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    Dictionary<string, int> GetOrderSummary(int requesterId);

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
    IEnumerable<BO.OrderInList> GetOrderList(
        int requesterId,
        BO.OrderFilterProperty? filterProperty = null,
        object? filterValue = null,
        BO.OrderSortProperty? sortProperty = null);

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
    BO.Order GetOrderDetails(int requesterId, int orderId);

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
    void UpdateOrder(int requesterId, BO.Order orderToUpdate);

    /// <summary>
    /// Updates an existing order's information (async version - non-blocking network calls).
    /// </summary>
    /// <param name="requesterId">ID of user performing the update.</param>
    /// <param name="orderToUpdate">Order object with updated values.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails.</exception>
    /// <exception cref="BO.BlInvalidAddressException">Thrown when address geocoding fails.</exception>
    /// <exception cref="BO.BlOrderCannotBeUpdatedException">Thrown when order is not in "Open" status.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when order is not found.</exception>
    System.Threading.Tasks.Task UpdateOrderAsync(int requesterId, BO.Order orderToUpdate);

    /// <summary>
    /// Cancels an order (creates a cancellation delivery record).
    /// </summary>
    /// <param name="requesterId">ID of user performing cancellation.</param>
    /// <param name="orderId">ID of order to cancel.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlInvalidOperationException">Thrown when the order cannot be cancelled.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when order is not found.</exception>
    void CancelOrder(int requesterId, int orderId);

    /// <summary>
    /// Deletes an order from the system (NOT SUPPORTED - always throws exception).
    /// </summary>
    /// <param name="requesterId">ID of user attempting deletion.</param>
    /// <param name="orderId">ID of order to delete.</param>
    /// <exception cref="BO.BlOperationNotSupportedException">Always thrown.</exception>
    void DeleteOrder(int requesterId, int orderId);

    /// <summary>
    /// Adds a new order to the system with geocoded coordinates.
    /// </summary>
    /// <param name="requesterId">ID of user adding the order.</param>
    /// <param name="newOrder">Order object with initial values.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails.</exception>
    /// <exception cref="BO.BlInvalidAddressException">Thrown when address geocoding fails.</exception>
    void AddOrder(int requesterId, BO.Order newOrder);

    /// <summary>
    /// Adds a new order to the system with geocoded coordinates (async version - non-blocking network calls).
    /// </summary>
    /// <param name="requesterId">ID of user adding the order.</param>
    /// <param name="newOrder">Order object with initial values.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails.</exception>
    /// <exception cref="BO.BlInvalidAddressException">Thrown when address geocoding fails.</exception>
    System.Threading.Tasks.Task AddOrderAsync(int requesterId, BO.Order newOrder);

    /// <summary>
    /// Marks a delivery as finished by the courier.
    /// </summary>
    /// <param name="requesterId">ID of courier finishing the delivery.</param>
    /// <param name="deliveryId">ID of the delivery to finish.</param>
    /// <param name="finishType">How the delivery concluded.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not the assigned courier.</exception>
    /// <exception cref="BO.BlInvalidOperationException">Thrown when delivery is already finished.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when delivery is not found.</exception>
    void FinishDelivery(int requesterId, int deliveryId, BO.DeliveryFinishType finishType);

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
    void SelectOrderForDelivery(int requesterId, int orderId);

    /// <summary>
    /// Assigns an open order to a courier for delivery (async version - non-blocking network calls).
    /// </summary>
    /// <param name="requesterId">ID of courier selecting the order.</param>
    /// <param name="orderId">ID of order to deliver.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not an active courier.</exception>
    /// <exception cref="BO.BlCourierBusyException">Thrown when courier already has an active delivery.</exception>
    /// <exception cref="BO.BlOrderNotAvailableException">Thrown when order is not in "Open" status.</exception>
    /// <exception cref="BO.BlDistanceCalculationFailedException">Thrown when route distance calculation fails.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when order or courier is not found.</exception>
    System.Threading.Tasks.Task SelectOrderForDeliveryAsync(int requesterId, int orderId);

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
    IEnumerable<BO.ClosedDeliveryInList> GetClosedDeliveriesForCourier(
        int requesterId,
        int courierId,
        BO.OrderType? orderTypeFilter = null,
        BO.ClosedDeliverySortProperty? sortProperty = null);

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
    IEnumerable<BO.OpenOrderInList> GetOpenOrdersForCourier(
        int requesterId,
        BO.OrderType? orderTypeFilter = null,
        BO.OpenOrderSortProperty? sortProperty = null);

    /// <summary>
    /// Retrieves available open orders for a specific courier (async version - non-blocking network calls).
    /// </summary>
    /// <param name="requesterId">ID of courier requesting available orders.</param>
    /// <param name="orderTypeFilter">Optional filter by order type.</param>
    /// <param name="sortProperty">Optional property to sort by.</param>
    /// <returns>
    /// Enumerable collection of open orders with calculated distances and estimated times.
    /// </returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not a courier.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found.</exception>
    System.Threading.Tasks.Task<IEnumerable<BO.OpenOrderInList>> GetOpenOrdersForCourierAsync(
        int requesterId,
        BO.OrderType? orderTypeFilter = null,
        BO.OpenOrderSortProperty? sortProperty = null);
}
