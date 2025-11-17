using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DalTest")]

namespace Dal;
using DalApi;
using DO;

/// <summary>
/// Provides a DAL-only in-memory implementation with no business validations.
/// Implemented as a thread-safe lazy-initialized singleton.
/// </summary>
internal sealed class DalList : IDal
{
    /// <summary>
    /// Lazy-initialized singleton instance holder.
    /// Thread-safe by default - CLR ensures only one thread creates the instance.
    /// </summary>
    private static readonly Lazy<DalList> s_lazyInstance =
        new Lazy<DalList>(() => new DalList());

    /// <summary>
    /// Gets the singleton instance of DalList.
    /// Instance is created only on first access (lazy initialization).
    /// </summary>
    public static IDal Instance => s_lazyInstance.Value;

    /// <summary>
    /// Private constructor to prevent external instantiation.
    /// Called only once by Lazy<T> when Instance is first accessed.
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
