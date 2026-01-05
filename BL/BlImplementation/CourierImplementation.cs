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
    /// <param name="id">User ID.</param>
    /// <param name="password">User password.</param>
    /// <returns>
    /// Authenticated user role and ID.
    /// </returns>
    /// <exception cref="BO.BlInvalidCredentialsException">Thrown when credentials are invalid.</exception>
    /// <exception cref="BO.BlUserInactiveException">Thrown when courier account is inactive.</exception>
    public (BO.UserRole role, int id) Login(int id, string? password = null)
    {
        return CourierManager.Login(id, password);
    }

    /// <summary>
    /// Retrieves a filtered and sorted list of couriers for management view.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the list.</param>
    /// <param name="isActiveFilter">Optional filter by active status.</param>
    /// <param name="sortProperty">Optional property to sort by.</param>
    /// <returns>
    /// Enumerable collection of courier list items with calculated statistics.
    /// </returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    public IEnumerable<BO.CourierInList> GetCourierList(
        int requesterId,
        bool? isActiveFilter = null,
        BO.CourierSortProperty? sortProperty = null)
    {
        AdminManager.VerifyAdmin(requesterId);
        return CourierManager.GetCourierList(isActiveFilter, sortProperty);
    }

    /// <summary>
    /// Retrieves detailed information about a specific courier including current order.
    /// </summary>
    /// <param name="requesterId">ID of user requesting the details.</param>
    /// <param name="courierId">ID of the courier to retrieve.</param>
    /// <returns>
    /// Full courier details including statistics and current order.
    /// </returns>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester lacks permission.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found.</exception>
    public BO.Courier GetCourierDetails(int requesterId, int courierId)
    {
        // Admin or the courier themselves can view details
        if (!AdminManager.IsAdmin(requesterId) && requesterId != courierId)
            throw new BO.BlAuthorizationException($"User {requesterId} is not authorized to view courier {courierId} details");

        return CourierManager.GetCourier(courierId);
    }

    /// <summary>
    /// Updates an existing courier's information.
    /// </summary>
    /// <param name="requesterId">ID of user performing the update.</param>
    /// <param name="courierToUpdate">Courier object with updated values.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester lacks permission.</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails.</exception>
    /// <exception cref="BO.BlCourierBusyException">Thrown when delivery type changes while courier has an active delivery.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found.</exception>
    public void UpdateCourier(int requesterId, BO.Courier courierToUpdate)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        // Admin or the courier themselves can update
        // However, only admin can change IsActive status
        bool isAdmin = AdminManager.IsAdmin(requesterId);
        bool isSelf = requesterId == courierToUpdate.Id;

        if (!isAdmin && !isSelf)
            throw new BO.BlAuthorizationException($"User {requesterId} is not authorized to update courier {courierToUpdate.Id}");

        // If non-admin is trying to change IsActive, prevent it
        if (!isAdmin)
        {
            var existingCourier = CourierManager.GetCourier(courierToUpdate.Id);
            if (existingCourier.IsActive != courierToUpdate.IsActive)
                throw new BO.BlAuthorizationException("Only admin can change courier active status");
        }

        CourierManager.UpdateCourier(courierToUpdate);
    }

    /// <summary>
    /// Deletes a courier from the system.
    /// </summary>
    /// <param name="requesterId">ID of user performing deletion.</param>
    /// <param name="courierId">ID of courier to delete.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlCourierHasHistoryException">Thrown when courier has delivery history.</exception>
    /// <exception cref="BO.BlDoesNotExistException">Thrown when courier is not found.</exception>
    public void DeleteCourier(int requesterId, int courierId)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        CourierManager.DeleteCourier(courierId);
    }

    /// <summary>
    /// Adds a new courier to the system.
    /// </summary>
    /// <param name="requesterId">ID of user adding the courier.</param>
    /// <param name="newCourier">Courier object with initial values.</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin.</exception>
    /// <exception cref="BO.BlInvalidArgumentException">Thrown when validation fails.</exception>
    /// <exception cref="BO.BlAlreadyExistsException">Thrown when courier ID already exists.</exception>
    public void AddCourier(int requesterId, BO.Courier newCourier)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); //stage 7
        
        AdminManager.VerifyAdmin(requesterId);
        CourierManager.CreateCourier(newCourier);
    }

    #region IObservable Implementation

    /// <summary>
    /// Registers an observer for changes in the courier list.
    /// </summary>
    public void AddObserver(Action listObserver)
    {
        CourierManager.Observers.AddListObserver(listObserver);
    }

    /// <summary>
    /// Registers an observer for changes in a specific courier instance.
    /// </summary>
    public void AddObserver(int id, Action observer)
    {
        CourierManager.Observers.AddObserver(id, observer);
    }

    /// <summary>
    /// Unregisters an observer for changes in the courier list.
    /// </summary>
    public void RemoveObserver(Action listObserver)
    {
        CourierManager.Observers.RemoveListObserver(listObserver);
    }

    /// <summary>
    /// Unregisters an observer for changes in a specific courier instance.
    /// </summary>
    public void RemoveObserver(int id, Action observer)
    {
        CourierManager.Observers.RemoveObserver(id, observer);
    }

    #endregion
}
