namespace Dal;
using DalApi;

/// <summary>
/// Provides a DAL-only XML-based implementation with no business validations.
/// </summary>
internal sealed class DalXml : IDal
{
    /// <summary>
    /// Gets the singleton instance of DalXml.
    /// </summary>
    public static IDal Instance { get; } = new DalXml();

    /// <summary>
    /// Private constructor to prevent external instantiation.
    /// </summary>
    private DalXml()
    {
        _ = XMLTools.LoadListFromXMLElement("data-config.xml");
        _ = XMLTools.LoadListFromXMLElement(Dal.Config.s_couriers_xml);
        _ = XMLTools.LoadListFromXMLElement(Dal.Config.s_orders_xml);
        _ = XMLTools.LoadListFromXMLElement(Dal.Config.s_deliveries_xml);

    
        bool needSeed =
         XMLTools.LoadListFromXMLElement("data-config.xml").Element("NextOrderId") == null;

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
