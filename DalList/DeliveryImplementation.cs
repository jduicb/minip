namespace Dal;
using DO;
using DalApi;
using System.Collections.Generic;

public class DeliveryImplementation : IDelivery
{
    public int Create(Delivery item)
    {
        if (item is null) throw new ArgumentNullException(nameof(item));
        var id = item.Id != 0 ? item.Id : Config.AllocateDeliveryId();
        if (DataSource.Deliveries.Any(d => d.Id == id))
            throw new InvalidOperationException($"Delivery with id {id} already exists.");

        item.Id = id;
        DataSource.Deliveries.Add(item);
        return id;
    }

    public Delivery? Read(int id) =>
        DataSource.Deliveries.FirstOrDefault(d => d.Id == id);

    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? predicate = null) =>
        predicate is null ? DataSource.Deliveries.ToList() : DataSource.Deliveries.Where(predicate).ToList();

    public void Update(Delivery item)
    {
        if (item is null) throw new ArgumentNullException(nameof(item));
        int idx = DataSource.Deliveries.FindIndex(d => d.Id == item.Id);
        if (idx < 0) throw new KeyNotFoundException($"Delivery {item.Id} not found.");
        DataSource.Deliveries[idx] = item;
    }

    public void Delete(int id)
    {
        int removed = DataSource.Deliveries.RemoveAll(d => d.Id == id);
        if (removed == 0) throw new KeyNotFoundException($"Delivery {id} not found.");
    }

    public void DeleteAll() => DataSource.Deliveries.Clear();

    public void Create(Delivery item)
    {
        item.Id = Config.NextDeliveryId;
        DataSource.Deliveries.Add(item);
    }

    IDelivery? IDelivery.Read(int id)
    {
        throw new NotImplementedException();
    }

    public List<IOrder> ReadAll()
    {
        throw new NotImplementedException();
    }

    public void Update(IOrder item)
    {
        throw new NotImplementedException();
    }

    public void Create(IDelivery item)
    {
        throw new NotImplementedException();
    }
}
