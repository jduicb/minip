namespace DalApi;

using System;
using System.Collections.Generic;
using DO;

/// <summary>
/// Declares DAL-only CRUD operations for technical persistence with no business logic or validations.
/// </summary>
public interface ICrud<T>
{
    /// <summary>
    /// Creates a new entity in the DAL data source for storage only.
    /// </summary>
    /// <param name="item">Entity instance to persist.</param>
    /// <returns>Identifier assigned to the created entity.</returns>
    /// <exception cref="DalAlreadyExistsException">
    /// Thrown when the DAL Create operation detects an existing entity identifier.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Create operation violates technical constraints.
    /// </exception>
    int Create(T item);

    /// <summary>
    /// Retrieves an entity by identifier from the DAL data source for read-only access.
    /// </summary>
    /// <param name="id">Identifier of the requested entity.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Read operation violates technical constraints.
    /// </exception>
    T? Read(int id);

    /// <summary>
    /// Retrieves the first entity matching a DAL predicate from the technical data source.
    /// </summary>
    /// <param name="filter">Filter used to locate the entity.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Read operation violates technical constraints.
    /// </exception>
    T? Read(Func<T, bool> filter);

    /// <summary>
    /// Retrieves all entities stored by the DAL data source.
    /// </summary>
    /// <param name="predicate">Optional DAL filter applied to the results.</param>
    /// <returns>Enumerable sequence of stored entities.</returns>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL ReadAll operation violates technical constraints.
    /// </exception>
    IEnumerable<T> ReadAll(Func<T, bool>? predicate = null);

    /// <summary>
    /// Updates an existing entity in the DAL data source without business processing.
    /// </summary>
    /// <param name="item">Entity instance carrying the new state.</param>
    /// <exception cref="DalDoesNotExistException">
    /// Thrown when the DAL Update operation targets a missing entity.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Update operation violates technical constraints.
    /// </exception>
    void Update(T item);

    /// <summary>
    /// Deletes an entity from the DAL data source by identifier.
    /// </summary>
    /// <param name="id">Identifier of the entity to delete.</param>
    /// <exception cref="DalDoesNotExistException">
    /// Thrown when the DAL Delete operation targets a missing entity.
    /// </exception>
    /// <exception cref="DalInvalidArgumentException">
    /// Thrown when the DAL Delete operation violates technical constraints.
    /// </exception>
    void Delete(int id);

    /// <summary>
    /// Deletes all entities from the DAL data source.
    /// </summary>
    void DeleteAll();
}
