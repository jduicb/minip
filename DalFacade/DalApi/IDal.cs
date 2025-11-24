namespace DalApi;

/// <summary>
/// Aggregates DAL-only services dedicated to technical persistence with no business logic or validations.
/// </summary>
public interface IDal
{
    /// <summary>
    /// Gets the DAL configuration accessor for technical defaults.
    /// </summary>
    IConfig Config { get; }

    /// <summary>
    /// Gets the DAL courier repository for storage operations.
    /// </summary>
    ICrud<DO.Courier> Courier { get; }

    /// <summary>
    /// Gets the DAL delivery repository for storage operations.
    /// </summary>
    ICrud<DO.Delivery> Delivery { get; }

    /// <summary>
    /// Gets the DAL order repository for storage operations.
    /// </summary>
    ICrud<DO.Order> Order { get; }

    /// <summary>
    /// Clears DAL persistence and restores technical defaults with no business logic or validations.
    /// </summary>
    void ResetDB();
}
