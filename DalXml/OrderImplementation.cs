namespace Dal;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using DalApi;
using DO;

internal class OrderImplementation : IOrder
{
    private static readonly string FileName = Config.s_orders_xml;

    private static IEnumerable<XElement> LoadItems()
    {
        var root = XMLTools.LoadListFromXMLElement(FileName);
        return root.Elements("Order");
    }

    private static void SaveItems(IEnumerable<XElement> items)
    {
        var root = new XElement("Orders", items);
        XMLTools.SaveListToXMLElement(root, FileName);
    }

    private static XElement Serialize(Order o) =>
        new XElement("Order",
            new XElement("Id", o.Id),
            new XElement("TypeOfOrder", (int)o.TypeOfOrder),
            new XElement("OrderDescription", o.OrderDescription ?? string.Empty),
            new XElement("OrderAddress", o.OrderAddress ?? string.Empty),
            new XElement("Latitude", o.Latitude?.ToString(CultureInfo.InvariantCulture) ?? ""),
            new XElement("Longitude", o.Longitude?.ToString(CultureInfo.InvariantCulture) ?? ""),
            new XElement("CustomerName", o.CustomerName ?? string.Empty),
            new XElement("CustomerPhone", o.CustomerPhone ?? string.Empty)
        );

    private static double? ParseNullableDouble(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : null;
    }

    private static Order Deserialize(XElement e) =>
        new Order
        {
            Id = (int)e.Element("Id")!,
            TypeOfOrder = (DeliveryType)((int?)e.Element("TypeOfOrder") ?? 0),
            OrderDescription = (string?)e.Element("OrderDescription") ?? string.Empty,
            OrderAddress = (string?)e.Element("OrderAddress") ?? string.Empty,
            Latitude = ParseNullableDouble((string?)e.Element("Latitude")),
            Longitude = ParseNullableDouble((string?)e.Element("Longitude")),
            CustomerName = (string?)e.Element("CustomerName") ?? string.Empty,
            CustomerPhone = (string?)e.Element("CustomerPhone") ?? string.Empty
        };

    // --- CRUD ---

    public int Create(Order item)
    {
        if (item is null) throw new DalInvalidArgumentException("Order instance cannot be null.");
        if (item.Id != 0) throw new DalInvalidArgumentException("Identifier must be left unset.");

        int newId = Config.NextOrderId;
        var entity = item with { Id = newId };

        var items = LoadItems().ToList();
        items.Add(Serialize(entity));
        SaveItems(items);
        return newId;
    }

    public Order? Read(int id)
    {
        var elem = LoadItems().FirstOrDefault(x => (int)x.Element("Id")! == id);
        return elem is null ? null : Deserialize(elem);
    }

    public Order? Read(Func<Order, bool> filter)
    {
        if (filter is null) throw new DalInvalidArgumentException("Filter cannot be null.");
        return LoadItems().Select(Deserialize).FirstOrDefault(filter);
    }

    public IEnumerable<Order> ReadAll(Func<Order, bool>? predicate = null)
    {
        var seq = LoadItems().Select(Deserialize);
        return predicate is null ? seq.ToList() : seq.Where(predicate).ToList();
    }

    public void Update(Order item)
    {
        if (item is null) throw new DalInvalidArgumentException("Order instance cannot be null.");

        var items = LoadItems().ToList();
        int idx = items.FindIndex(x => (int)x.Element("Id")! == item.Id);
        if (idx < 0) throw new DalDoesNotExistException(item.Id, typeof(Order));

        items[idx] = Serialize(item);
        SaveItems(items);
    }

    public void Delete(int id)
    {
        var items = LoadItems().ToList();
        int removed = items.RemoveAll(x => (int)x.Element("Id")! == id);
        if (removed == 0) throw new DalDoesNotExistException(id, typeof(Order));
        SaveItems(items);
    }

    public void DeleteAll() => SaveItems(Array.Empty<XElement>());
}
