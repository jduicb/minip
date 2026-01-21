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
    BO.Order GetOrderDetails(int requesterId, int orderId);

    /// <summary>
    /// Updates an existing order's information (only for open orders).
    /// </summary>
    /// <param name="requesterId">ID of user performing the update.</param>
    /// <param name="orderToUpdate">Order object with updated values.</param>
    void UpdateOrder(int requesterId, BO.Order orderToUpdate);

    /// <summary>
    /// Updates an existing order's information (async version - non-blocking network calls).
    /// </summary>
    /// <param name="requesterId">ID of user performing the update.</param>
    /// <param name="orderToUpdate">Order object with updated values.</param>
    System.Threading.Tasks.Task UpdateOrderAsync(int requesterId, BO.Order orderToUpdate);

    /// <summary>
    /// Cancels an order (creates a cancellation delivery record).
    /// </summary>
    /// <param name="requesterId">ID of user performing cancellation.</param>
    /// <param name="orderId">ID of order to cancel.</param>
    void CancelOrder(int requesterId, int orderId);

    /// <summary>
    /// Deletes an order from the system (NOT SUPPORTED - always throws exception).
    /// </summary>
    /// <param name="requesterId">ID of user attempting deletion.</param>
    /// <param name="orderId">ID of order to delete.</param>
    void DeleteOrder(int requesterId, int orderId);

    /// <summary>
    /// Adds a new order to the system with geocoded coordinates.
    /// </summary>
    /// <param name="requesterId">ID of user adding the order.</param>
    /// <param name="newOrder">Order object with initial values.</param>
    void AddOrder(int requesterId, BO.Order newOrder);

    /// <summary>
    /// Adds a new order to the system with geocoded coordinates (async version - non-blocking network calls).
    /// </summary>
    /// <param name="requesterId">ID of user adding the order.</param>
    /// <param name="newOrder">Order object with initial values.</param>
    System.Threading.Tasks.Task AddOrderAsync(int requesterId, BO.Order newOrder);

    /// <summary>
    /// Marks a delivery as finished by the courier.
    /// </summary>
    /// <param name="requesterId">ID of courier finishing the delivery.</param>
    /// <param name="deliveryId">ID of the delivery to finish.</param>
    /// <param name="finishType">How the delivery concluded.</param>
    void FinishDelivery(int requesterId, int deliveryId, BO.DeliveryFinishType finishType);

    /// <summary>
    /// Assigns an open order to a courier for delivery (creates new delivery record).
    /// </summary>
    /// <param name="requesterId">ID of courier selecting the order.</param>
    /// <param name="orderId">ID of order to deliver.</param>
    void SelectOrderForDelivery(int requesterId, int orderId);

    /// <summary>
    /// Assigns an open order to a courier for delivery (async version - non-blocking network calls).
    /// </summary>
    /// <param name="requesterId">ID of courier selecting the order.</param>
    /// <param name="orderId">ID of order to deliver.</param>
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
    System.Threading.Tasks.Task<IEnumerable<BO.OpenOrderInList>> GetOpenOrdersForCourierAsync(
        int requesterId,
        BO.OrderType? orderTypeFilter = null,
        BO.OpenOrderSortProperty? sortProperty = null);
}
