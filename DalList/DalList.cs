using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DalTest")]

namespace Dal;
using DalApi;
using DO;

/// <summary>
/// Provides a DAL-only in-memory implementation with no business validations.
/// </summary>
internal sealed class DalList : IDal
{
    /// <summary>
    /// Gets the singleton instance of DalList.
    /// </summary>
    public static IDal Instance { get; } = new DalList();

    /// <summary>
    /// Private constructor to prevent external instantiation.
    /// </summary>
    private DalList() { }

    /// <summary>
    /// Gets the DAL configuration accessor.
    /// </summary>
    public IConfig Config { get; } = new ConfigImplementation();

    /// <summary>
    /// Gets the DAL courier repository.
    /// </summary>
    public ICourier Courier { get; } = new CourierImplementation();

    /// <summary>
    /// Gets the DAL delivery repository.
    /// </summary>
    public IDelivery Delivery { get; } = new DeliveryImplementation();

    /// <summary>
    /// Gets the DAL order repository.
    /// </summary>
    public IOrder Order { get; } = new OrderImplementation();

    /// <summary>
    /// Clears DAL data sources and resets configuration state.
    /// </summary>
    public void ResetDB()
    {
        Config.Reset();
        Order.DeleteAll();
        Delivery.DeleteAll();
        Courier.DeleteAll();
    }
}
