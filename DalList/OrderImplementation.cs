namespace Dal;
using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

internal class OrderImplementation : IOrder
{
    public int Create(Order item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Order instance cannot be null.");

        if (item.Id != 0)
            throw new DalAlreadyExistsException($"Order with ID {item.Id} already assigned");

        item.Id = Config.NextOrderId; // לא NextDeliveryId!
        DataSource.Orders.Add(item);
        return item.Id;
    }

    public Order? Read(int id) =>
        DataSource.Orders.FirstOrDefault(o => o.Id == id);

    public IEnumerable<Order> ReadAll(Func<Order, bool>? predicate = null) =>
        predicate is null
            ? DataSource.Orders.ToList()
            : DataSource.Orders.Where(predicate).ToList();

    public void Update(Order item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Order instance cannot be null.");

        int idx = DataSource.Orders.FindIndex(o => o.Id == item.Id);
        if (idx < 0)
            throw new DalDoesNotExistException($"Order with ID {item.Id} does not exist");

        DataSource.Orders[idx] = item;
    }

    public void Delete(int id)
    {
        int removed = DataSource.Orders.RemoveAll(o => o.Id == id);
        if (removed == 0)
            throw new DalDoesNotExistException($"Order with ID {id} does not exist");
    }

    public void DeleteAll() => DataSource.Orders.Clear();
}
