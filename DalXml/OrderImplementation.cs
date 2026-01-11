namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DalApi;
using DO;

/// <summary>
/// Provides DAL-only XML-based CRUD operations for orders with no business validations.
/// </summary>
internal class OrderImplementation : IOrder
{
    private static readonly string FileName = Config.s_orders_xml;

    /// <summary>
    /// Loads all orders from the XML file using XmlSerializer.
    /// </summary>
    private static List<Order> Load()
    {
        return XMLTools.LoadListFromXMLSerializer<Order>(FileName);
    }

    /// <summary>
    /// Saves all orders to the XML file using XmlSerializer.
    /// </summary>
    private static void Save(List<Order> items)
    {
        XMLTools.SaveListToXMLSerializer(items, FileName);
    }

    // --- CRUD ---

    [MethodImpl(MethodImplOptions.Synchronized)]
    public int Create(Order item)
    {
        var items = Load();
        int newId = Config.NextOrderId;
        var entity = item with { Id = newId };
        items.Add(entity);
        Save(items);
        return newId;
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(int id)
    {
        var items = Load();
        return items.FirstOrDefault(o => o.Id == id);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(Func<Order, bool> filter)
    {
        var items = Load();
        return items.FirstOrDefault(filter);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Order> ReadAll(Func<Order, bool>? predicate = null)
    {
        var items = Load();
        return predicate is null ? new List<Order>(items) : items.Where(predicate).ToList();
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Order item)
    {
        var items = Load();
        int idx = items.FindIndex(o => o.Id == item.Id);
        if (idx < 0) throw new DalDoesNotExistException(item.Id, typeof(Order));
        items[idx] = item;
        Save(items);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        var items = Load();
        int removed = items.RemoveAll(o => o.Id == id);
        if (removed == 0) throw new DalDoesNotExistException(id, typeof(Order));
        Save(items);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        Save(new List<Order>());
    }
}
