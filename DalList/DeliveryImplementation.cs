namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

/// <summary>
/// Provides CRUD operations for delivery entities in the in-memory store.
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
    /// Creates a new entity in the data source.
    /// </summary>
    /// <param name="item">The delivery entity to create.</param>
    /// <returns>The identifier assigned to the created entity.</returns>
    public int Create(Delivery item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Delivery instance cannot be null.");

        if (item.Id != 0)
            throw new DalInvalidArgumentException("Delivery identifier must be left unset.");

        if (item.OrderId <= 0)
            throw new DalInvalidArgumentException("Order identifier must be positive.");

        if (item.CourierId <= 0)
            throw new DalInvalidArgumentException("Courier identifier must be positive.");

        if (item.Distance < 0)
            throw new DalInvalidArgumentException("Delivery distance cannot be negative.");

        if (item.TimeEndOfDelivery is DateTime end && end < item.TimeStartOfDelivery)
            throw new DalInvalidArgumentException("Delivery end time cannot precede the start time.");

        lock (DataSource.SyncRoot)
        {
            if (!DataSource.Orders.Any(o => o.Id == item.OrderId))
                throw new DalInvalidArgumentException($"Order {item.OrderId} does not exist.");

            if (!DataSource.Couriers.Any(c => c.Id == item.CourierId))
                throw new DalInvalidArgumentException($"Courier {item.CourierId} does not exist.");

            int newId = Config.NextDeliveryId;
            var entityToAdd = Clone(item);
            entityToAdd.Id = newId;

            DataSource.Deliveries.Add(entityToAdd);
            return newId;
        }
    }

    /// <summary>
    /// Retrieves an entity by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to retrieve.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    public Delivery? Read(int id)
    {
        lock (DataSource.SyncRoot)
        {
            var entity = DataSource.Deliveries.FirstOrDefault(d => d.Id == id);
            return entity is null ? null : Clone(entity);
        }
    }

    /// <summary>
    /// Retrieves all entities from the data source.
    /// </summary>
    /// <param name="predicate">Optional filter to apply to the result set.</param>
    /// <returns>An enumerable sequence of entities.</returns>
    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? predicate = null)
    {
        lock (DataSource.SyncRoot)
        {
            IEnumerable<Delivery> query = DataSource.Deliveries;
            if (predicate is not null)
            {
                query = query.Where(predicate);
            }

            return query.Select(Clone).ToList();
        }
    }

    /// <summary>
    /// Updates an existing entity in the data source.
    /// </summary>
    /// <param name="item">The delivery entity to update.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the delivery does not exist.</exception>
    public void Update(Delivery item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Delivery instance cannot be null.");

        if (item.TimeEndOfDelivery is DateTime end && end < item.TimeStartOfDelivery)
            throw new DalInvalidArgumentException("Delivery end time cannot precede the start time.");

        lock (DataSource.SyncRoot)
        {
            int idx = DataSource.Deliveries.FindIndex(d => d.Id == item.Id);
            if (idx < 0)
                throw new DalDoesNotExistException(item.Id, typeof(Delivery));

            if (item.OrderId <= 0)
                throw new DalInvalidArgumentException("Order identifier must be positive.");

            if (item.CourierId <= 0)
                throw new DalInvalidArgumentException("Courier identifier must be positive.");

            if (item.Distance < 0)
                throw new DalInvalidArgumentException("Delivery distance cannot be negative.");

            if (!DataSource.Orders.Any(o => o.Id == item.OrderId))
                throw new DalInvalidArgumentException($"Order {item.OrderId} does not exist.");

            if (!DataSource.Couriers.Any(c => c.Id == item.CourierId))
                throw new DalInvalidArgumentException($"Courier {item.CourierId} does not exist.");

            DataSource.Deliveries[idx] = Clone(item);
        }
    }

    /// <summary>
    /// Deletes an entity from the data source by identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the delivery does not exist.</exception>
    public void Delete(int id)
    {
        lock (DataSource.SyncRoot)
        {
            int idx = DataSource.Deliveries.FindIndex(d => d.Id == id);
            if (idx < 0)
                throw new DalDoesNotExistException(id, typeof(Delivery));

            DataSource.Deliveries.RemoveAt(idx);
        }
    }

    /// <summary>
    /// Deletes all entities from the data source.
    /// </summary>
    public void DeleteAll()
    {
        lock (DataSource.SyncRoot)
        {
            DataSource.Deliveries.Clear();
        }
    }

    public Delivery? Read(Func<Delivery, bool> filter)
    {
        lock (DataSource.SyncRoot)
        {
            var entity = DataSource.Deliveries.FirstOrDefault(o => filter(o));
            return entity is null ? null : Clone(entity);
        }
    }
}
