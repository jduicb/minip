namespace BlApi;

/// <summary>
/// Business logic service interface for Courier entity operations.
/// Provides courier management functionality including authentication, 
/// CRUD operations, and delivery statistics.
/// </summary>
public interface ICourier : IObservable
{
    /// <summary>
    /// Authenticates a user (admin or courier) and returns their role and ID.
    /// </summary>
    /// <param name="id">User ID (courier ID or admin ID)</param>
    /// <param name="password">User password (optional for basic authentication)</param>
    /// <returns>Tuple containing UserRole and authenticated user ID</returns>
    /// <exception cref="BO.BlInvalidCredentialsException">Thrown when credentials are invalid</exception>
    /// <exception cref="BO.BlUserInactiveException">Thrown when courier account is inactive</exception>
    (BO.UserRole role, int id) Login(int id, string? password = null);

    /// <summary>
    /// Retrieves a filtered and sorted list of couriers for management view.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the list (must be admin)</param>
    /// <param name="isActiveFilter">Optional filter by active status</param>
    /// <param name="sortProperty">Optional property to sort by (default: Id)</param>
    /// <returns>Enumerable collection of courier list items with calculated statistics</returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    IEnumerable<BO.CourierInList> GetCourierList(
        int requesterId, 
        bool? isActiveFilter = null, 
        BO.CourierSortProperty? sortProperty = null);

    /// <summary>
    /// Retrieves detailed information about a specific courier including current order.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the details (admin or the courier themselves)</param>
    /// <param name="courierId">ID of the courier to retrieve</param>
    /// <returns>Full courier details including statistics and current order</returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester lacks permission</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found</exception>
    BO.Courier GetCourierDetails(int requesterId, int courierId);

    /// <summary>
    /// Updates an existing courier's information.
    /// </summary>
    /// <param name="requesterId">ID of user performing the update (admin or the courier themselves)</param>
    /// <param name="courierToUpdate">Courier object with updated values</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester lacks permission</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails (phone, email, max distance)</exception>
    /// <exception cref="BO.BlCourierBusyException">Thrown when trying to change delivery type while courier has active delivery</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found</exception>
    void UpdateCourier(int requesterId, BO.Courier courierToUpdate);

    /// <summary>
    /// Deletes a courier from the system.
    /// </summary>
    /// <param name="requesterId">ID of user performing deletion (must be admin)</param>
    /// <param name="courierId">ID of courier to delete</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlCourierHasHistoryException">Thrown when courier has delivery history (cannot delete)</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found</exception>
    void DeleteCourier(int requesterId, int courierId);

    /// <summary>
    /// Adds a new courier to the system.
    /// </summary>
    /// <param name="requesterId">ID of user adding the courier (must be admin)</param>
    /// <param name="newCourier">Courier object with initial values</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails (ID format, phone, email)</exception>
    /// <exception cref="BO.BlAlreadyExistsException">Thrown when courier ID already exists</exception>
    void AddCourier(int requesterId, BO.Courier newCourier);
}
