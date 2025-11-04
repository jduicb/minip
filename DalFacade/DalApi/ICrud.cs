namespace DalApi;

using DO;
using System;
using System.Collections.Generic;

/// <summary>
/// Defines generic CRUD operations for the data access layer.
/// </summary>
public interface ICrud<T>
{
    /// <summary>
    /// Creates a new entity in the data source.
    /// </summary>
    /// <param name="item">The entity instance to create.</param>
    /// <returns>The identifier assigned to the created entity.</returns>
    int Create(T item);

    /// <summary>
    /// Retrieves an entity by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to retrieve.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    T? Read(int id);


    T? Read(Func<T, bool> filter);

    /// <summary>
    /// Retrieves all entities from the data source.
    /// </summary>
    /// <param name="predicate">Optional filter to apply to the result set.</param>
    /// <returns>An enumerable sequence of entities.</returns>
    IEnumerable<T> ReadAll(Func<T, bool>? predicate = null);

    /// <summary>
    /// Updates an existing entity in the data source.
    /// </summary>
    /// <param name="item">The entity instance to update.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the entity does not exist.</exception>
    void Update(T item);

    /// <summary>
    /// Deletes an entity from the data source by identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to delete.</param>
    /// <exception cref="DalDoesNotExistException">Thrown when the entity does not exist.</exception>
    void Delete(int id);

    /// <summary>
    /// Deletes all entities from the data source.
    /// </summary>
    void DeleteAll();
}
