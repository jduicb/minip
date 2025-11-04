namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

/// <summary>
/// Provides CRUD operations for courier entities in the in-memory store.
/// </summary>
internal class CourierImplementation : ICourier
{
    private static Courier Clone(Courier source) => new()
    {
        Id = source.Id,
        FullName = source.FullName,
        PhoneNumber = source.PhoneNumber,
        Email = source.Email,
        Password = source.Password,
        Active = source.Active,
        MaxDistance = source.MaxDistance,
        TypeOfVehicle = source.TypeOfVehicle,
        StartToWork = source.StartToWork,
    };

    /// <summary>
    /// Creates a new entity in the data source.
    /// </summary>
    /// <param name="item">The courier entity to create.</param>
    /// <returns>The identifier assigned to the created entity.</returns>
    public int Create(Courier item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Courier instance cannot be null.");

        if (item.Id <= 0)
            throw new DalInvalidArgumentException("Courier identifier must be positive.");

        if (string.IsNullOrWhiteSpace(item.FullName))
            throw new DalInvalidArgumentException("Courier must have a full name.");

        if (string.IsNullOrWhiteSpace(item.PhoneNumber))
            throw new DalInvalidArgumentException("Courier must have a phone number.");

        lock (DataSource.SyncRoot)
        {
            if (DataSource.Couriers.Any(c => c.Id == item.Id))
                throw new DalAlreadyExistsException(item.Id, typeof(Courier));

            var entityToAdd = Clone(item);
            DataSource.Couriers.Add(entityToAdd);
            return entityToAdd.Id;
        }
    }

    /// <summary>
    /// Retrieves an entity by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to retrieve.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    public Courier? Read(int id)
    {
        lock (DataSource.SyncRoot)
        {
            var entity = DataSource.Couriers.FirstOrDefault(c => c.Id == id);
            return entity is null ? null : Clone(entity);
        }
    }

    /// <summary>
    /// Retrieves all entities from the data source.
    /// </summary>
    /// <param name="predicate">Optional filter to apply to the result set.</param>
    /// <returns>An enumerable sequence of entities.</returns>
    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? predicate = null)
    {
        lock (DataSource.SyncRoot)
        {
            IEnumerable<Courier> query = DataSource.Couriers;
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
    /// <param name="item">The courier entity to update.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the courier does not exist.</exception>
    public void Update(Courier item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Courier instance cannot be null.");

        lock (DataSource.SyncRoot)
        {
            int idx = DataSource.Couriers.FindIndex(c => c.Id == item.Id);
            if (idx < 0)
                throw new DalDoesNotExistException(item.Id, typeof(Courier));

            if (item.Id <= 0)
                throw new DalInvalidArgumentException("Courier identifier must be positive.");

            if (string.IsNullOrWhiteSpace(item.FullName))
                throw new DalInvalidArgumentException("Courier must have a full name.");

            if (string.IsNullOrWhiteSpace(item.PhoneNumber))
                throw new DalInvalidArgumentException("Courier must have a phone number.");

            DataSource.Couriers[idx] = Clone(item);
        }
    }

    /// <summary>
    /// Deletes an entity from the data source by identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the courier does not exist.</exception>
    public void Delete(int id)
    {
        lock (DataSource.SyncRoot)
        {
            int idx = DataSource.Couriers.FindIndex(c => c.Id == id);
            if (idx < 0)
                throw new DalDoesNotExistException(id, typeof(Courier));

            DataSource.Couriers.RemoveAt(idx);
        }
    }

    /// <summary>
    /// Deletes all entities from the data source.
    /// </summary>
    public void DeleteAll()
    {
        lock (DataSource.SyncRoot)
        {
            DataSource.Couriers.Clear();
        }
    }

    public Courier? Read(Func<Courier, bool> filter)
    {
        lock (DataSource.SyncRoot)
        {
            var entity = DataSource.Couriers.FirstOrDefault(o => filter(o));
            return entity is null ? null : Clone(entity);
        }
    }
}
