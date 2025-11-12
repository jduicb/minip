namespace Dal;

using DalApi;
using DO;

/// <summary>
/// Provides a DAL-only in-memory implementation with no business logic or validations.
/// </summary>
public sealed class DalList : IDal
{
    /// <summary>
    /// Gets the DAL configuration accessor.
    /// </summary>
    public IConfig Config { get; } = new ConfigImplementation();

    /// <summary>
    /// Gets the DAL courier repository.
    /// </summary>
    public ICrud<Courier> Courier { get; } = new CourierImplementation();

    /// <summary>
    /// Gets the DAL delivery repository.
    /// </summary>
    public ICrud<Delivery> Delivery { get; } = new DeliveryImplementation();

    /// <summary>
    /// Gets the DAL order repository.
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
