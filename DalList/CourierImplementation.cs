
namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Xml.Linq;

public class CourierImplementation : ICourier
{
    public int Create(Courier item)
    {
        if (DataSource.Couriers.Any(c => c.Id == item.Id))
            throw new InvalidOperationException($"Courier with id {item.Id} already exists.");

        DataSource.Couriers.Add(item);
        return item.Id;
    }

    public Courier? Read(int id) =>
        DataSource.Couriers.FirstOrDefault(c => c.Id == id);

    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? predicate = null) =>
        predicate is null ? DataSource.Couriers.ToList()
                          : DataSource.Couriers.Where(predicate).ToList();

    public void Update(Courier item)
    {
        int idx = DataSource.Couriers.FindIndex(c => c.Id == item.Id);
        if (idx < 0)
            throw new KeyNotFoundException($"Courier {item.Id} not found.");
        DataSource.Couriers[idx] = item;
    }

    public void Delete(int id)
    {
        int removed = DataSource.Couriers.RemoveAll(c => c.Id == id);
        if (removed == 0)
            throw new KeyNotFoundException($"Courier {id} not found.");
    }

    public void DeleteAll() => DataSource.Couriers.Clear();
}
