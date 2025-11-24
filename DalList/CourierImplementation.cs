namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

/// <summary>
/// Provides DAL-only CRUD operations for couriers through the technical in-memory repository with no business logic or validations.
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
    /// Creates a DAL courier record in the technical in-memory store.
    /// </summary>
    /// <param name="item">Courier entity to persist.</param>
    /// <returns>Identifier assigned to the created courier.</returns>
    /// <exception cref="DalAlreadyExistsException">
    /// Thrown when the DAL Create operation detects an existing courier identifier.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Create operation violates technical constraints.
    /// </exception>
    public int Create(Courier item)
    {
        int newId = Config.NextCourierId;
        var entityToAdd = Clone(item);
        entityToAdd.Id = newId;

        DataSource.Couriers.Add(entityToAdd);
        return newId;
    }

    /// <summary>
    /// Retrieves a DAL courier by identifier from the technical in-memory store.
    /// </summary>
    /// <param name="id">Identifier of the courier to retrieve.</param>
    /// <returns>The courier if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Read operation violates technical constraints.
    /// </exception>
    public Courier? Read(int id)
    {
        var entity = DataSource.Couriers.FirstOrDefault(c => c.Id == id);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves the first DAL courier that matches the supplied predicate in the technical in-memory store.
    /// </summary>
    /// <param name="filter">Filter used to locate the courier.</param>
    /// <returns>The courier if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Read operation violates technical constraints.
    /// </exception>
    public Courier? Read(Func<Courier, bool> filter)
    {
        var entity = DataSource.Couriers.FirstOrDefault(filter);
        return entity is null ? null : Clone(entity);
    }

    /// <summary>
    /// Retrieves all DAL couriers from the technical in-memory store, optionally filtered by predicate.
    /// </summary>
    /// <param name="predicate">Filter applied to the returned couriers.</param>
    /// <returns>Enumerable collection of couriers.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL ReadAll operation violates technical constraints.
    /// </exception>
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
    /// Updates a DAL courier stored in the technical in-memory store.
    /// </summary>
    /// <param name="item">Courier entity carrying the updated state.</param>
    /// <exception cref="DalDoesNotExistException">
    /// Thrown when the DAL Update operation targets a missing courier.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Update operation violates technical constraints.
    /// </exception>
    public void Update(Courier item)
    {
        int idx = DataSource.Couriers.FindIndex(c => c.Id == item.Id);
        if (idx < 0)
            throw new DalDoesNotExistException(item.Id, typeof(Courier));

        DataSource.Couriers[idx] = Clone(item);
    }

    /// <summary>
    /// Deletes a DAL courier by identifier from the technical in-memory store.
    /// </summary>
    /// <param name="id">Identifier of the courier to delete.</param>
    /// <exception cref="DalDoesNotExistException">
    /// Thrown when the DAL Delete operation targets a missing courier.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Delete operation violates technical constraints.
    /// </exception>
    public void Delete(int id)
    {
        int idx = DataSource.Couriers.FindIndex(c => c.Id == id);
        if (idx < 0)
            throw new DalDoesNotExistException(id, typeof(Courier));

        DataSource.Couriers.RemoveAt(idx);
    }

    /// <summary>
    /// Deletes all DAL couriers from the technical in-memory store.
    /// </summary>
    public void DeleteAll()
    {
        DataSource.Couriers.Clear();
    }
}
