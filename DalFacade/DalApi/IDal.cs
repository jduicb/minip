namespace DalApi;

/// <summary>
/// Aggregates DAL-only services without business logic or validations.
/// </summary>
public interface IDal
{
    /// <summary>
    /// Gets the DAL configuration accessor.
    /// </summary>
    IConfig Config { get; }

    /// <summary>
    /// Gets the DAL courier repository.
    /// </summary>
    ICrud<DO.Courier> Courier { get; }

    /// <summary>
    /// Gets the DAL delivery repository.
    /// </summary>
    ICrud<DO.Delivery> Delivery { get; }

    /// <summary>
    /// Gets the DAL order repository.
    /// </summary>
    ICrud<DO.Order> Order { get; }

    /// <summary>
    /// Clears DAL persistence and restores technical defaults with no business logic or validations.
    /// </summary>
    void ResetDB();
}
