namespace Dal;

using DalApi;
using DO;
using System.Collections.Generic;

public class CourierImplementation : ICourier
{
    
        public void Create(ICourier item) => throw new NotImplementedException();
        public ICourier? Read(int id) => throw new NotImplementedException();
        public List<ICourier> ReadAll() => throw new NotImplementedException();
        public void Update(ICourier item) => throw new NotImplementedException();
        public void Delete(int id) => throw new NotImplementedException();
        public void DeleteAll() => throw new NotImplementedException();

    public void Create(Delivery item)
    {
        item.Id = Config.NextDeliveryId;
        DataSource.Deliveries.Add(item);
    }

    public int Create(Courier item)
    {
        throw new NotImplementedException();
    }

    Courier? ICrud<Courier>.Read(int id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? predicate = null)
    {
        throw new NotImplementedException();
    }

    public void Update(Courier item)
    {
        throw new NotImplementedException();
    }
}