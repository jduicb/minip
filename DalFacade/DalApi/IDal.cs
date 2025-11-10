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
    ICourier Courier { get; }

    /// <summary>
    /// Gets the DAL delivery repository.
    /// </summary>
    IDelivery Delivery { get; }

    /// <summary>
    /// Gets the DAL order repository.
    /// </summary>
    IOrder Order { get; }

    /// <summary>
    /// Clears DAL persistence and restores technical defaults.
    /// </summary>
    void ResetDB();
}
