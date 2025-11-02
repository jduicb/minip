namespace Dal;


using DalApi;
using DO;
using System.Collections.Generic;

public class OrderImplementation : IOrder
{
    public void Create(Delivery item)
    {
        item.Id = Config.NextDeliveryId;
        DataSource.Deliveries.Add(item);
    }

    public Order? Read(int id) =>
        DataSource.Orders.FirstOrDefault(o => o.Id == id);

    public IEnumerable<Order> ReadAll(Func<Order, bool>? predicate = null) =>
        predicate is null ? DataSource.Orders.ToList() : DataSource.Orders.Where(predicate).ToList();

    public void Update(Order item)
    {
        if (item is null) throw new ArgumentNullException(nameof(item));
        int idx = DataSource.Orders.FindIndex(o => o.Id == item.Id);
        if (idx < 0) throw new KeyNotFoundException($"Order {item.Id} not found.");
        DataSource.Orders[idx] = item;
    }

    public void Delete(int id)
    {
        int removed = DataSource.Orders.RemoveAll(o => o.Id == id);
        if (removed == 0) throw new KeyNotFoundException($"Order {id} not found.");
    }

    public void DeleteAll() => DataSource.Orders.Clear();

    public void Create(IOrder item)
    {
        throw new NotImplementedException();
    }

    IOrder? IOrder.Read(int id)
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

    public int Create(Order item)
    {
        throw new NotImplementedException();
    }
}
