namespace Dal;
using DalApi;
using System.Xml.Linq;
using System.Diagnostics;

/// <summary>
/// Provides a DAL-only XML-based implementation with no business validations.
/// Implemented as a thread-safe lazy-initialized singleton.
/// </summary>
internal sealed class DalXml : IDal
{
    /// <summary>
    /// Lazy-initialized singleton instance holder.
    /// Thread-safe by default - CLR ensures only one thread creates the instance.
    /// </summary>
    private static readonly Lazy<DalXml> s_lazyInstance =
        new Lazy<DalXml>(() => new DalXml());

    /// <summary>
    /// Gets the singleton instance of DalXml.
    /// Instance is created only on first access (lazy initialization).
    /// </summary>
    public static IDal Instance => s_lazyInstance.Value;

    /// <summary>
    /// Private constructor to prevent external instantiation.
    /// Called only once by Lazy<T> when Instance is first accessed.
    /// </summary>
    private DalXml()
    {
        // Load configuration once and reuse to avoid double IO and possible exceptions from repeated loads
        XElement? configRoot = null;
        try
        {
            configRoot = XMLTools.LoadListFromXMLElement("data-config.xml");
        }
        catch (Exception ex)
        {
            // Log and attempt to recover by creating a default config root
            Debug.WriteLine($"?? DalXml: Failed to load data-config.xml: {ex.Message}");
            try
            {
                configRoot = new XElement("Config");
                XMLTools.SaveListToXMLElement(configRoot, "data-config.xml");
            }
            catch (Exception inner)
            {
                Debug.WriteLine($"?? DalXml: Failed to create default data-config.xml: {inner.Message}");
                // swallow - we will try to continue and allow Config.Reset() if needed
            }
        }

        // Load other files once (these functions already create files if missing)
        _ = XMLTools.LoadListFromXMLElement(Dal.Config.s_couriers_xml);
        _ = XMLTools.LoadListFromXMLElement(Dal.Config.s_orders_xml);
        _ = XMLTools.LoadListFromXMLElement(Dal.Config.s_deliveries_xml);

        bool needSeed = configRoot?.Element("NextOrderId") == null;

        if (needSeed)
            Config.Reset();
    }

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

        Order.DeleteAll();
        Delivery.DeleteAll();
        Courier.DeleteAll();
        Config.Reset();
    }
}
