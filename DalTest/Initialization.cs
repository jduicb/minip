namespace DalTest;

using System;
using System.Collections.Generic;
using DalApi;
using DO;

public static class Initialization
{
    private static IDal? s_dal;

    private static readonly List<int> s_courierIds = new();
    private static readonly List<int> s_orderIds = new();

    public static void Do(IDal dal)
    {
        s_dal = dal ?? throw new NullReferenceException("DAL object can not be null!");

        Console.WriteLine("Reset Configuration values and List values...");
        s_dal.ResetDB(); 

        CreateCouriers();
        CreateOrders();
        CreateDeliveries();
    }

    private static void CreateCouriers()
    {
        DateTime baseTime = s_dal!.Config.Clock;

        for (int i = 1; i <= 5; i++)
        {
            var c = new Courier
            {
                // ID will be assigned automatically by DAL
                FullName = $"Courier {i}",
                PhoneNumber = $"050-0000{i:D3}",
                Email = $"courier{i}@mail.com",
                Password = $"pw{i}",
                Active = true,
                MaxDistance = 30,
                TypeOfVehicle = VehicleType.Car,
                StartToWork = baseTime.AddDays(-i)
            };

            int id = s_dal!.Courier.Create(c); 
            s_courierIds.Add(id);
        }
    }

    private static void CreateOrders()
    {
        for (int i = 1; i <= 5; i++)
        {
            var o = new Order
            {
                // the DAL assigns identifiers automatically
                TypeOfOrder = DeliveryType.Regular,
                OrderDescription = $"Order {i}",
                OrderAddress = $"Street {i}",
                Latitude = 31.0,
                Longitude = 34.0,
                CustomerName = $"Customer {i}",
                CustomerPhone = $"052-0000{i:D3}"
            };

            int id = s_dal!.Order.Create(o);
            s_orderIds.Add(id);
        }
    }

    private static void CreateDeliveries()
    {
        DateTime baseTime = s_dal!.Config.Clock;

        int n = Math.Min(s_orderIds.Count, s_courierIds.Count);
        for (int i = 0; i < n; i++)
        {
            var d = new Delivery
            {
                // the DAL assigns Delivery.Id automatically
                OrderId = s_orderIds[i],
                CourierId = s_courierIds[i],
                TypeOfDelivery = DeliveryType.Regular,
                TimeStartOfDelivery = baseTime.AddHours(i + 1),
                Distance = 10,
                StatusOfTheEndDelivery = DeliveryStatus.Created,
                TimeEndOfDelivery = null
            };

            s_dal!.Delivery.Create(d);
        }
    }
}
