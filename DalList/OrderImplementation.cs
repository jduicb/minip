namespace Dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DalApi;
using DO;

/// <summary>
/// Provides DAL-only CRUD operations for orders with no business validations.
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
        Volume = source.Volume,
        Weight = source.Weight,
        IsFragile = source.IsFragile,
        CreationTime = source.CreationTime
    };

    /// <summary>
    /// Creates a DAL order record in the in-memory store.
    /// </summary>
    /// <param name="item">Order entity to persist.</param>
    /// <returns>Identifier assigned to the created order.</returns>
    /// <exception cref="DalAlreadyExistsException">Thrown when an order with the same identifier already exists.</exception>
    /// <exception cref="DalInvalidArgumentException">Thrown when the provided order violates DAL constraints.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public int Create(Order item)
    {
        int newId = Config.NextOrderId;
        var entityToAdd = Clone(item);
        entityToAdd.Id = newId;

        DataSource.Orders.Add(entityToAdd);
        return newId;
    }

    /// <summary>
    /// Retrieves a DAL order by identifier.
    /// </summary>
    /// <param name="id">Identifier of the order to retrieve.</param>
    /// <returns>The order if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">Thrown when the identifier violates DAL constraints.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(int id)
    {
        var entity = DataSource.Orders.FirstOrDefault(o => o.Id == id);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves the first DAL order that matches the supplied predicate.
    /// </summary>
    /// <param name="filter">Filter used to locate the order.</param>
    /// <returns>The order if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">Thrown when the predicate violates DAL constraints.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(Func<Order, bool> filter)
    {
        var entity = DataSource.Orders.FirstOrDefault(filter);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves all DAL orders, optionally filtered by predicate.
    /// </summary>
    /// <param name="predicate">Filter applied to the returned orders.</param>
    /// <returns>Enumerable collection of orders.</returns>
    /// <exception cref="DalInvalidArgumentException">Thrown when the predicate violates DAL constraints.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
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
    /// Updates a DAL order stored in memory.
    /// </summary>
    /// <param name="item">Order entity carrying the updated state.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the order does not exist.</exception>
    /// <exception cref="DalInvalidArgumentException">Thrown when the order violates DAL constraints.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Order item)
    {
        var existing = DataSource.Orders.FirstOrDefault(o => o.Id == item.Id);
        if (existing is null)
            throw new DalDoesNotExistException(item.Id, typeof(Order));

        int idx = DataSource.Orders.IndexOf(existing);
        DataSource.Orders[idx] = Clone(item);
    }

    /// <summary>
    /// Deletes a DAL order by identifier.
    /// </summary>
    /// <param name="id">Identifier of the order to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the order does not exist.</exception>
    /// <exception cref="DalInvalidArgumentException">Thrown when the identifier violates DAL constraints.</exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        var existing = DataSource.Orders.FirstOrDefault(o => o.Id == id);
        if (existing is null)
            throw new DalDoesNotExistException(id, typeof(Order));

        DataSource.Orders.Remove(existing);
    }

    /// <summary>
    /// Deletes all DAL orders from the in-memory store.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.Orders.Clear();
    }
}
