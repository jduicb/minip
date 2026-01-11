namespace Dal;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using DalApi;
using DO;

/// <summary>
/// Provides DAL-only XML-based CRUD operations for couriers with no business validations.
/// </summary>
internal class CourierImplementation : ICourier
{
    private static readonly string FileName = Config.s_couriers_xml;

    // --- XML helpers ---
    private static IEnumerable<XElement> LoadItems()
    {
        var root = XMLTools.LoadListFromXMLElement(FileName);
        return root.Elements("Courier");
    }

    private static void SaveItems(IEnumerable<XElement> items)
    {
        var root = new XElement("Couriers", items);
        XMLTools.SaveListToXMLElement(root, FileName);
    }

    private static XElement Serialize(Courier c) =>
        new XElement("Courier",
            new XElement("Id", c.Id),
            new XElement("FullName", c.FullName ?? string.Empty),
            new XElement("PhoneNumber", c.PhoneNumber ?? string.Empty),
            new XElement("Email", c.Email ?? string.Empty),
            new XElement("Password", c.Password ?? string.Empty),
            new XElement("Active", c.Active),
            new XElement("MaxDistance", c.MaxDistance?.ToString(CultureInfo.InvariantCulture) ?? ""),
            new XElement("TypeOfVehicle", (int)c.TypeOfVehicle),
            new XElement("StartToWork", c.StartToWork.ToString("o", CultureInfo.InvariantCulture))
        );

    private static Courier Deserialize(XElement e) =>
        new Courier
        {
            Id = (int)e.Element("Id")!,
            FullName = (string?)e.Element("FullName") ?? string.Empty,
            PhoneNumber = (string?)e.Element("PhoneNumber") ?? string.Empty,
            Email = (string?)e.Element("Email") ?? string.Empty,
            Password = (string?)e.Element("Password") ?? string.Empty,
            Active = (bool?)e.Element("Active") ?? false,
            MaxDistance = string.IsNullOrWhiteSpace((string?)e.Element("MaxDistance"))
      ? null
                : (double.TryParse((string?)e.Element("MaxDistance"),
NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : null),
            TypeOfVehicle = (VehicleType)((int?)e.Element("TypeOfVehicle") ?? 0),
            StartToWork = DateTime.Parse((string?)e.Element("StartToWork") ?? DateTime.MinValue.ToString("o"),
 null, DateTimeStyles.RoundtripKind)
        };

    // --- CRUD ---

    [MethodImpl(MethodImplOptions.Synchronized)]
    public int Create(Courier item)
    {
        var items = LoadItems().ToList();
        if (items.Any(x => (int)x.Element("Id")! == item.Id))
            throw new DalAlreadyExistsException(item.Id, typeof(Courier));

        // Assign running ID from Config and persist it
        int newId = Config.NextCourierId;
        var entity = item with { Id = newId };

        items.Add(Serialize(entity));
        SaveItems(items);
        return newId;
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(int id)
    {
        var elem = LoadItems().FirstOrDefault(x => (int)x.Element("Id")! == id);
        return elem is null ? null : Deserialize(elem);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(Func<Courier, bool> filter)
    {
        return LoadItems().Select(Deserialize).FirstOrDefault(filter);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? predicate = null)
    {
        var seq = LoadItems().Select(Deserialize);
        return predicate is null ? seq.ToList() : seq.Where(predicate).ToList();
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Courier item)
    {
        var items = LoadItems().ToList();
        int idx = items.FindIndex(x => (int)x.Element("Id")! == item.Id);
        if (idx < 0) throw new DalDoesNotExistException(item.Id, typeof(Courier));

        items[idx] = Serialize(item);
        SaveItems(items);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        var items = LoadItems().ToList();
        int removed = items.RemoveAll(x => (int)x.Element("Id")! == id);
        if (removed == 0) throw new DalDoesNotExistException(id, typeof(Courier));
        SaveItems(items);
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll() => SaveItems(Array.Empty<XElement>());
}
