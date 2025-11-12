namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

/// <summary>
/// Provides DAL-only CRUD operations for deliveries through the technical in-memory repository with no business logic or validations.
/// </summary>
internal class DeliveryImplementation : IDelivery
{
    private static Delivery Clone(Delivery source) => new()
    {
        Id = source.Id,
        OrderId = source.OrderId,
        CourierId = source.CourierId,
        TypeOfDelivery = source.TypeOfDelivery,
        TimeStartOfDelivery = source.TimeStartOfDelivery,
        Distance = source.Distance,
        StatusOfTheEndDelivery = source.StatusOfTheEndDelivery,
        TimeEndOfDelivery = source.TimeEndOfDelivery,
    };

    /// <summary>
    /// Creates a DAL delivery record in the technical in-memory store.
    /// </summary>
    /// <param name="item">Delivery entity to persist.</param>
    /// <returns>Identifier assigned to the created delivery.</returns>
    /// <exception cref="DalAlreadyExistsException">
    /// Thrown when the DAL Create operation detects an existing delivery identifier.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Create operation violates technical constraints.
    /// </exception>
    public int Create(Delivery item)
    {
        int newId = Config.NextDeliveryId;
        var entityToAdd = Clone(item);
        entityToAdd.Id = newId;

        DataSource.Deliveries.Add(entityToAdd);
        return newId;
    }

    /// <summary>
    /// Retrieves a DAL delivery by identifier from the technical in-memory store.
    /// </summary>
    /// <param name="id">Identifier of the delivery to retrieve.</param>
    /// <returns>The delivery if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Read operation violates technical constraints.
    /// </exception>
    public Delivery? Read(int id)
    {
        var entity = DataSource.Deliveries.FirstOrDefault(d => d.Id == id);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves the first DAL delivery that matches the supplied predicate in the technical in-memory store.
    /// </summary>
    /// <param name="filter">Filter used to locate the delivery.</param>
    /// <returns>The delivery if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Read operation violates technical constraints.
    /// </exception>
    public Delivery? Read(Func<Delivery, bool> filter)
    {
        var entity = DataSource.Deliveries.FirstOrDefault(filter);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves all DAL deliveries from the technical in-memory store, optionally filtered by predicate.
    /// </summary>
    /// <param name="predicate">Filter applied to the returned deliveries.</param>
    /// <returns>Enumerable collection of deliveries.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL ReadAll operation violates technical constraints.
    /// </exception>
    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? predicate = null)
    {
        IEnumerable<Delivery> query = DataSource.Deliveries;
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return query.Select(Clone).ToList();
    }

    /// <summary>
    /// Updates a DAL delivery stored in the technical in-memory store.
    /// </summary>
    /// <param name="item">Delivery entity carrying the updated state.</param>
    /// <exception cref="DalDoesNotExistException">
    /// Thrown when the DAL Update operation targets a missing delivery.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Update operation violates technical constraints.
    /// </exception>
    public void Update(Delivery item)
    {
        int idx = DataSource.Deliveries.FindIndex(d => d.Id == item.Id);
        if (idx < 0)
            throw new DalDoesNotExistException(item.Id, typeof(Delivery));

        DataSource.Deliveries[idx] = Clone(item);
    }

    /// <summary>
    /// Deletes a DAL delivery by identifier from the technical in-memory store.
    /// </summary>
    /// <param name="id">Identifier of the delivery to delete.</param>
    /// <exception cref="DalDoesNotExistException">
    /// Thrown when the DAL Delete operation targets a missing delivery.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Delete operation violates technical constraints.
    /// </exception>
    public void Delete(int id)
    {
        int idx = DataSource.Deliveries.FindIndex(d => d.Id == id);
        if (idx < 0)
            throw new DalDoesNotExistException(id, typeof(Delivery));

        DataSource.Deliveries.RemoveAt(idx);
    }

    /// <summary>
    /// Deletes all DAL deliveries from the technical in-memory store.
    /// </summary>
    public void DeleteAll()
    {
        DataSource.Deliveries.Clear();
    }
}
