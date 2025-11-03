namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

internal class CourierImplementation : ICourier
{
    public int Create(Courier item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Courier instance cannot be null.");

        if (item.Id <= 0)
            throw new DalInvalidArgumentException("Courier ID must be positive");

        if (DataSource.Couriers.Any(c => c.Id == item.Id))
            throw new DalAlreadyExistsException($"Courier with ID {item.Id} already exists");

        DataSource.Couriers.Add(item);
        return item.Id;
    }

    public Courier? Read(int id) =>
        DataSource.Couriers.FirstOrDefault(c => c.Id == id);

    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? predicate = null) =>
        predicate == null
            ? DataSource.Couriers.ToList()
            : DataSource.Couriers.Where(predicate);

    public void Update(Courier item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Courier instance cannot be null.");

        var index = DataSource.Couriers.FindIndex(c => c.Id == item.Id);
        if (index < 0)
            throw new DalDoesNotExistException($"Courier with ID {item.Id} does not exist");

        DataSource.Couriers[index] = item;
    }

    public void Delete(int id)
    {
        int removed = DataSource.Couriers.RemoveAll(c => c.Id == id);
        if (removed == 0)
            throw new DalDoesNotExistException($"Courier with ID {id} does not exist");
    }

    public void DeleteAll() =>
        DataSource.Couriers.Clear();
}
