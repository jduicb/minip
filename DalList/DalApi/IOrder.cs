
namespace DalApi;
using DalApi;
using DO;
public interface Iorder
{
    void Create(Iorder item);
    Iorder? Read(int id);
    List<Iorder> ReadAll();
    void Update(Iorder item);
    void Delete(int id);
    void DeleteAll();
}
