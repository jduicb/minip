namespace Dal;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

internal class DeliveryImplementation : IDelivery
{
    public int Create(Delivery item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Delivery instance cannot be null.");

        if (item.Id != 0)
            throw new DalAlreadyExistsException($"Delivery with ID {item.Id} already assigned");

        item.Id = Config.NextDeliveryId;
        DataSource.Deliveries.Add(item);
        return item.Id;
    }

    public Delivery? Read(int id) =>
        DataSource.Deliveries.FirstOrDefault(d => d.Id == id);

    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? predicate = null) =>
        predicate == null
            ? DataSource.Deliveries.ToList()
            : DataSource.Deliveries.Where(predicate);

    public void Update(Delivery item)
    {
        if (item is null)
            throw new DalInvalidArgumentException("Delivery instance cannot be null.");

        var index = DataSource.Deliveries.FindIndex(d => d.Id == item.Id);
        if (index < 0)
            throw new DalDoesNotExistException($"Delivery with ID {item.Id} does not exist");

        DataSource.Deliveries[index] = item;
    }

    public void Delete(int id)
    {
        int removed = DataSource.Deliveries.RemoveAll(d => d.Id == id);
        if (removed == 0)
            throw new DalDoesNotExistException($"Delivery with ID {id} does not exist");
    }

    public void DeleteAll() =>
        DataSource.Deliveries.Clear();
}
