namespace Dal;
using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

/// <summary>
/// Provides CRUD operations for order entities in the in-memory store.
/// </summary>
internal class OrderImplementation : IOrder
{
    private static Order Clone(Order source) => new()
    {
        Id = source.Id,
        TypeOfOrder = source.TypeOfOrder,
        OrderDescription = source.OrderDescription,
        OrderAddress = source.OrderAddress,
        Latitude = source.Latitude,
        Longitude = source.Longitude,
        CustomerName = source.CustomerName,
        CustomerPhone = source.CustomerPhone,
    };

    /// <summary>
    /// Creates a new entity in the data source.
    /// </summary>
    /// <param name="item">The order entity to create.</param>
    /// <returns>The identifier assigned to the created entity.</returns>
    public int Create(Order item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Order instance cannot be null.");

        if (item.Id != 0)
            throw new DalInvalidArgumentException("Order identifier must be left unset.");

        if (string.IsNullOrWhiteSpace(item.OrderDescription))
            throw new DalInvalidArgumentException("Order must include a description.");

        if (string.IsNullOrWhiteSpace(item.OrderAddress))
            throw new DalInvalidArgumentException("Order must include an address.");

        if (string.IsNullOrWhiteSpace(item.CustomerName))
            throw new DalInvalidArgumentException("Order must include a customer name.");

        if (string.IsNullOrWhiteSpace(item.CustomerPhone))
            throw new DalInvalidArgumentException("Order must include a customer phone.");

        int newId = Config.NextOrderId;
        var entityToAdd = Clone(item);
        entityToAdd.Id = newId;

        DataSource.Orders.Add(entityToAdd);
        return newId;
    }

    /// <summary>
    /// Retrieves an entity by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to retrieve.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    public Order? Read(int id)
    {
        var entity = DataSource.Orders.FirstOrDefault(o => o.Id == id);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves the first entity matching the provided filter.
    /// </summary>
    /// <param name="filter">The predicate to filter entities.</param>
    /// <returns>The first matching entity if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">Thrown when filter is null.</exception>
    public Order? Read(Func<Order, bool> filter)
    {
        if (filter is null)
            throw new DalInvalidArgumentException("Filter cannot be null.");

        var entity = DataSource.Orders.FirstOrDefault(filter);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves all entities from the data source.
    /// </summary>
    /// <param name="predicate">Optional filter to apply to the result set.</param>
    /// <returns>An enumerable sequence of entities.</returns>
    public IEnumerable<Order> ReadAll(Func<Order, bool>? predicate = null)
    {
        IEnumerable<Order> query = DataSource.Orders;
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return query.Select(Clone).ToList();
    }

    /// <summary>
    /// Updates an existing entity in the data source.
    /// </summary>
    /// <param name="item">The order entity to update.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the order does not exist.</exception>
    public void Update(Order item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Order instance cannot be null.");

        int idx = DataSource.Orders.FindIndex(o => o.Id == item.Id);
        if (idx < 0)
            throw new DalDoesNotExistException(item.Id, typeof(Order));

        if (string.IsNullOrWhiteSpace(item.OrderDescription))
            throw new DalInvalidArgumentException("Order must include a description.");

        if (string.IsNullOrWhiteSpace(item.OrderAddress))
            throw new DalInvalidArgumentException("Order must include an address.");

        if (string.IsNullOrWhiteSpace(item.CustomerName))
            throw new DalInvalidArgumentException("Order must include a customer name.");

        if (string.IsNullOrWhiteSpace(item.CustomerPhone))
            throw new DalInvalidArgumentException("Order must include a customer phone.");

        DataSource.Orders[idx] = Clone(item);
    }

    /// <summary>
    /// Deletes an entity from the data source by identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the order does not exist.</exception>
    public void Delete(int id)
    {
        int idx = DataSource.Orders.FindIndex(o => o.Id == id);
        if (idx < 0)
            throw new DalDoesNotExistException(id, typeof(Order));

        DataSource.Orders.RemoveAt(idx);
    }

    /// <summary>
    /// Deletes all entities from the data source.
    /// </summary>
    public void DeleteAll()
    {
        DataSource.Orders.Clear();
    }
}
