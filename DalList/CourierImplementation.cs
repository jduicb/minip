namespace Dal;

using DalApi;
using DO;
using System.Collections.Generic;

/// <summary>
/// Provides CRUD operations for courier entities in the in-memory store.
/// </summary>
internal class CourierImplementation : ICourier
{
    
        /// <summary>
        /// Creates a new entity in the data source.
        /// </summary>
        /// <param name="item">The courier entity to create.</param>
        public void Create(ICourier item) => throw new NotImplementedException();
        /// <summary>
        /// Retrieves an entity by its identifier.
        /// </summary>
        /// <param name="id">The identifier of the entity to retrieve.</param>
        /// <returns>The entity if found; otherwise, null.</returns>
        public ICourier? Read(int id) => throw new NotImplementedException();
        /// <summary>
        /// Retrieves all entities from the data source.
        /// </summary>
        /// <returns>An enumerable sequence of entities.</returns>
        public List<ICourier> ReadAll() => throw new NotImplementedException();
        /// <summary>
        /// Updates an existing entity in the data source.
        /// </summary>
        /// <param name="item">The courier entity to update.</param>
        /// <exception cref="DalDoesNotExistException">Thrown when the entity does not exist.</exception>
        public void Update(ICourier item) => throw new NotImplementedException();
        /// <summary>
        /// Deletes an entity from the data source by identifier.
        /// </summary>
        /// <param name="id">The identifier of the entity to delete.</param>
        /// <exception cref="DalDoesNotExistException">Thrown when the entity does not exist.</exception>
        public void Delete(int id) => throw new NotImplementedException();
        /// <summary>
        /// Deletes all entities from the data source.
        /// </summary>
        public void DeleteAll() => throw new NotImplementedException();

    /// <summary>
    /// Creates a new entity in the data source.
    /// </summary>
    /// <param name="item">The delivery entity to create.</param>
    public void Create(Delivery item)
    {
        item.Id = Config.NextDeliveryId;
        DataSource.Deliveries.Add(item);
    }

    /// <summary>
    /// Creates a new entity in the data source.
    /// </summary>
    /// <param name="item">The courier entity to create.</param>
    /// <returns>The identifier assigned to the created entity.</returns>
    public int Create(Courier item)
    {
        throw new NotImplementedException();
    }

    Courier? ICrud<Courier>.Read(int id)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Retrieves all entities from the data source.
    /// </summary>
    /// <param name="predicate">Optional filter to apply to the result set.</param>
    /// <returns>An enumerable sequence of entities.</returns>
    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? predicate = null)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Updates an existing entity in the data source.
    /// </summary>
    /// <param name="item">The courier entity to update.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the entity does not exist.</exception>
    public void Update(Courier item)
    {
        throw new NotImplementedException();
    }
}