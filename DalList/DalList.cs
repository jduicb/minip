namespace Dal;
using DalApi;
using DO;

sealed public class DalList : IDal
{
    public IConfig Config { get; } = new ConfigImplementation();

    public ICrud<Courier> Courier { get; } = new CourierImplementation();

    public ICrud<Delivery> Delivery { get; } = new DeliveryImplementation();


    public ICrud<Order> Order { get; } = new OrderImplementation();

 

    public void ResetDB()
    {
        Config.Reset();
        Courier.DeleteAll();
        Delivery.DeleteAll();
        Order.DeleteAll();
    }

    

}

