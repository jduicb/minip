namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DalApi;
using DO;
using System.Xml.Serialization;

/// <summary>
/// Provides DAL-only XML-based CRUD operations for deliveries with no business validations.
/// </summary>
internal class DeliveryImplementation : IDelivery
{
    private static readonly string FileName = Config.s_deliveries_xml;

    /// <summary>
    /// Loads all deliveries from the XML file using XmlSerializer.
    /// </summary>
    private static List<Delivery> Load()
    {
        return XMLTools.LoadListFromXMLSerializer<Delivery>(FileName);
    }

    /// <summary>
    /// Saves all deliveries to the XML file using XmlSerializer.
    /// </summary>
    private static void Save(List<Delivery> items)
    {
        XMLTools.SaveListToXMLSerializer(items, FileName);
    }

    // --- CRUD ---

    [MethodImpl(MethodImplOptions.Synchronized)]
    public int Create(Delivery item)
    {
        var items = Load();
        int newId = Config.NextDeliveryId;
        var entity = item with { Id = newId };
        items.Add(entity);
        Save(items);
        return newId;
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Delivery? Read(int id)
    {
        var items = Load();
        return items.FirstOrDefault(d => d.Id == id);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Delivery? Read(Func<Delivery, bool> filter)
    {
        var items = Load();
        return items.FirstOrDefault(filter);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? predicate = null)
    {
        var items = Load();
        return predicate is null ? new List<Delivery>(items) : items.Where(predicate).ToList();
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Delivery item)
    {
        var items = Load();
        int idx = items.FindIndex(d => d.Id == item.Id);
        if (idx < 0) throw new DalDoesNotExistException(item.Id, typeof(Delivery));
        items[idx] = item;
        Save(items);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        var items = Load();
        int removed = items.RemoveAll(d => d.Id == id);
        if (removed == 0) throw new DalDoesNotExistException(id, typeof(Delivery));
        Save(items);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        Save(new List<Delivery>());
    }
}
