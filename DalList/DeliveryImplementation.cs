namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

/// <summary>
/// Provides DAL-only CRUD operations for deliveries with no business validations.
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
    /// Creates a DAL delivery record in the in-memory store.
    /// </summary>
    /// <param name="item">Delivery entity to persist.</param>
    /// <returns>Identifier assigned to the created delivery.</returns>
    /// <exception cref="DalAlreadyExistsException">Thrown when a delivery with the same identifier already exists.</exception>
    /// <exception cref="DalInvalidArgumentException">Thrown when the provided delivery violates DAL constraints.</exception>
    public int Create(Delivery item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Delivery instance cannot be null.");
        if (item.Id != 0)
            throw new DalInvalidArgumentException("Identifier must be left unset.");

        int newId = Config.NextDeliveryId;
        var entityToAdd = Clone(item);
        entityToAdd.Id = newId;

        DataSource.Deliveries.Add(entityToAdd);
        return newId;
    }

    /// <summary>
    /// Retrieves a DAL delivery by identifier.
    /// </summary>
    /// <param name="id">Identifier of the delivery to retrieve.</param>
    /// <returns>The delivery if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">Thrown when the identifier violates DAL constraints.</exception>
    public Delivery? Read(int id)
    {
        if (id <= 0)
            throw new DalInvalidArgumentException("Identifier must be a positive integer.");

        var entity = DataSource.Deliveries.FirstOrDefault(d => d.Id == id);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves the first DAL delivery that matches the supplied predicate.
    /// </summary>
    /// <param name="filter">Filter used to locate the delivery.</param>
    /// <returns>The delivery if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">Thrown when the predicate violates DAL constraints.</exception>
    public Delivery? Read(Func<Delivery, bool> filter)
    {
        if (filter is null)
            throw new DalInvalidArgumentException("Filter cannot be null.");

        var entity = DataSource.Deliveries.FirstOrDefault(filter);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves all DAL deliveries, optionally filtered by predicate.
    /// </summary>
    /// <param name="predicate">Filter applied to the returned deliveries.</param>
    /// <returns>Enumerable collection of deliveries.</returns>
    /// <exception cref="DalInvalidArgumentException">Thrown when the predicate violates DAL constraints.</exception>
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
    /// Updates a DAL delivery stored in memory.
    /// </summary>
    /// <param name="item">Delivery entity carrying the updated state.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the delivery does not exist.</exception>
    /// <exception cref="DalInvalidArgumentException">Thrown when the delivery violates DAL constraints.</exception>
    public void Update(Delivery item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Delivery instance cannot be null.");

        var existing = DataSource.Deliveries.FirstOrDefault(d => d.Id == item.Id);
        if (existing is null)
            throw new DalDoesNotExistException(item.Id, typeof(Delivery));

        int idx = DataSource.Deliveries.IndexOf(existing);
        DataSource.Deliveries[idx] = Clone(item);
    }

    /// <summary>
    /// Deletes a DAL delivery by identifier.
    /// </summary>
    /// <param name="id">Identifier of the delivery to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the delivery does not exist.</exception>
    /// <exception cref="DalInvalidArgumentException">Thrown when the identifier violates DAL constraints.</exception>
    public void Delete(int id)
    {
        if (id <= 0)
  throw new DalInvalidArgumentException("Identifier must be a positive integer.");
  
        var existing = DataSource.Deliveries.FirstOrDefault(d => d.Id == id);
        if (existing is null)
            throw new DalDoesNotExistException(id, typeof(Delivery));

        DataSource.Deliveries.Remove(existing);
    }

    /// <summary>
    /// Deletes all DAL deliveries from the in-memory store.
    /// </summary>
    public void DeleteAll()
    {
        DataSource.Deliveries.Clear();
    }
}
