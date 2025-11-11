namespace Dal;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using DalApi;
using DO;

internal class DeliveryImplementation : IDelivery
{
    private static readonly string FileName = Config.s_deliveries_xml;

    private static IEnumerable<XElement> LoadItems()
    {
        var root = XMLTools.LoadListFromXMLElement(FileName);
        return root.Elements("Delivery");
    }

    private static void SaveItems(IEnumerable<XElement> items)
    {
        var root = new XElement("Deliveries", items);
        XMLTools.SaveListToXMLElement(root, FileName);
    }

    private static string Ts(DateTime dt) => dt.ToString("o", CultureInfo.InvariantCulture);
    private static string TsN(DateTime? dt) => dt.HasValue ? dt.Value.ToString("o", CultureInfo.InvariantCulture) : string.Empty;
    private static DateTime? ParseNullableDateTime(string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : DateTime.Parse(s, null, DateTimeStyles.RoundtripKind);

    private static XElement Serialize(Delivery d) =>
        new XElement("Delivery",
            new XElement("Id", d.Id),
            new XElement("OrderId", d.OrderId),
            new XElement("CourierId", d.CourierId),
            new XElement("TypeOfDelivery", (int)d.TypeOfDelivery),
            new XElement("TimeStartOfDelivery", Ts(d.TimeStartOfDelivery)),
            new XElement("Distance", d.Distance?.ToString(CultureInfo.InvariantCulture) ?? ""),
            new XElement("StatusOfTheEndDelivery", (int)d.StatusOfTheEndDelivery),
            new XElement("TimeEndOfDelivery", TsN(d.TimeEndOfDelivery))
        );

    private static Delivery Deserialize(XElement e) =>
        new Delivery
        {
            Id = (int)e.Element("Id")!,
            OrderId = (int?)e.Element("OrderId") ?? 0,
            CourierId = (int?)e.Element("CourierId") ?? 0,
            TypeOfDelivery = (DeliveryType)((int?)e.Element("TypeOfDelivery") ?? 0),
            TimeStartOfDelivery = DateTime.Parse((string?)e.Element("TimeStartOfDelivery") ?? DateTime.MinValue.ToString("o"),
                                                 null, DateTimeStyles.RoundtripKind),
            Distance = double.TryParse((string?)e.Element("Distance"),
                                       NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : null,
            StatusOfTheEndDelivery = (DeliveryStatus)((int?)e.Element("StatusOfTheEndDelivery") ?? 0),
            TimeEndOfDelivery = ParseNullableDateTime((string?)e.Element("TimeEndOfDelivery"))
        };

    // --- CRUD ---

    public int Create(Delivery item)
    {
        if (item is null) throw new DalInvalidArgumentException("Delivery instance cannot be null.");
        if (item.Id != 0) throw new DalInvalidArgumentException("Identifier must be left unset.");

        int newId = Config.NextDeliveryId;
        var entity = item with { Id = newId };

        var items = LoadItems().ToList();
        items.Add(Serialize(entity));
        SaveItems(items);
        return newId;
    }

    public Delivery? Read(int id)
    {
        var elem = LoadItems().FirstOrDefault(x => (int)x.Element("Id")! == id);
        return elem is null ? null : Deserialize(elem);
    }

    public Delivery? Read(Func<Delivery, bool> filter)
    {
        if (filter is null) throw new DalInvalidArgumentException("Filter cannot be null.");
        return LoadItems().Select(Deserialize).FirstOrDefault(filter);
    }

    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? predicate = null)
    {
        var seq = LoadItems().Select(Deserialize);
        return predicate is null ? seq.ToList() : seq.Where(predicate).ToList();
    }

    public void Update(Delivery item)
    {
        if (item is null) throw new DalInvalidArgumentException("Delivery instance cannot be null.");

        var items = LoadItems().ToList();
        int idx = items.FindIndex(x => (int)x.Element("Id")! == item.Id);
        if (idx < 0) throw new DalDoesNotExistException(item.Id, typeof(Delivery));

        items[idx] = Serialize(item);
        SaveItems(items);
    }

    public void Delete(int id)
    {
        var items = LoadItems().ToList();
        int removed = items.RemoveAll(x => (int)x.Element("Id")! == id);
        if (removed == 0) throw new DalDoesNotExistException(id, typeof(Delivery));
        SaveItems(items);
    }

    public void DeleteAll() => SaveItems(Array.Empty<XElement>());
}
