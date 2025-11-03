namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Provides CRUD operations for order entities in the in-memory store.
/// </summary>
public class OrderImplementation : IOrder
{
    /// <summary>
    /// Creates a new entity in the data source.
    /// </summary>
    /// <param name="item">The order entity to create.</param>
    /// <returns>The identifier assigned to the created entity.</returns>
    public int Create(Order item)
    {
        item.Id = Config.NextOrderId; // לא NextDeliveryId!
        DataSource.Orders.Add(item);
        return item.Id;
    }

    /// <summary>
    /// Retrieves an entity by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to retrieve.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    public Order? Read(int id) =>
        DataSource.Orders.FirstOrDefault(o => o.Id == id);

    /// <summary>
    /// Retrieves all entities from the data source.
    /// </summary>
    /// <param name="predicate">Optional filter to apply to the result set.</param>
    /// <returns>An enumerable sequence of entities.</returns>
    public IEnumerable<Order> ReadAll(Func<Order, bool>? predicate = null) =>
        predicate is null
            ? DataSource.Orders.ToList()
            : DataSource.Orders.Where(predicate).ToList();

    /// <summary>
    /// Updates an existing entity in the data source.
    /// </summary>
    /// <param name="item">The order entity to update.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the entity does not exist.</exception>
    /// <exception cref="ArgumentNullException">Thrown when the order instance is null.</exception>
    /// <exception cref="KeyNotFoundException">Thrown when the order does not exist.</exception>
    public void Update(Order item)
    {
        if (item is null) throw new ArgumentNullException(nameof(item));
        int idx = DataSource.Orders.FindIndex(o => o.Id == item.Id);
        if (idx < 0) throw new KeyNotFoundException($"Order {item.Id} not found.");
        DataSource.Orders[idx] = item;
    }

    /// <summary>
    /// Deletes an entity from the data source by identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the entity does not exist.</exception>
    /// <exception cref="KeyNotFoundException">Thrown when the order does not exist.</exception>
    public void Delete(int id)
    {
        int removed = DataSource.Orders.RemoveAll(o => o.Id == id);
        if (removed == 0) throw new KeyNotFoundException($"Order {id} not found.");
    }

    /// <summary>
    /// Deletes all entities from the data source.
    /// </summary>
    public void DeleteAll() => DataSource.Orders.Clear();
}