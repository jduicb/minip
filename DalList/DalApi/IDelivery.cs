

namespace DalApi;
using DalApi;
using DO;

public interface IDelivery
{
    void Create(IDelivery item);
    IDelivery? Read(int id);
    List<IDelivery> ReadAll();
    void Update(IDelivery item);
    void Delete(int id);
    void DeleteAll();
}