namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;

public class CourierImplementation : ICourier
{
    public void Create(Courier item)
    {
        if (DataSource.Couriers.Exists(c => c.Id == item.Id))
            throw new InvalidOperationException($"Courier with id {item.Id} already exists.");
        DataSource.Couriers.Add(item);
    }

    public Courier? Read(int id) =>
        DataSource.Couriers.Find(c => c.Id == id);

    public List<Courier> ReadAll() =>
        new List<Courier>(DataSource.Couriers);

    public void Update(Courier item)
    {
        int idx = DataSource.Couriers.FindIndex(c => c.Id == item.Id);
        if (idx < 0)
            throw new KeyNotFoundException($"Courier {item.Id} not found.");
        DataSource.Couriers[idx] = item; // לא מזיז מקום ברשימה
    }

    public void Delete(int id)
    {
        int removed = DataSource.Couriers.RemoveAll(c => c.Id == id);
        if (removed == 0)
            throw new KeyNotFoundException($"Courier {id} not found.");
    }

    public void DeleteAll() => DataSource.Couriers.Clear();
}
