using BlApi;
using Helpers;

namespace BlImplementation;

/// <summary>
/// Implementation of courier management operations.
/// Provides courier CRUD operations, authentication, and statistics.
/// </summary>
internal class CourierImplementation : ICourier
{
    /// <summary>
    /// Authenticates a user (admin or courier) and returns their role and ID.
    /// </summary>
    /// <param name="id">User ID (courier ID or admin ID)</param>
    /// <param name="password">User password (optional for basic authentication)</param>
    /// <returns>Tuple containing UserRole and authenticated user ID</returns>
    /// <exception cref="BO.BlInvalidCredentialsException">Thrown when credentials are invalid</exception>
    /// <exception cref="BO.BlUserInactiveException">Thrown when courier account is inactive</exception>
    public (BO.UserRole role, int id) Login(int id, string? password = null)
    {
        // TODO: Implement login logic using CourierManager
        // Check if ID matches admin credentials
        // Otherwise check if courier exists and verify credentials
        // Throw BlInvalidCredentialsException if not found or password wrong
        // Throw BlUserInactiveException if courier is not active
        throw new NotImplementedException("Login not yet implemented");
    }

    /// <summary>
    /// Retrieves a filtered and sorted list of couriers for management view.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the list (must be admin)</param>
    /// <param name="isActiveFilter">Optional filter by active status</param>
    /// <param name="sortProperty">Optional property to sort by (default: Id)</param>
    /// <returns>Enumerable collection of courier list items with calculated statistics</returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    public IEnumerable<BO.CourierInList> GetCourierList(
        int requesterId,
        bool? isActiveFilter = null,
        BO.CourierSortProperty? sortProperty = null)
    {
        // TODO: Add authorization check - verify requesterId is admin
        // TODO: Implement using CourierManager to get list with statistics
        // Apply filters and sorting
        throw new NotImplementedException("GetCourierList not yet implemented");
    }

    /// <summary>
    /// Retrieves detailed information about a specific courier including current order.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the details (admin or the courier themselves)</param>
    /// <param name="courierId">ID of the courier to retrieve</param>
    /// <returns>Full courier details including statistics and current order</returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester lacks permission</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found</exception>
    public BO.Courier GetCourierDetails(int requesterId, int courierId)
    {
        // TODO: Add authorization check - verify requesterId is admin or is the courier themselves
        // TODO: Implement using CourierManager to get full courier details
        // Calculate statistics (on-time deliveries, late deliveries)
        // Get current order if exists
        throw new NotImplementedException("GetCourierDetails not yet implemented");
    }

    /// <summary>
    /// Updates an existing courier's information.
    /// </summary>
    /// <param name="requesterId">ID of user performing the update (admin or the courier themselves)</param>
    /// <param name="courierToUpdate">Courier object with updated values</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester lacks permission</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails (phone, email, max distance)</exception>
    /// <exception cref="BO.BlCourierBusyException">Thrown when trying to change delivery type while courier has active delivery</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found</exception>
    public void UpdateCourier(int requesterId, BO.Courier courierToUpdate)
    {
        // TODO: Add authorization check - verify requesterId is admin or is the courier themselves
        // TODO: Add validation for phone, email, max distance
        // TODO: Check if courier has active delivery when changing delivery type
        // TODO: Implement using CourierManager
        throw new NotImplementedException("UpdateCourier not yet implemented");
    }

    /// <summary>
    /// Deletes a courier from the system.
    /// </summary>
    /// <param name="requesterId">ID of user performing deletion (must be admin)</param>
    /// <param name="courierId">ID of courier to delete</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlCourierHasHistoryException">Thrown when courier has delivery history (cannot delete)</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found</exception>
    public void DeleteCourier(int requesterId, int courierId)
    {
        // TODO: Add authorization check - verify requesterId is admin
        // TODO: Check if courier has delivery history - if so, throw BlCourierHasHistoryException
        // TODO: Implement using CourierManager
        throw new NotImplementedException("DeleteCourier not yet implemented");
    }

    /// <summary>
    /// Adds a new courier to the system.
    /// </summary>
    /// <param name="requesterId">ID of user adding the courier (must be admin)</param>
    /// <param name="newCourier">Courier object with initial values</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails (ID format, phone, email)</exception>
    /// <exception cref="BO.BlAlreadyExistsException">Thrown when courier ID already exists</exception>
    public void AddCourier(int requesterId, BO.Courier newCourier)
    {
        // TODO: Add authorization check - verify requesterId is admin
        // TODO: Validate ID format (Israeli ID), phone, email
        // TODO: Check if courier ID already exists - if so, throw BlAlreadyExistsException
        // TODO: Implement using CourierManager
        throw new NotImplementedException("AddCourier not yet implemented");
    }
}
