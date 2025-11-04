namespace DalTest;

using System;
using DalApi;
using DO;

public static class Initialization
{
    private static IDal? s_dal;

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
                Id = i,                                  // manual identifiers are allowed for couriers
                FullName = $"Courier {i}",
                PhoneNumber = $"050-0000{i:D3}",
                Email = $"courier{i}@mail.com",
                Password = $"pw{i}",
                Active = true,
                MaxDistance = 30,
                TypeOfVehicle = VehicleType.Car,
                StartToWork = baseTime.AddDays(-i)
            };

            s_dal!.Courier.Create(c);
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

            s_dal!.Order.Create(o);
        }
    }

    private static void CreateDeliveries()
    {
        DateTime baseTime = s_dal!.Config.Clock;

        for (int i = 1; i <= 5; i++)
        {
            var d = new Delivery
            {
                // the DAL assigns identifiers automatically
                OrderId = i,
                CourierId = i,
                TypeOfDelivery = DeliveryType.Regular,
                TimeStartOfDelivery = baseTime.AddHours(i),
                Distance = 10,
                StatusOfTheEndDelivery = DeliveryStatus.Created,
                TimeEndOfDelivery = null
            };

            s_dal!.Delivery.Create(d);
        }
    }
}
