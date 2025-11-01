

namespace DalApi;
using DO;
public interface ICourier
{
    void Create(ICourier item);
    ICourier? Read(int id);
    List<ICourier> ReadAll();
    void Update(ICourier item);
    void Delete(int id);
    void DeleteAll();
}
