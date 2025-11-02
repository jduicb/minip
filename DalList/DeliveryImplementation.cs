namespace Dal;

using System;
using System.Collections.Generic;
using DalApi;
using DO;

public class DeliveryImplementation : IDelivery
{
    public void Create(Delivery item)
    {
        item.Id = Config.NextDeliveryId;
        DataSource.Deliveries.Add(item);
    }

    public Delivery? Read(int id) =>
        DataSource.Deliveries.Find(d => d.Id == id);

    public List<Delivery> ReadAll() =>
        new List<Delivery>(DataSource.Deliveries);

    public void Update(Delivery item)
    {
        int idx = DataSource.Deliveries.FindIndex(d => d.Id == item.Id);
        if (idx < 0)
            throw new Exception($"Delivery with ID={item.Id} not found");
        DataSource.Deliveries[idx] = item;
    }

    public void Delete(int id)
    {
        int removed = DataSource.Deliveries.RemoveAll(d => d.Id == id);
        if (removed == 0)
            throw new Exception($"Delivery with ID={id} not found");
    }

    public void DeleteAll() =>
        DataSource.Deliveries.Clear();

    int ICrud<Delivery>.Create(Delivery item)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? predicate = null)
    {
        throw new NotImplementedException();
    }
}
