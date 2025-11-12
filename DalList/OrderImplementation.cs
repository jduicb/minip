namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

/// <summary>
/// Provides DAL-only CRUD operations for orders through the technical in-memory repository with no business logic or validations.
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
    /// Creates a DAL order record in the technical in-memory store.
    /// </summary>
    /// <param name="item">Order entity to persist.</param>
    /// <returns>Identifier assigned to the created order.</returns>
    /// <exception cref="DalAlreadyExistsException">
    /// Thrown when the DAL Create operation detects an existing order identifier.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Create operation violates technical constraints.
    /// </exception>
    public int Create(Order item)
    {
        int newId = Config.NextOrderId;
        var entityToAdd = Clone(item);
        entityToAdd.Id = newId;

        DataSource.Orders.Add(entityToAdd);
        return newId;
    }

    /// <summary>
    /// Retrieves a DAL order by identifier from the technical in-memory store.
    /// </summary>
    /// <param name="id">Identifier of the order to retrieve.</param>
    /// <returns>The order if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Read operation violates technical constraints.
    /// </exception>
    public Order? Read(int id)
    {
        var entity = DataSource.Orders.FirstOrDefault(o => o.Id == id);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves the first DAL order that matches the supplied predicate in the technical in-memory store.
    /// </summary>
    /// <param name="filter">Filter used to locate the order.</param>
    /// <returns>The order if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Read operation violates technical constraints.
    /// </exception>
    public Order? Read(Func<Order, bool> filter)
    {
        var entity = DataSource.Orders.FirstOrDefault(filter);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves all DAL orders from the technical in-memory store, optionally filtered by predicate.
    /// </summary>
    /// <param name="predicate">Filter applied to the returned orders.</param>
    /// <returns>Enumerable collection of orders.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL ReadAll operation violates technical constraints.
    /// </exception>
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
    /// Updates a DAL order stored in the technical in-memory store.
    /// </summary>
    /// <param name="item">Order entity carrying the updated state.</param>
    /// <exception cref="DalDoesNotExistException">
    /// Thrown when the DAL Update operation targets a missing order.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Update operation violates technical constraints.
    /// </exception>
    public void Update(Order item)
    {
        int idx = DataSource.Orders.FindIndex(o => o.Id == item.Id);
        if (idx < 0)
            throw new DalDoesNotExistException(item.Id, typeof(Order));

        DataSource.Orders[idx] = Clone(item);
    }

    /// <summary>
    /// Deletes a DAL order by identifier from the technical in-memory store.
    /// </summary>
    /// <param name="id">Identifier of the order to delete.</param>
    /// <exception cref="DalDoesNotExistException">
    /// Thrown when the DAL Delete operation targets a missing order.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Delete operation violates technical constraints.
    /// </exception>
    public void Delete(int id)
    {
        int idx = DataSource.Orders.FindIndex(o => o.Id == id);
        if (idx < 0)
            throw new DalDoesNotExistException(id, typeof(Order));

        DataSource.Orders.RemoveAt(idx);
    }

    /// <summary>
    /// Deletes all DAL orders from the technical in-memory store.
    /// </summary>
    public void DeleteAll()
    {
        DataSource.Orders.Clear();
    }
}
