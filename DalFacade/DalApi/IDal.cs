
namespace DalApi;

public interface IDal
{
    IConfig Config { get; }
    ICrud<DO.Courier> Courier { get; }
    ICrud<DO.Delivery> Delivery { get; }
    ICrud<DO.Order> Order { get; }
    

    void ResetDB();


}
