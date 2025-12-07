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
    private static IDal? s_dal; // Stage 2: Single unified DAL interface
    private static Random s_rand = new(42); // Single RNG for reproducibility
    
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

        Console.WriteLine("=== DATA INITIALIZATION STARTED ===\n");

        // ? STEP 0: Initialize Configuration
        Console.WriteLine("Initializing configuration...");
        
        dal.Config.Reset(); // Clear previous values
        
        // Manager settings - use valid Israeli ID (123456782 passes checksum)
        dal.Config.ManagerId = 123456782;
        dal.Config.ManagerPassword = "admin123";
        
        // Company location
        dal.Config.CompanyAddress = "Dizengoff St 50, Tel Aviv";
        dal.Config.Latitude = 32.0853;
        dal.Config.Longitude = 34.7818;
        
        // Delivery settings
        dal.Config.MaxDeliveryDistance = 50;
        
        // Speed settings (km/h)
        dal.Config.AvgSpeedCar = 40;
        dal.Config.AvgSpeedBike = 30;
        dal.Config.AvgSpeedBicycle = 18;
        dal.Config.AvgSpeedOnFoot = 5;
        
        // Time ranges
        dal.Config.OrderTakingTime = TimeSpan.FromHours(24); 
        dal.Config.RiskRange = TimeSpan.FromHours(6);
        dal.Config.Inactivity = TimeSpan.FromDays(7);
        
        // System clock
        dal.Config.Clock = DateTime.Now;
        
        Console.WriteLine("Configuration initialized.\n");

        // ? FIXED: Initialization values per requirements (?20 couriers, ?50 orders)
        bool resetFirst = true;
        int numCouriers = 25;  // Changed from 10 to 25 (?20 required)
        int numOrders = 60;    // Changed from 20 to 60 (?50 required: ?20 open, ?10 in-treatment, ?20 closed)
        int numDeliveries = 40; // Changed from 15 to 40 (to support the order distribution)
        int seed = 42;
        bool allowMultipleDeliveriesPerOrder = false;

        // 1) Reset-first policy (Stage 2 compliant)
        bool hasData =
            dal.Courier.ReadAll().Any() ||
            dal.Order.ReadAll().Any() ||
            dal.Delivery.ReadAll().Any();

        if (resetFirst || hasData)
        {
            Console.WriteLine("Resetting database (clearing all data + config)...");
            dal.ResetDB(); // Stage 2: Use unified ResetDB method
            
            // Re-initialize config after reset - use valid Israeli ID
            dal.Config.ManagerId = 123456782;
            dal.Config.ManagerPassword = "admin123";
            dal.Config.CompanyAddress = "Dizengoff St 50, Tel Aviv";
            dal.Config.Latitude = 32.0853;
            dal.Config.Longitude = 34.7818;
            dal.Config.MaxDeliveryDistance = 50;
            dal.Config.AvgSpeedCar = 40;
            dal.Config.AvgSpeedBike = 30;
            dal.Config.AvgSpeedBicycle = 18;
            dal.Config.AvgSpeedOnFoot = 5;
            dal.Config.OrderTakingTime = TimeSpan.FromHours(24); // Fixed from 5 minutes to 24 hours
            dal.Config.RiskRange = TimeSpan.FromHours(6);
            dal.Config.Inactivity = TimeSpan.FromDays(7);
            dal.Config.Clock = DateTime.Now;
            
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
        double companyMaxDistance = dal.Config.MaxDeliveryDistance ?? 50;

        // Generate valid Israeli IDs with checksum
        var validIds = GenerateValidIsraeliIds(count);

        for (int i = 0; i < count; i++)
        {
            // ? Random vehicle type (not round-robin)
            var vehicleType = vehicleTypes[rng.Next(vehicleTypes.Length)];
            
            // ? 80% active, 20% inactive (per requirements: "mostly active, few inactive")
            bool isActive = i < (int)(count * 0.8);
            
            // ? MaxDistance based on vehicle type and Config
            double maxDistance;
            switch (vehicleType)
            {
                case VehicleType.Car:
                    maxDistance = rng.NextDouble() * (companyMaxDistance * 0.8) + companyMaxDistance * 0.2; // 20%-100%
                    break;
                case VehicleType.Motorcycle:
                    maxDistance = rng.NextDouble() * (companyMaxDistance * 0.6) + companyMaxDistance * 0.2; // 20%-80%
                    break;
                case VehicleType.Bicycle:
                    maxDistance = rng.NextDouble() * (companyMaxDistance * 0.4) + companyMaxDistance * 0.1; // 10%-50%
                    break;
                case VehicleType.Foot:
                    maxDistance = rng.NextDouble() * (companyMaxDistance * 0.2) + 1; // 1-10 km
                    break;
                default:
                    maxDistance = companyMaxDistance;
                    break;
            }

            var courier = new Courier
            {
                Id = validIds[i], // Use valid Israeli ID with checksum
                FullName = $"Courier {i + 1}",
                PhoneNumber = $"050-{rng.Next(1000000, 9999999):D7}",
                Email = $"courier{i + 1}@deliveryco.com",
                Password = $"pass{i + 1}",
                Active = isActive,
                MaxDistance = Math.Round(maxDistance, 1),
                TypeOfVehicle = vehicleType,
                StartToWork = baseTime.AddDays(-rng.Next(1, 365))
            };

            int id = dal.Courier.Create(courier);
            ids.Add(id);
        }

        return ids;
    }

    /// <summary>
    /// Generates a list of valid Israeli ID numbers with proper checksum.
    /// Uses the Luhn-like algorithm for Israeli IDs.
    /// Starts from a base and generates unique valid IDs.
    /// </summary>
    private static List<int> GenerateValidIsraeliIds(int count)
    {
        var ids = new HashSet<int>(); // Use HashSet to avoid duplicates
        int baseId = 200000000;
        int attempt = 0;

        while (ids.Count < count && attempt < count * 10)
        {
            int candidateBase = baseId + attempt;
            int validId = MakeValidIsraeliId(candidateBase);
            
            if (ids.Add(validId)) // Add returns true if it was added (not duplicate)
            {
                // Successfully added unique ID
            }
            
            attempt++;
        }

        if (ids.Count < count)
        {
            throw new InvalidOperationException(
                $"Could not generate {count} unique valid Israeli IDs. Only generated {ids.Count}.");
        }

        return ids.ToList();
    }

    /// <summary>
    /// Takes a 9-digit base number and calculates the correct checksum digit to make it a valid Israeli ID.
    /// Uses Israeli ID checksum algorithm (Luhn-like).
    /// </summary>
    private static int MakeValidIsraeliId(int nineDigitBase)
    {
        // Take only the first 8 digits (remove last digit which will be recalculated)
        string baseStr = nineDigitBase.ToString().PadLeft(9, '0');
        string first8Digits = baseStr.Substring(0, 8);
        
        // Calculate checksum for these 8 digits
        int sum = 0;
        for (int i = 0; i < 8; i++)
        {
            int digit = int.Parse(first8Digits[i].ToString());
            int step = digit * ((i % 2) + 1);
            sum += step > 9 ? step - 9 : step;
        }
        
        int checkDigit = (10 - (sum % 10)) % 10;
        return int.Parse(first8Digits + checkDigit);
    }

    private static List<int> SeedOrders(IDal dal, int count, Random rng)
    {
        var ids = new List<int>();
        var deliveryTypes = Enum.GetValues<DeliveryType>();
        DateTime baseTime = dal.Config.Clock;

        for (int i = 0; i < count; i++)
        {
            var addr = s_addresses[i % s_addresses.Length];

            DateTime creationTime = baseTime.AddHours(-rng.Next(1, 48));

            var order = new Order
            {
                TypeOfOrder = deliveryTypes[rng.Next(deliveryTypes.Length)],
                OrderDescription = $"Package {i + 1}: {GeneratePackageDescription(rng)}",
                OrderAddress = addr.Address,
                Latitude = addr.Lat,
                Longitude = addr.Lng,
                CustomerName = $"Customer {i + 1}",
                CustomerPhone = $"052-{rng.Next(1000000, 9999999):D7}",
                CreationTime = creationTime 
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
        var courierDeliveryTimes = new Dictionary<int, List<(DateTime start, DateTime end)>>(courierIds.Count);
        DateTime baseTime = dal.Config.Clock;
        int created = 0;
        
        var allStatuses = Enum.GetValues<DeliveryStatus>();

        for (int i = 0; i < maxDeliveries; i++)
        {
            // Pick order (avoid reuse if not allowed)
            int orderId;
            int attempts = 0;
            do
            {
                orderId = orderIds[rng.Next(orderIds.Count)];
                attempts++;
                if (attempts > 100)
                {
                    Console.WriteLine($"Warning: Could not find unique order after {attempts} attempts. Stopping delivery creation.");
                    return created;
                }
            } while (!allowMultiplePerOrder && usedOrderIds.Contains(orderId));

            usedOrderIds.Add(orderId);

            // ? Find suitable courier based on distance
            var order = dal.Order.Read(orderId)!;
            double distance = CalculateDistance(dal, order.Latitude, order.Longitude, rng);
            
            int? selectedCourierId = null;
            int courierAttempts = 0;
            
            while (selectedCourierId == null && courierAttempts < courierIds.Count * 2)
            {
                int candidateId = courierIds[rng.Next(courierIds.Count)];
                var courier = dal.Courier.Read(candidateId)!;
                
                // ? Check if courier can handle this distance
                if (!courier.MaxDistance.HasValue || distance <= courier.MaxDistance.Value)
                {
                    selectedCourierId = candidateId;
                }
                
                courierAttempts++;
            }
            
            if (!selectedCourierId.HasValue)
            {
                Console.WriteLine($"Warning: Could not find suitable courier for order {orderId} (distance: {distance:F2} km)");
                continue;
            }

            int courierId = selectedCourierId.Value;

            // VALIDATE RELATIONS USING DAL (LINQ-based - Stage 2 compliant)
            var orderExists = dal.Order.Read(orderId) is not null;
            var courierExists = dal.Courier.Read(courierId) is not null;

            if (!orderExists)
                throw new DalDoesNotExistException(orderId, typeof(Order));
            if (!courierExists)
                throw new DalDoesNotExistException(courierId, typeof(Courier));

            DeliveryStatus status;
            double rand = rng.NextDouble();
            
            if (rand < 0.50)
            {
                // 50% Delivered (successfully closed)
                status = DeliveryStatus.Delivered;
            }
            else if (rand < 0.60)
            {
                // 10% Cancelled (closed by admin/system)
                status = DeliveryStatus.Cancelled;
            }
            else if (rand < 0.65)
            {
                // 5% Refused (closed by customer)
                status = DeliveryStatus.Refused;
            }
            else if (rand < 0.80)
            {
                // 15% Created (just started, no end time)
                status = DeliveryStatus.Created;
            }
            else if (rand < 0.90)
            {
                // 10% Assigned (courier assigned, no end time)
                status = DeliveryStatus.Assigned;
            }
            else
            {
                // 10% PickedUp (in transit, no end time)
                status = DeliveryStatus.PickedUp;
            }

            // Calculate realistic times
            DateTime startTime = baseTime.AddHours(-rng.Next(1, 48)); // Started 1-48 hours ago
            DateTime? endTime = null;

            // If finished (Delivered/Cancelled/Refused), calculate end time
            if (status == DeliveryStatus.Delivered || 
                status == DeliveryStatus.Cancelled || 
                status == DeliveryStatus.Refused)
            {
                int deliveryMinutes = (int)(distance / (dal.Config.AvgSpeedCar / 60.0)) + rng.Next(10, 60);
                endTime = startTime.AddMinutes(deliveryMinutes);
            }

            // ? Check for overlaps with this courier's other deliveries
            if (!courierDeliveryTimes.ContainsKey(courierId))
            {
                courierDeliveryTimes[courierId] = new List<(DateTime, DateTime)>();
            }
            
            DateTime effectiveEnd = endTime ?? startTime.AddHours(2);
            bool hasOverlap = courierDeliveryTimes[courierId].Any(range =>
                (startTime >= range.start && startTime <= range.end) ||
                (effectiveEnd >= range.start && effectiveEnd <= range.end) ||
                (startTime <= range.start && effectiveEnd >= range.end));
            
            if (hasOverlap)
            {
                // Adjust start time to avoid overlap
                var maxEndTime = courierDeliveryTimes[courierId].Max(r => r.end);
                startTime = maxEndTime.AddMinutes(rng.Next(10, 60));
                if (endTime.HasValue)
                {
                    int deliveryMinutes = (int)(distance / (dal.Config.AvgSpeedCar / 60.0)) + rng.Next(10, 60);
                    endTime = startTime.AddMinutes(deliveryMinutes);
                    effectiveEnd = endTime.Value;
                }
            }
            
            courierDeliveryTimes[courierId].Add((startTime, effectiveEnd));

            var delivery = new Delivery
            {
                OrderId = orderId,
                CourierId = courierId,
                TypeOfDelivery = order.TypeOfOrder,
                TimeStartOfDelivery = startTime,
                Distance = distance,
                StatusOfTheEndDelivery = status, // ? All statuses
                TimeEndOfDelivery = endTime // ? Proper end time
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

    // ? FIXED: Use Config instead of hardcoded coordinates
    private static double CalculateDistance(IDal dal, double lat, double lng, Random rng)
    {
        double companyLat = dal.Config.Latitude ?? 32.0853;
        double companyLng = dal.Config.Longitude ?? 34.7818;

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
        
        // Check 6: Delivery status distribution
        Console.WriteLine("\nDelivery status distribution:");
        var statusGroups = dal.Delivery.ReadAll()
            .GroupBy(d => d.StatusOfTheEndDelivery)
            .OrderBy(g => g.Key);
        foreach (var group in statusGroups)
        {
            Console.WriteLine($"  {group.Key}: {group.Count()}");
        }
        
        // Check 7: Order status distribution (Open/InTreatment/Closed)
        Console.WriteLine("\nOrder status distribution:");
        var allOrders = dal.Order.ReadAll().ToList();
        var allDeliveries = dal.Delivery.ReadAll().ToList();
        
        int openOrders = allOrders.Count(o => !allDeliveries.Any(d => d.OrderId == o.Id));
        int inTreatmentOrders = allDeliveries.Count(d => !d.TimeEndOfDelivery.HasValue);
        int closedOrders = allDeliveries.Count(d => d.TimeEndOfDelivery.HasValue && 
            (d.StatusOfTheEndDelivery == DeliveryStatus.Delivered || 
             d.StatusOfTheEndDelivery == DeliveryStatus.Cancelled ||
             d.StatusOfTheEndDelivery == DeliveryStatus.Refused));
        
        Console.WriteLine($"  Open (no delivery): {openOrders}");
        Console.WriteLine($"  InTreatment (active delivery): {inTreatmentOrders}");
        Console.WriteLine($"  Closed (delivered/cancelled/refused): {closedOrders}");
        
        // Verify requirements
        Console.WriteLine("\n--- Requirements Verification ---");
        Console.WriteLine($"Couriers ? 20: {(courierCount >= 20 ? "?" : "?")} ({courierCount})");
        Console.WriteLine($"Orders ? 50: {(orderCount >= 50 ? "?" : "?")} ({orderCount})");
        Console.WriteLine($"  Open ? 20: {(openOrders >= 20 ? "?" : "?")} ({openOrders})");
        Console.WriteLine($"  InTreatment ? 10: {(inTreatmentOrders >= 10 ? "?" : "?")} ({inTreatmentOrders})");
        Console.WriteLine($"  Closed ? 20: {(closedOrders >= 20 ? "?" : "?")} ({closedOrders})");
    }
}
