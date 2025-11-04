/*
 * File Name: DalList.cs
 * Project: dotNet5786_minip
 * Description: Implements the in-memory DAL facade providing access to CRUD services and configuration.
 * Author: Yossi Yossi
 * Creation Date: 03/11/2025
 */

namespace Dal;
using DalApi;
using DO;

/// <summary>
/// Provides an in-memory implementation of the data access layer.
/// </summary>
/// <remarks>
/// Responsible for exposing CRUD repositories and utility services backed by
/// in-memory collections for application use.
/// </remarks>
sealed public class DalList : IDal
{
    public IConfig Config { get; } = new ConfigImplementation();

    public ICrud<Courier> Courier { get; } = new CourierImplementation();

    public ICrud<Delivery> Delivery { get; } = new DeliveryImplementation();


    public ICrud<Order> Order { get; } = new OrderImplementation();

 

    /// <summary>
    /// Clears all data sources and resets configuration state.
    /// </summary>
    public void ResetDB()
    {
        Config.Reset();
        Courier.DeleteAll();
        Delivery.DeleteAll();
        Order.DeleteAll();
    }

    

}

