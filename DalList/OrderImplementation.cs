namespace Dal;


using DalApi;
using DO;

public class OrderImplementation : IOrder
{
    public int Create(Order item)
    {
        if (item is null) throw new ArgumentNullException(nameof(item));
        var id = item.Id != 0 ? item.Id : Config.AllocateOrderId();
        if (DataSource.Orders.Any(o => o.Id == id))
            throw new InvalidOperationException($"Order with id {id} already exists.");

        item.Id = id;
        DataSource.Orders.Add(item);
        return id;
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
}
