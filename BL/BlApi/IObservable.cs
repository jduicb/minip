namespace BlApi;

/// <summary>
/// Provides registration and removal of observers for entity changes.
/// </summary>
public interface IObservable
{
    /// <summary>
    /// Registers an observer for changes in a list of entities.
    /// </summary>
    /// <param name="listObserver">Observer method to be registered.</param>
    void AddObserver(Action listObserver);

    /// <summary>
    /// Registers an observer for changes in a specific entity instance.
    /// </summary>
    /// <param name="id">Identifier of the entity instance to observe.</param>
    /// <param name="observer">Observer method to be registered.</param>
    void AddObserver(int id, Action observer);

    /// <summary>
    /// Unregisters an observer for changes in a list of entities.
    /// </summary>
    /// <param name="listObserver">Observer method to be unregistered.</param>
    void RemoveObserver(Action listObserver);

    /// <summary>
    /// Unregisters an observer for changes in a specific entity instance.
    /// </summary>
    /// <param name="id">Identifier of the entity instance that was observed.</param>
    /// <param name="observer">Observer method to be unregistered.</param>
    void RemoveObserver(int id, Action observer);
}
