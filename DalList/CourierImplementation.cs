namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

/// <summary>
/// Provides DAL-only CRUD operations for couriers with no business validations.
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
    /// Creates a DAL courier record in the in-memory store.
    /// </summary>
    /// <param name="item">Courier entity to persist.</param>
    /// <returns>Identifier assigned to the created courier.</returns>
    /// <exception cref="DalAlreadyExistsException">Thrown when a courier with the same identifier already exists.</exception>
    /// <exception cref="DalInvalidArgumentException">Thrown when the provided courier violates DAL constraints.</exception>
    public int Create(Courier item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Courier instance cannot be null.");
        if (item.Id != 0)
            throw new DalInvalidArgumentException("Identifier must be left unset.");

        int newId = Config.NextCourierId;
        var entityToAdd = Clone(item);
        entityToAdd.Id = newId;

        DataSource.Couriers.Add(entityToAdd);
        return newId;
    }

    /// <summary>
    /// Retrieves a DAL courier by identifier.
    /// </summary>
    /// <param name="id">Identifier of the courier to retrieve.</param>
    /// <returns>The courier if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">Thrown when the identifier violates DAL constraints.</exception>
    public Courier? Read(int id)
    {
        var entity = DataSource.Couriers.FirstOrDefault(c => c.Id == id);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves the first DAL courier that matches the supplied predicate.
    /// </summary>
    /// <param name="filter">Filter used to locate the courier.</param>
    /// <returns>The courier if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">Thrown when the predicate violates DAL constraints.</exception>
    public Courier? Read(Func<Courier, bool> filter)
    {
        if (filter is null)
            throw new DalInvalidArgumentException("Filter cannot be null.");

        var entity = DataSource.Couriers.FirstOrDefault(filter);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves all DAL couriers, optionally filtered by predicate.
    /// </summary>
    /// <param name="predicate">Filter applied to the returned couriers.</param>
    /// <returns>Enumerable collection of couriers.</returns>
    /// <exception cref="DalInvalidArgumentException">Thrown when the predicate violates DAL constraints.</exception>
    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? predicate = null)
    {
        IEnumerable<Courier> query = DataSource.Couriers;
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return query.Select(Clone).ToList();
    }

    /// <summary>
    /// Updates a DAL courier stored in memory.
    /// </summary>
    /// <param name="item">Courier entity carrying the updated state.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the courier does not exist.</exception>
    /// <exception cref="DalInvalidArgumentException">Thrown when the courier violates DAL constraints.</exception>
    public void Update(Courier item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Courier instance cannot be null.");

        var existing = DataSource.Couriers.FirstOrDefault(c => c.Id == item.Id);
        if (existing is null)
            throw new DalDoesNotExistException(item.Id, typeof(Courier));

        int idx = DataSource.Couriers.IndexOf(existing);
        DataSource.Couriers[idx] = Clone(item);
    }

    /// <summary>
    /// Deletes a DAL courier by identifier.
    /// </summary>
    /// <param name="id">Identifier of the courier to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the courier does not exist.</exception>
    /// <exception cref="DalInvalidArgumentException">Thrown when the identifier violates DAL constraints.</exception>
    public void Delete(int id)
    {
        var existing = DataSource.Couriers.FirstOrDefault(c => c.Id == id);
        if (existing is null)
            throw new DalDoesNotExistException(id, typeof(Courier));

        DataSource.Couriers.Remove(existing);
    }

    /// <summary>
    /// Deletes all DAL couriers from the in-memory store.
    /// </summary>
    public void DeleteAll()
    {
        DataSource.Couriers.Clear();
    }
}
