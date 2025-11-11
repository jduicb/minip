namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

internal class OrderImplementation : IOrder
{
    private static readonly string FileName = Config.s_orders_xml;
    private const string RootName = "Orders";

    /// <summary>
    /// Loads all orders from the XML file using XmlSerializer.
    /// </summary>
    private static List<Order> Load()
    {
        return XMLTools.LoadListFromXMLSerializer<Order>(FileName, RootName);
    }

    /// <summary>
    /// Saves all orders to the XML file using XmlSerializer.
    /// </summary>
    private static void Save(List<Order> items)
    {
        XMLTools.SaveListToXMLSerializer(items, FileName, RootName);
    }

    // --- CRUD ---

    public int Create(Order item)
    {
        if (item is null) throw new DalInvalidArgumentException("Order instance cannot be null.");
        if (item.Id != 0) throw new DalInvalidArgumentException("Identifier must be left unset.");

        var items = Load();
        int newId = Config.NextOrderId;
        var entity = item with { Id = newId };
        items.Add(entity);
        Save(items);
        return newId;
    }

    public Order? Read(int id)
    {
        if (id <= 0)
            throw new DalInvalidArgumentException("Identifier must be a positive integer.");

        var items = Load();
        return items.FirstOrDefault(o => o.Id == id);
    }

    public Order? Read(Func<Order, bool> filter)
    {
        if (filter is null) throw new DalInvalidArgumentException("Filter cannot be null.");
        var items = Load();
        return items.FirstOrDefault(filter);
    }

    public IEnumerable<Order> ReadAll(Func<Order, bool>? predicate = null)
    {
        var items = Load();
        return predicate is null ? new List<Order>(items) : items.Where(predicate).ToList();
    }

    public void Update(Order item)
    {
        if (item is null) throw new DalInvalidArgumentException("Order instance cannot be null.");
        var items = Load();
        int idx = items.FindIndex(o => o.Id == item.Id);
        if (idx < 0) throw new DalDoesNotExistException(item.Id, typeof(Order));
        items[idx] = item;
        Save(items);
    }

    public void Delete(int id)
    {
        if (id <= 0)
            throw new DalInvalidArgumentException("Identifier must be a positive integer.");

        var items = Load();
        int removed = items.RemoveAll(o => o.Id == id);
        if (removed == 0) throw new DalDoesNotExistException(id, typeof(Order));
        Save(items);
    }

    public void DeleteAll()
    {
        Save(new List<Order>());
    }
}
