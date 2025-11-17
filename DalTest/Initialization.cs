namespace DalTest;

using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

/// <summary>
/// Provides data initialization (seeding) for the DAL layer.
/// Stage 4 compliant: uses Factory.Get to obtain DAL instance, no parameters required.
/// </summary>
public static class Initialization
{
    private static IDal? s_dal;
    
    // Realistic addresses around Tel Aviv (company location)
    private static readonly (string Address, double Lat, double Lng)[] s_addresses = new[]
    {
        ("Dizengoff St 50, Tel Aviv", 32.0853, 34.7818),
        ("Rothschild Blvd 12, Tel Aviv", 32.0661, 34.7748),
        ("Allenby St 88, Tel Aviv", 32.0644, 34.7701),
        ("Ben Yehuda St 123, Tel Aviv", 32.0808, 34.7730),
        ("King George St 45, Tel Aviv", 32.0739, 34.7752),
        ("Rabin Square 1, Tel Aviv", 32.0808, 34.7806),
        ("Jaffa Port, Jaffa", 32.0543, 34.7516),
        ("Carmel Market 10, Tel Aviv", 32.0752, 34.7695),
        ("Neve Tzedek 7, Tel Aviv", 32.0591, 34.7623),
        ("Florentin 23, Tel Aviv", 32.0567, 34.7650),
        ("HaYarkon St 155, Tel Aviv", 32.0885, 34.7730),
        ("Ibn Gabirol St 71, Tel Aviv", 32.0833, 34.7814),
        ("Sheinkin St 42, Tel Aviv", 32.0684, 34.7730),
        ("Dizengoff Center, Tel Aviv", 32.0780, 34.7749),
        ("Tel Aviv Port, Tel Aviv", 32.1095, 34.7820),
        ("Sarona Market, Tel Aviv", 32.0722, 34.7874),
        ("Levinsky Market 5, Tel Aviv", 32.0602, 34.7676),
        ("Basel St 18, Tel Aviv", 32.0925, 34.7822),
        ("HaShalom Station, Tel Aviv", 32.0682, 34.7953),
        ("Azrieli Center, Tel Aviv", 32.0742, 34.7915)
    };

    /// <summary>
    /// Seeds the DAL with initial data.
    /// Stage 4: Obtains DAL instance via Factory.Get, uses default initialization values.
    /// </summary>
    public static void Do() // Stage 4 - no parameters
    {
        // Stage 4: Get DAL instance from Factory
        s_dal = Factory.Get;
        if (s_dal is null)
            throw new NullReferenceException("DAL object cannot be null!");

        IDal dal = s_dal;

        // Default initialization values (previously from InitOptions)
        bool resetFirst = true;
        int numCouriers = 10;
        int numOrders = 20;
        int numDeliveries = 15;
        int seed = 42;
        bool allowMultipleDeliveriesPerOrder = false;

        Console.WriteLine("=== DATA INITIALIZATION STARTED ===\n");

        // 1) Reset-first policy (Stage 2 compliant)
        bool hasData =
            dal.Courier.ReadAll().Any() ||
            dal.Order.ReadAll().Any() ||
            dal.Delivery.ReadAll().Any();

        if (resetFirst || hasData)
        {
            Console.WriteLine("Resetting database (clearing all data + config)...");
            dal.ResetDB();
            Console.WriteLine("Database reset complete.\n");
        }

        // 2) Single RNG for reproducibility
        var rng = new Random(seed);

        // 3) Seed Couriers
        Console.WriteLine($"Creating {numCouriers} couriers...");
        var courierIds = SeedCouriers(dal, numCouriers, rng);
        Console.WriteLine($"Created {courierIds.Count} couriers.\n");

        // 4) Seed Orders
        Console.WriteLine($"Creating {numOrders} orders...");
        var orderIds = SeedOrders(dal, numOrders, rng);
        Console.WriteLine($"Created {orderIds.Count} orders.\n");

        // 5) Seed Deliveries (with relation validation)
        Console.WriteLine($"Creating {numDeliveries} deliveries...");
        int deliveryCount = SeedDeliveries(dal, numDeliveries, orderIds, courierIds, rng, allowMultipleDeliveriesPerOrder);
        Console.WriteLine($"Created {deliveryCount} deliveries.\n");

        // 6) Print summary with integrity checks
        PrintInitializationSummary(dal);

        Console.WriteLine("\n=== DATA INITIALIZATION COMPLETED SUCCESSFULLY ===");
    }

