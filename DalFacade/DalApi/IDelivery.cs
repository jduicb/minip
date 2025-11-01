

namespace DalApi;

using Do;

public interface IDelivery
{
    void Create(IDelivery item);
    IDelivery? Read(int id);
    List<IOrder> ReadAll();
    void Update(IOrder item);
    void Delete(int id);
    void DeleteAll();
}
