namespace DalTest;

using System;
using Dal;
using DalApi;
using DO;

public static class Initialization
{
    private static IDelivery? s_deliveryDal;
    private static IOrder? s_orderDal;
    private static ICourier? s_courierDal;

    private static readonly Random s_rand = new();

    public static void Initialize()
    {
        s_deliveryDal = new DeliveryImplementation();
        s_orderDal = new OrderImplementation();
        s_courierDal = new CourierImplementation();

        CreateCouriers();
        CreateOrders();
        CreateDeliveries();
    }

    private static void CreateCouriers()
    {
        for (int i = 1; i <= 5; i++)
        {
            var c = new Courier
            {
                Id = i,
                FullName = $"Courier {i}",
                PhoneNumber = $"050-0000{i:D3}",
                Email = $"courier{i}@mail.com",
                Password = $"pw{i}",
                Active = true,
                MaxDistance = null,
                TypeOfVehicle = null,
                StartToWork = null
            };
            s_courierDal!.Create(c);
        }
    }

    private static void CreateOrders()
    {
        for (int i = 1; i <= 5; i++)
        {
            var o = new Order
            {
                Id = Config.NextOrderId,
                OrderType = OrderType.Regular,
                OrderDescription = null,
                OrderAddress = $"Street {i}",
                Latitude = 0,
                Longitude = 0,
                CustomerName = $"Customer {i}",
                CustomerPhone = $"052-0000{i:D3}"
            };
            s_orderDal!.Create(o);
        }
    }

    private static void CreateDeliveries()
    {
        for (int i = 1; i <= 5; i++)
        {
            var d = new Delivery
            {
                Id = Config.NextDeliveryId,
                OrderId = i,
                CourierId = i <= 5 ? i : 1,
                TypeOfDelivery = DeliveryType.Regular,
                TimeStartOfDelivery = Config.Clock,
                Distance = 0,
                StatusOfTheEndDelivery = DeliveryStatus.Created,
                TimeEndOfDelivery = null
            };
            s_deliveryDal!.Create(d);
        }
    }
}
