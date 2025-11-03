namespace Dal;

using System;
using System.Collections.Generic;
using DalApi;
using DO;

/// <summary>
/// Provides CRUD operations for delivery entities in the in-memory store.
/// </summary>
public class DeliveryImplementation : IDelivery
{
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
    /// Retrieves an entity by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to retrieve.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    public Delivery? Read(int id) =>
        DataSource.Deliveries.Find(d => d.Id == id);

    /// <summary>
    /// Retrieves all entities from the data source.
    /// </summary>
    /// <returns>An enumerable sequence of entities.</returns>
    public List<Delivery> ReadAll() =>
        new List<Delivery>(DataSource.Deliveries);

    /// <summary>
    /// Updates an existing entity in the data source.
    /// </summary>
    /// <param name="item">The delivery entity to update.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the entity does not exist.</exception>
    public void Update(Delivery item)
    {
        int idx = DataSource.Deliveries.FindIndex(d => d.Id == item.Id);
        if (idx < 0)
            throw new Exception($"Delivery with ID={item.Id} not found");
        DataSource.Deliveries[idx] = item;
    }

    /// <summary>
    /// Deletes an entity from the data source by identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the entity does not exist.</exception>
    public void Delete(int id)
    {
        int removed = DataSource.Deliveries.RemoveAll(d => d.Id == id);
        if (removed == 0)
            throw new Exception($"Delivery with ID={id} not found");
    }

    /// <summary>
    /// Deletes all entities from the data source.
    /// </summary>
    public void DeleteAll() =>
        DataSource.Deliveries.Clear();

    int ICrud<Delivery>.Create(Delivery item)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Retrieves all entities from the data source.
    /// </summary>
    /// <param name="predicate">Optional filter to apply to the result set.</param>
    /// <returns>An enumerable sequence of entities.</returns>
    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? predicate = null)
    {
        throw new NotImplementedException();
    }
}
