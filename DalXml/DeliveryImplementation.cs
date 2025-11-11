namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

// Note: XmlSerializer is used for Deliveries to satisfy the requirement that most entities
// use XmlSerializer for CRUD operations (except at least one entity implemented via XElement).
using System.Xml.Serialization;

internal class DeliveryImplementation : IDelivery
{
    private static readonly string FileName = Config.s_deliveries_xml;
    private const string RootName = "Deliveries";

    /// <summary>
    /// Loads all deliveries from the XML file using XmlSerializer.
    /// </summary>
    private static List<Delivery> Load()
    {
        return XMLTools.LoadListFromXMLSerializer<Delivery>(FileName, RootName);
    }

    /// <summary>
    /// Saves all deliveries to the XML file using XmlSerializer.
    /// </summary>
    private static void Save(List<Delivery> items)
    {
        XMLTools.SaveListToXMLSerializer(items, FileName, RootName);
    }

    // --- CRUD ---

    public int Create(Delivery item)
    {
        if (item is null) throw new DalInvalidArgumentException("Delivery instance cannot be null.");
        if (item.Id != 0) throw new DalInvalidArgumentException("Identifier must be left unset.");

        var items = Load();
        int newId = Config.NextDeliveryId;
        var entity = item with { Id = newId };
        items.Add(entity);
        Save(items);
        return newId;
    }

    public Delivery? Read(int id)
    {
        if (id <= 0)
            throw new DalInvalidArgumentException("Identifier must be a positive integer.");

        var items = Load();
        return items.FirstOrDefault(d => d.Id == id);
    }

    public Delivery? Read(Func<Delivery, bool> filter)
    {
        if (filter is null) throw new DalInvalidArgumentException("Filter cannot be null.");
        var items = Load();
        return items.FirstOrDefault(filter);
    }

    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? predicate = null)
    {
        var items = Load();
        return predicate is null ? new List<Delivery>(items) : items.Where(predicate).ToList();
    }

    public void Update(Delivery item)
    {
        if (item is null) throw new DalInvalidArgumentException("Delivery instance cannot be null.");
        var items = Load();
        int idx = items.FindIndex(d => d.Id == item.Id);
        if (idx < 0) throw new DalDoesNotExistException(item.Id, typeof(Delivery));
        items[idx] = item;
        Save(items);
    }

    public void Delete(int id)
    {
        if (id <= 0)
            throw new DalInvalidArgumentException("Identifier must be a positive integer.");

        var items = Load();
        int removed = items.RemoveAll(d => d.Id == id);
        if (removed == 0) throw new DalDoesNotExistException(id, typeof(Delivery));
        Save(items);
    }

    public void DeleteAll()
    {
        Save(new List<Delivery>());
    }
}