    // -------------------------------------------------------------------------
    // SEED HELPERS (use only dal.*.Create() - no direct list access)
    // -------------------------------------------------------------------------

    private static List<int> SeedCouriers(IDal dal, int count, Random rng)
    {
        var ids = new List<int>();
        var vehicleTypes = Enum.GetValues<VehicleType>();
        DateTime baseTime = dal.Config.Clock;

        for (int i = 0; i < count; i++)
        {
            var courier = new Courier
            {
                // ID assigned by DAL
                FullName = $"Courier {i + 1}",
                PhoneNumber = $"050-{rng.Next(1000000, 9999999):D7}",
                Email = $"courier{i + 1}@deliveryco.com",
                Password = $"pass{i + 1}",
                Active = true,
                MaxDistance = 20 + rng.Next(0, 30), // 20-50 km
                TypeOfVehicle = vehicleTypes[i % vehicleTypes.Length], // Rotate through all 4 types
                StartToWork = baseTime.AddDays(-rng.Next(1, 365)) // Started 1-365 days ago
            };

            int id = dal.Courier.Create(courier);
            ids.Add(id);
        }

        return ids;
    }

    private static List<int> SeedOrders(IDal dal, int count, Random rng)
    {
        var ids = new List<int>();
        var deliveryTypes = Enum.GetValues<DeliveryType>();

        for (int i = 0; i < count; i++)
        {
            var addr = s_addresses[i % s_addresses.Length];

            var order = new Order
            {
                // ID assigned by DAL
                TypeOfOrder = deliveryTypes[rng.Next(deliveryTypes.Length)],
                OrderDescription = $"Package {i + 1}: {GeneratePackageDescription(rng)}",
                OrderAddress = addr.Address,
                Latitude = addr.Lat,
                Longitude = addr.Lng,
                CustomerName = $"Customer {i + 1}",
                CustomerPhone = $"052-{rng.Next(1000000, 9999999):D7}"
            };

            int id = dal.Order.Create(order);
            ids.Add(id);
        }

        return ids;
    }

    private static int SeedDeliveries(IDal dal, int count, List<int> orderIds, List<int> courierIds, Random rng, bool allowMultiplePerOrder)
    {
        if (orderIds.Count == 0 || courierIds.Count == 0)
        {
            Console.WriteLine("Warning: No orders or couriers available for deliveries.");
            return 0;
        }

        // Prevent creating more deliveries than possible with 1:1 mapping
        int maxDeliveries = allowMultiplePerOrder ? count : Math.Min(count, Math.Min(orderIds.Count, courierIds.Count));

        var usedOrderIds = new HashSet<int>();
        DateTime baseTime = dal.Config.Clock;
        int created = 0;

        for (int i = 0; i < maxDeliveries; i++)
        {
            // Pick order (avoid reuse if not allowed)
            int orderId;
            int attempts = 0;
            do
            {
                orderId = orderIds[rng.Next(orderIds.Count)];
                attempts++;
                if (attempts > 100) // Prevent infinite loop
                {
                    Console.WriteLine($"Warning: Could not find unique order after {attempts} attempts. Stopping delivery creation.");
                    return created;
                }
            } while (!allowMultiplePerOrder && usedOrderIds.Contains(orderId));

            usedOrderIds.Add(orderId);

            // Pick courier (round-robin to distribute load)
            int courierId = courierIds[i % courierIds.Count];

            // VALIDATE RELATIONS USING DAL (LINQ-based - Stage 2 compliant)
            var orderExists = dal.Order.Read(orderId) is not null;
            var courierExists = dal.Courier.Read(courierId) is not null;

            if (!orderExists)
                throw new DalDoesNotExistException(orderId, typeof(Order));
            if (!courierExists)
                throw new DalDoesNotExistException(courierId, typeof(Courier));

            // Calculate realistic distance using Haversine (simplified)
            var order = dal.Order.Read(orderId)!;
            double distance = CalculateDistance(order.Latitude ?? 0, order.Longitude ?? 0, rng);

            var delivery = new Delivery
            {
                // ID assigned by DAL
                OrderId = orderId,
                CourierId = courierId,
                TypeOfDelivery = order.TypeOfOrder,
                TimeStartOfDelivery = baseTime.AddHours(-rng.Next(1, 48)), // Started 1-48 hours ago
                Distance = distance,
                StatusOfTheEndDelivery = (DeliveryStatus)rng.Next(0, 3), // Created/Assigned/PickedUp (not yet Delivered)
                TimeEndOfDelivery = null // Not completed yet
            };

            dal.Delivery.Create(delivery);
            created++;
        }

        return created;
    }

