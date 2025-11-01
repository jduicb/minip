
namespace DalApi;
using DalApi;
using DO;
public interface ICourier{
    void Create(Iorder item);
    ICourier? Read(int id);
List<ICourier> ReadAll();
void Update(ICourier item);
void Delete(int id);
void DeleteAll();
}
