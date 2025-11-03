namespace DalTest;

using System;
using Dal;
using DalApi;
using DO;

/// <summary>
/// Seeds the data layer with initial entities for testing scenarios.
/// </summary>
public static class Initialization
{
    private static IDelivery s_deliveryDal;
    private static IOrder s_orderDal;
    private static ICourier s_courierDal;

    /// <summary>
    /// Initializes the DAL implementations with seeded couriers, orders, and deliveries.
    /// </summary>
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
                Id = i,                                  // לשליחים אפשר ידני
                FullName = $"Courier {i}",
                PhoneNumber = $"050-0000{i:D3}",
                Email = $"courier{i}@mail.com",
                Password = $"pw{i}",
                Active = true,
                MaxDistance = 30,                        // לא null
                TypeOfVehicle = VehicleType.Car,         // לא null
                StartToWork = DateTime.Now.AddDays(-i)   // לא null
            };

            s_courierDal.Create(c);
        }
    }

    private static void CreateOrders()
    {
        for (int i = 1; i <= 5; i++)
        {
            var o = new Order
            {
                // Id לא צריך – ה-DAL יקצה
                TypeOfOrder = DeliveryType.Regular,         // השם הנכון של המאפיין
                OrderDescription = $"Order {i}",
                OrderAddress = $"Street {i}",
                Latitude = 31.0,
                Longitude = 34.0,
                CustomerName = $"Customer {i}",
                CustomerPhone = $"052-0000{i:D3}"
            };

            s_orderDal.Create(o);
        }
    }

    private static void CreateDeliveries()
    {
        for (int i = 1; i <= 5; i++)
        {
            var d = new Delivery
            {
                // Id לא צריך – ה-DAL יקצה
                OrderId = i,                             // כי יצרנו 5 הזמנות
                CourierId = i,                           // כי יצרנו 5 שליחים
                TypeOfDelivery = DeliveryType.Regular,
                TimeStartOfDelivery = DateTime.Now,
                Distance = 10,
                StatusOfTheEndDelivery = DeliveryStatus.Created,
                TimeEndOfDelivery = null
            };

            s_deliveryDal.Create(d);
        }
    }
}
