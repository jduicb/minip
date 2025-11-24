namespace Dal;

using DalApi;
using DO;

/// <summary>
/// Provides a DAL-only technical in-memory implementation with no business logic or validations.
/// </summary>
public sealed class DalList : IDal
{
    /// <summary>
    /// Gets the DAL configuration accessor for technical defaults.
    /// </summary>
    public IConfig Config { get; } = new ConfigImplementation();

    /// <summary>
    /// Gets the DAL courier repository for storage operations.
    /// </summary>
    public ICrud<Courier> Courier { get; } = new CourierImplementation();

    /// <summary>
    /// Gets the DAL delivery repository for storage operations.
    /// </summary>
    public ICrud<Delivery> Delivery { get; } = new DeliveryImplementation();

    /// <summary>
    /// Gets the DAL order repository for storage operations.
    /// </summary>
    public ICrud<Order> Order { get; } = new OrderImplementation();

    /// <summary>
    /// Clears DAL data sources and resets configuration state with no business logic or validations.
    /// </summary>
    public void ResetDB()
    {
        Config.Reset();
        Courier.DeleteAll();
        Delivery.DeleteAll();
        Order.DeleteAll();
    }
}
