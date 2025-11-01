

namespace DalApi;

using Do;

public interface IOrder
{
    void Create(IOrder item);
    IOrder? Read(int id);
    List<IOrder> ReadAll();
    void Update(IOrder item);
    void Delete(int id);
    void DeleteAll();
}