    // -------------------------------------------------------------------------
    // HELPER UTILITIES
    // -------------------------------------------------------------------------

    private static string GeneratePackageDescription(Random rng)
    {
        string[] items = { "Electronics", "Clothing", "Books", "Food", "Furniture", "Documents", "Toys", "Cosmetics" };
        return items[rng.Next(items.Length)];
    }

    private static double CalculateDistance(double lat, double lng, Random rng)
    {
        // Simplified: assume Tel Aviv company HQ at (32.0853, 34.7818)
        const double companyLat = 32.0853;
        const double companyLng = 34.7818;

        // Rough Haversine formula (simplified for small distances)
        double dLat = Math.Abs(lat - companyLat);
        double dLng = Math.Abs(lng - companyLng);
        double distance = Math.Sqrt(dLat * dLat + dLng * dLng) * 111; // ~111 km per degree

        // Add some random variation (±20%)
        distance *= (0.8 + rng.NextDouble() * 0.4);

        return Math.Round(distance, 2);
    }

    private static void PrintInitializationSummary(IDal dal)
    {
        Console.WriteLine("=== INITIALIZATION SUMMARY ===\n");

        // Entity counts (using LINQ - Stage 2 compliant)
        int courierCount = dal.Courier.ReadAll().Count();
        int orderCount = dal.Order.ReadAll().Count();
        int deliveryCount = dal.Delivery.ReadAll().Count();

        Console.WriteLine($"Couriers:   {courierCount}");
        Console.WriteLine($"Orders:     {orderCount}");
        Console.WriteLine($"Deliveries: {deliveryCount}");

        // Integrity checks (LINQ-only validation - Stage 2 compliant)
        Console.WriteLine("\n--- Integrity Checks ---");

        // Check 1: All deliveries have valid order references
        bool allDeliveriesHaveValidOrders = dal.Delivery.ReadAll()
            .All(d => dal.Order.Read(d.OrderId) is not null);
        Console.WriteLine($"All deliveries reference valid orders: {allDeliveriesHaveValidOrders}");

        // Check 2: All deliveries have valid courier references
        bool allDeliveriesHaveValidCouriers = dal.Delivery.ReadAll()
            .All(d => dal.Courier.Read(d.CourierId) is not null);
        Console.WriteLine($"All deliveries reference valid couriers: {allDeliveriesHaveValidCouriers}");

        // Check 3: Count unique couriers assigned
        int uniqueCouriersAssigned = dal.Delivery.ReadAll()
            .Select(d => d.CourierId)
            .Distinct()
            .Count();
        Console.WriteLine($"Unique couriers with deliveries: {uniqueCouriersAssigned}");

        // Check 4: Count unique orders with deliveries
        int uniqueOrdersWithDeliveries = dal.Delivery.ReadAll()
            .Select(d => d.OrderId)
            .Distinct()
            .Count();
        Console.WriteLine($"Unique orders with deliveries: {uniqueOrdersWithDeliveries}");

        // Check 5: Active couriers percentage
        int activeCouriers = dal.Courier.ReadAll().Count(c => c.Active);
        double activePercentage = courierCount > 0 ? (activeCouriers * 100.0 / courierCount) : 0;
        Console.WriteLine($"Active couriers: {activeCouriers} ({activePercentage:F1}%)");
    }
}
