using BO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Linq;

namespace Helpers;

/// <summary>
/// Internal BL manager for all application's configuration variables and clock logic policies.
/// </summary>
internal static class AdminManager
{
    private static readonly DalApi.IDal s_dal = DalApi.Factory.Get;
    // Thread-safe lock object for configuration updates
    private static readonly object s_configLock = new object();
    /// <summary>
    /// Checks if the requester ID matches the admin ID from configuration.
    /// </summary>
    /// <param name="requesterId">ID to verify.</param>
    /// <returns>
    /// True if requester is admin; otherwise, false.
    /// </returns>
    internal static bool IsAdmin(int requesterId)
    {
        return requesterId == s_dal.Config.ManagerId;
    }

    /// <summary>
    /// Verifies that the requester is an admin, throws exception if not.
    /// </summary>
    /// <param name="requesterId">ID to verify.</param>
    /// <exception cref="BO.BlAuthorizationException">
    /// Thrown when input is invalid.
    /// </exception>
    internal static void VerifyAdmin(int requesterId)
    {
        if (!IsAdmin(requesterId))
            throw new BO.BlAuthorizationException($"User {requesterId} is not authorized to perform this operation. Admin privileges required.");
    }

    /// <summary>
    /// Property for providing current application's clock value for any BL class that may need it.
    /// Thread-safe: Uses lock to prevent race conditions (Stage 4 implementation, critical for Stage 7).
    /// Note: For consistent calculations within a single operation, prefer getting config.Clock once
    /// and passing it as a parameter rather than calling this property multiple times.
    /// </summary>
    internal static DateTime Now
    {
        get
        {
            lock (s_configLock)
            {
                return s_dal.Config.Clock;
            }
        }
    }

    /// <summary>
    /// Event for config update observers (Stage 5 - UI updates).
    /// </summary>
    internal static event Action? ConfigUpdatedObservers;

    /// <summary>
    /// Event for clock update observers (Stage 5 - UI updates).
    /// </summary>
    internal static event Action? ClockUpdatedObservers;

    /// <summary>
    /// Method to update application's clock from any BL class as may be required.
    /// Thread-safe via lock mechanism.
    /// </summary>
    /// <param name="newClock">Updated clock value.</param>
    /// <exception cref="BlInvalidArgumentException">
    /// Thrown when input is invalid.
    /// </exception>
    internal static void UpdateClock(DateTime newClock)
    {
        DateTime oldClock;

        lock (s_configLock)
        {
            oldClock = s_dal.Config.Clock;

            if (newClock < oldClock)
            {
                throw new BlInvalidArgumentException(
                    $"Clock cannot go backwards. Current: {oldClock:yyyy-MM-dd HH:mm:ss}, " +
                    $"Attempted: {newClock:yyyy-MM-dd HH:mm:ss}");
            }

            var maxAllowedTime = oldClock.AddYears(100);
            if (newClock > maxAllowedTime)
            {
                throw new BlInvalidArgumentException(
                    $"Clock cannot advance more than 100 years. Current: {oldClock:yyyy-MM-dd HH:mm:ss}, " +
                    $"Attempted: {newClock:yyyy-MM-dd HH:mm:ss}");
            }

            var oneYearFromNow = oldClock.AddYears(1);
            if (newClock > oneYearFromNow)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"⚠️ Warning: Clock advanced by more than 1 year. " +
                    $"From: {oldClock:yyyy-MM-dd HH:mm:ss}, To: {newClock:yyyy-MM-dd HH:mm:ss}");
            }
            s_dal.Config.Clock = newClock;
        }

        // Stage 7 - Periodic updates (called directly, no Task.Run wrapper)
        // Fire-and-forget: launch async tasks without awaiting
        OrderManager.PeriodicOrdersUpdate(oldClock, newClock);
        // _ = Task.Run(() => CourierManager.UpdateCourierActivity()); // Removed per changes

        ClockUpdatedObservers?.Invoke();
    }

    /// <summary>
    /// Method for providing current configuration variables values for any BL class that may need it.
    /// Thread-safe via lock mechanism to prevent race conditions during Stage 7 simulator integration.
    /// </summary>
    /// <returns>
    /// The current configuration values.
    /// </returns>
    internal static BO.Config GetConfig()
    {
        lock (s_configLock)
        {
            return new BO.Config()
            {
                Clock = s_dal.Config.Clock,
                ManagerId = s_dal.Config.ManagerId,
                ManagerPassword = s_dal.Config.ManagerPassword,
                CompanyAddress = s_dal.Config.CompanyAddress,
                Latitude = s_dal.Config.Latitude,
                Longitude = s_dal.Config.Longitude,
                MaxDeliveryDistance = s_dal.Config.MaxDeliveryDistance,
                AvgSpeedCar = s_dal.Config.AvgSpeedCar,
                AvgSpeedBike = s_dal.Config.AvgSpeedBike,
                AvgSpeedBicycle = s_dal.Config.AvgSpeedBicycle,
                AvgSpeedOnFoot = s_dal.Config.AvgSpeedOnFoot,
                OrderTakingTime = s_dal.Config.OrderTakingTime,
                RiskRange = s_dal.Config.RiskRange,
                Inactivity = s_dal.Config.Inactivity
            };
        }
    }

    /// <summary>
    /// Method for setting current configuration variables values for any BL class that may need it.
    /// Thread-safe via lock mechanism to prevent race conditions during Stage 7 simulator integration.
    /// </summary>
    /// <param name="configuration">Configuration to apply.</param>
    internal static void SetConfig(BO.Config configuration)
    {
        ThrowOnSimulatorIsRunning();
        ValidateConfiguration(configuration);

        bool configChanged = false;

        lock (s_configLock)
        {
            if (s_dal.Config.Clock != configuration.Clock)
            {
                s_dal.Config.Clock = configuration.Clock;
                configChanged = true;
            }

            if (s_dal.Config.ManagerId != configuration.ManagerId)
            {
                s_dal.Config.ManagerId = configuration.ManagerId;
                configChanged = true;
            }

            if (s_dal.Config.ManagerPassword != configuration.ManagerPassword)
            {
                s_dal.Config.ManagerPassword = configuration.ManagerPassword;
                configChanged = true;
            }

            if (s_dal.Config.CompanyAddress != configuration.CompanyAddress)
            {
                if (!string.IsNullOrWhiteSpace(configuration.CompanyAddress))
                {
                    // Geocode synchronously BEFORE updating address to ensure coordinates match
                    try
                    {
                        var (lat, lon) = Tools.GetCoordinatesAsync(configuration.CompanyAddress).GetAwaiter().GetResult();

                        // Validate that coordinates are plausibly inside Israel
                        static bool InIsrael(double latD, double lonD) =>
                            latD >= 29.0 && latD <= 34.5 && lonD >= 34.0 && lonD <= 36.5;

                        if (!InIsrael(lat, lon))
                            throw new BlInvalidArgumentException("CompanyAddress seems invalid (not in Israel).");

                        configuration.Latitude = lat;
                        configuration.Longitude = lon;
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"⚠️ Geocoding failed for '{configuration.CompanyAddress}': {ex.Message}");
                        // If geocoding fails, throw to avoid updating to bad address
                        throw MapToBlInvalidAddress(ex);
                    }
                }

                s_dal.Config.CompanyAddress = configuration.CompanyAddress;
                configChanged = true;
            }

            if (s_dal.Config.Latitude != configuration.Latitude)
            {
                s_dal.Config.Latitude = configuration.Latitude;
                configChanged = true;
            }

            if (s_dal.Config.Longitude != configuration.Longitude)
            {
                s_dal.Config.Longitude = configuration.Longitude;
                configChanged = true;
            }

            if (s_dal.Config.MaxDeliveryDistance != configuration.MaxDeliveryDistance)
            {
                s_dal.Config.MaxDeliveryDistance = configuration.MaxDeliveryDistance;
                configChanged = true;
            }

            if (s_dal.Config.AvgSpeedCar != configuration.AvgSpeedCar)
            {
                s_dal.Config.AvgSpeedCar = configuration.AvgSpeedCar;
                configChanged = true;
            }

            if (s_dal.Config.AvgSpeedBike != configuration.AvgSpeedBike)
            {
                s_dal.Config.AvgSpeedBike = configuration.AvgSpeedBike;
                configChanged = true;
            }

            if (s_dal.Config.AvgSpeedBicycle != configuration.AvgSpeedBicycle)
            {
                s_dal.Config.AvgSpeedBicycle = configuration.AvgSpeedBicycle;
                configChanged = true;
            }

            if (s_dal.Config.AvgSpeedOnFoot != configuration.AvgSpeedOnFoot)
            {
                s_dal.Config.AvgSpeedOnFoot = configuration.AvgSpeedOnFoot;
                configChanged = true;
            }

            if (s_dal.Config.OrderTakingTime != configuration.OrderTakingTime)
            {
                s_dal.Config.OrderTakingTime = configuration.OrderTakingTime;
                configChanged = true;
            }

            if (s_dal.Config.RiskRange != configuration.RiskRange)
            {
                s_dal.Config.RiskRange = configuration.RiskRange;
                configChanged = true;
            }

            if (s_dal.Config.Inactivity != configuration.Inactivity)
            {
                s_dal.Config.Inactivity = configuration.Inactivity;
                configChanged = true;
            }
        }
        // Calling all the observers of configuration update (outside lock to prevent deadlocks)
        if (configChanged)
            ConfigUpdatedObservers?.Invoke();
    }

    /// <summary>
    /// Validates configuration values according to business logic constraints.
    /// </summary>
    /// <param name="configuration">Configuration to validate.</param>
    /// <exception cref="BlInvalidArgumentException">
    /// Thrown when input is invalid.
    /// </exception>
    private static void ValidateConfiguration(BO.Config configuration)
    {
        if (configuration == null)
            throw new BlInvalidArgumentException("Configuration cannot be null.");
        if (configuration.MaxDeliveryDistance is not null && configuration.MaxDeliveryDistance <= 0)
            throw new BlInvalidArgumentException(
                $"MaxDeliveryDistance must be positive. Got: {configuration.MaxDeliveryDistance}");
        // Validate vehicle speeds (all must be positive)
        EnsurePositiveSpeed(configuration.AvgSpeedCar, nameof(configuration.AvgSpeedCar));
        EnsurePositiveSpeed(configuration.AvgSpeedBike, nameof(configuration.AvgSpeedBike));
        EnsurePositiveSpeed(configuration.AvgSpeedBicycle, nameof(configuration.AvgSpeedBicycle));
        EnsurePositiveSpeed(configuration.AvgSpeedOnFoot, nameof(configuration.AvgSpeedOnFoot));
        // Validate time spans (must be non-negative)
        EnsureNonNegativeTimeSpan(configuration.OrderTakingTime, nameof(configuration.OrderTakingTime));
        EnsureNonNegativeTimeSpan(configuration.RiskRange, nameof(configuration.RiskRange));
        EnsureNonNegativeTimeSpan(configuration.Inactivity, nameof(configuration.Inactivity));

        // Validate coordinates (if set, must be in valid ranges)
        if (configuration.Latitude is not null &&
            (configuration.Latitude < -90 || configuration.Latitude > 90))
            throw new BlInvalidArgumentException(
                $"Latitude must be between -90 and 90. Got: {configuration.Latitude}");

        if (configuration.Longitude is not null &&
            (configuration.Longitude < -180 || configuration.Longitude > 180))
            throw new BlInvalidArgumentException(
                $"Longitude must be between -180 and 180. Got: {configuration.Longitude}");

        // Validate manager password (if manager is set, password cannot be empty)
        if (configuration.ManagerId != 0 && string.IsNullOrWhiteSpace(configuration.ManagerPassword))
            throw new BlInvalidArgumentException(
                "Manager password cannot be empty when a manager is defined.");

        // Validate clock (must be a valid DateTime)
        if (configuration.Clock < DateTime.MinValue.AddYears(1) ||
            configuration.Clock > DateTime.MaxValue.AddYears(-1))
            throw new BlInvalidArgumentException(
                $"Clock must be a valid DateTime value. Got: {configuration.Clock}");
    }

    /// <summary>
    /// Helper method to ensure speed values are positive.
    /// </summary>
    /// <param name="speed">Speed value.</param>
    /// <param name="propertyName">Property name.</param>
    /// <exception cref="BlInvalidArgumentException">
    /// Thrown when input is invalid.
    /// </exception>
    private static void EnsurePositiveSpeed(double speed, string propertyName)
    {
        if (speed <= 0)
            throw new BlInvalidArgumentException(
                $"{propertyName} must be positive. Got: {speed}");
    }

    /// <summary>
    /// Helper method to ensure TimeSpan values are non-negative.
    /// </summary>
    /// <param name="value">Time span value.</param>
    /// <param name="propertyName">Property name.</param>
    /// <exception cref="BlInvalidArgumentException">
    /// Thrown when input is invalid.
    /// </exception>
    private static void EnsureNonNegativeTimeSpan(TimeSpan value, string propertyName)
    {
        if (value < TimeSpan.Zero)
            throw new BlInvalidArgumentException(
                $"{propertyName} cannot be negative. Got: {value}");
    }

    /// <summary>
    /// Resets the database to empty state.
    /// </summary>
    internal static void ResetDB()
    {
        ThrowOnSimulatorIsRunning();
        lock (BlMutex)
        {
            s_dal.ResetDB();
        }

        // Update clock and notify outside DAL lock to prevent deadlocks
        UpdateClock(Now);
        ConfigUpdatedObservers?.Invoke();

        // Notify UI observers that lists changed (NO lock - prevent deadlocks with UI callbacks)
        CourierManager.Observers.NotifyListUpdated();
        OrderManager.Observers.NotifyListUpdated();
        DeliveryManager.Observers.NotifyListUpdated();
    }

    /// <summary>
    /// Initializes the database with sample data (e.g., couriers, orders) for testing purposes.
    /// Thread-safe via lock mechanism.
    /// </summary>
    internal static void InitializeDB()
    {
        ThrowOnSimulatorIsRunning();
        lock (BlMutex)
        {
            DalTest.Initialization.Do();
        }

        UpdateClock(Now);
        ConfigUpdatedObservers?.Invoke();

        // Notify UI observers that lists changed (NO lock - prevent deadlocks with UI callbacks)
        CourierManager.Observers.NotifyListUpdated();
        OrderManager.Observers.NotifyListUpdated();
        DeliveryManager.Observers.NotifyListUpdated();
    }

    #region Stage 7 base

    /// <summary>
    /// Mutex to use from BL methods to get mutual exclusion while the simulator is running.
    /// </summary>
    internal static readonly object BlMutex = new();

    /// <summary>
    /// The thread of the simulator.
    /// </summary>
    private static volatile Thread? s_thread;

    /// <summary>
    /// The interval for clock updating in minutes (default value is 1, will be set on Start()).
    /// </summary>
    private static int s_interval = 1;

    /// <summary>
    /// The flag that signs whether simulator is running.
    /// </summary>
    private static volatile bool s_stop = false;


    /// <summary>
    /// Shared random instance for simulator (thread-safe in .NET 6+).
    /// </summary>
    private static readonly Random s_rand = Random.Shared;

    // Stage 7 - async mutexes (no waiting)
    private static readonly AsyncMutex s_simulationMutex = new();

    /// <summary>
    /// Event for simulator state changes (Stage 7 - UI updates).
    /// </summary>
    internal static event Action? SimulatorStateChanged;

    /// <summary>
    /// Gets whether the simulator is currently running.
    /// Used by UI to disable admin operations during simulation.
    /// </summary>
    internal static bool IsSimulatorRunning => s_thread is not null;

    /// <summary>
    /// Throws a temporary-availability exception if the simulator is running.
    /// Can be called from BL operations that must not run in parallel with the simulator.
    /// </summary>
    /// <exception cref="BO.BlTemporaryNotAvailableException">
    /// Thrown when input is invalid.
    /// </exception>
    public static void ThrowOnSimulatorIsRunning()
    {
        if (s_thread is not null)
            throw new BO.BlTemporaryNotAvailableException("Cannot perform the operation since Simulator is running");
    }

    /// <summary>
    /// Helper method to notify observers about updated couriers and orders.
    /// Called outside locks to prevent deadlocks.
    /// </summary>
    /// <param name="couriersToNotify">Courier ids to notify.</param>
    /// <param name="ordersToNotify">Order ids to notify.</param>
    private static void NotifyObservers(List<int> couriersToNotify, List<int> ordersToNotify)
    {
        foreach (var id in couriersToNotify)
            CourierManager.Observers.NotifyItemUpdated(id);

        foreach (var id in ordersToNotify)
            OrderManager.Observers.NotifyItemUpdated(id);

        // Notify list observers if any items in either list were updated
        if (couriersToNotify.Any() || ordersToNotify.Any())
        {
            CourierManager.Observers.NotifyListUpdated();
            OrderManager.Observers.NotifyListUpdated();
        }
    }

    /// <summary>
    /// Starts the simulator thread with the specified clock update interval.
    /// </summary>
    /// <param name="interval">Clock update interval in minutes.</param>
    /// <exception cref="InvalidOperationException">
    /// Thrown when input is invalid.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when input is invalid.
    /// </exception>
    internal static void Start(int interval)
    {
        if (s_thread is not null)
            throw new InvalidOperationException("Simulator is already running");

        if (interval <= 0)
            throw new ArgumentException("Interval must be positive", nameof(interval));

        s_interval = interval;
        s_stop = false;
        
        s_thread = new Thread(clockRunner) { Name = "SimulatorThread" };
        
        s_thread.Start();
        SimulatorStateChanged?.Invoke();
    }

    /// <summary>
    /// Stops the simulator thread gracefully.
    /// </summary>
    internal static void Stop()
    {
        if (s_thread is null)
            return;

        s_stop = true;
        s_thread.Interrupt();
        s_thread = null;

        SimulatorStateChanged?.Invoke();
    }

    /// <summary>
    /// The simulator worker method, periodically advancing the logical clock
    /// and running any required simulation logic from Stage 7.
    /// Runs synchronously on the simulator thread.
    /// </summary>
    private static void clockRunner()
    {
        while (!s_stop)
        {
            UpdateClock(Now.AddMinutes(s_interval));

            _ = SimulateDeliveryAssignments();

            try
            {
                Thread.Sleep(1000);
            }
            catch (ThreadInterruptedException) { }
        }
    }

    /// <summary>
    /// Simulates automatic delivery assignments (Stage 7).
    /// Attempts to automatically assign open orders to available couriers.
    /// Also handles busy couriers - finishing or cancelling their active deliveries.
    /// Additionally simulates system operations: creating new orders, updating courier status, etc.
    /// This implementation performs network calls (distance calculation) outside locks.
    /// </summary>
    internal static async System.Threading.Tasks.Task SimulateDeliveryAssignments()
    {
        if (s_simulationMutex.CheckAndSetInProgress())
            return;

        try
        {
            try
            {
             
                var cfg = GetConfig();

                // Stage 7 - System Operations Simulation (CREATE entities)
                if (s_rand.NextDouble() < 0.05)
                {
                    await SimulateNewOrderCreation();
                }

                List<DO.Courier> couriers;
                List<DO.Delivery> deliveries;
                List<DO.Order> orders;
                DateTime currentClock;
                double avgSpeedCar, avgSpeedBike, avgSpeedBicycle, avgSpeedOnFoot;

                lock (BlMutex)
                {
                    couriers = s_dal.Courier.ReadAll(c => c.Active).ToList();
                    deliveries = s_dal.Delivery.ReadAll().ToList();
                    orders = s_dal.Order.ReadAll().ToList();
                    currentClock = s_dal.Config.Clock;
                    avgSpeedCar = s_dal.Config.AvgSpeedCar;
                    avgSpeedBike = s_dal.Config.AvgSpeedBike;
                    avgSpeedBicycle = s_dal.Config.AvgSpeedBicycle;
                    avgSpeedOnFoot = s_dal.Config.AvgSpeedOnFoot;
                }

                var couriersToNotify = new List<int>();
                var ordersToNotify = new List<int>();
                var deliveriesToFinish = new List<(int deliveryId, BO.DeliveryFinishType finishType)>();

                // 2) Handle busy couriers (those with active deliveries)
                var busyCouriers = couriers
                    .Where(c => deliveries.Any(d => d.CourierId == c.Id && !d.TimeEndOfDelivery.HasValue))
                    .ToList();

                foreach (var courier in busyCouriers)
                {
                    var activeDelivery = deliveries.FirstOrDefault(d => d.CourierId == courier.Id && !d.TimeEndOfDelivery.HasValue);
                    if (activeDelivery == null) continue;

                    // Calculate if enough time has passed for delivery
                    bool enoughTimePassed = false;
                    if (activeDelivery.Distance.HasValue && activeDelivery.Distance.Value > 0)
                    {
                        // Get average speed based on courier's vehicle type (using pre-read config)
                        double avgSpeed = (BO.DeliveryType)courier.TypeOfVehicle switch
                        {
                            BO.DeliveryType.Car => avgSpeedCar,
                            BO.DeliveryType.Motorcycle => avgSpeedBike,
                            BO.DeliveryType.Bicycle => avgSpeedBicycle,
                            BO.DeliveryType.Foot => avgSpeedOnFoot,
                            _ => avgSpeedCar
                        };

                        // Calculate expected delivery time: Distance / Speed (in hours) + random factor (0-20%)
                        double baseHours = activeDelivery.Distance.Value / avgSpeed;
                        double randomFactor = 1.0 + (s_rand.NextDouble() * 0.2); // 100%-120% of base time
                        double expectedHours = baseHours * randomFactor;

                        var expectedTime = activeDelivery.TimeStartOfDelivery.AddHours(expectedHours);
                        enoughTimePassed = currentClock >= expectedTime;
                    }
                    else
                    {
                        // If no distance info, assume 30 minutes minimum
                        enoughTimePassed = (currentClock - activeDelivery.TimeStartOfDelivery).TotalMinutes >= 30;
                    }

                    if (enoughTimePassed)
                    {
                        // Enough time passed - finish delivery (80% success, 20% failure)
                        var finishType = s_rand.NextDouble() < 0.8
                            ? BO.DeliveryFinishType.Supplied
                            : BO.DeliveryFinishType.CustomerNotFound;

                        deliveriesToFinish.Add((activeDelivery.Id, finishType));
                        couriersToNotify.Add(courier.Id);
                        ordersToNotify.Add(activeDelivery.OrderId);
                    }
                    else
                    {
                        // Not enough time passed - cancel with 10% probability
                        if (s_rand.NextDouble() < 0.10)
                        {
                            deliveriesToFinish.Add((activeDelivery.Id, BO.DeliveryFinishType.Cancelled));
                            couriersToNotify.Add(courier.Id);
                            ordersToNotify.Add(activeDelivery.OrderId);
                        }
                    }
                }

                // Execute all finish/cancel operations
                foreach (var (deliveryId, finishType) in deliveriesToFinish)
                {
                    try
                    {
                        OrderManager.FinishDelivery(deliveryId, finishType);

                        Debug.WriteLine(
                            finishType == BO.DeliveryFinishType.Cancelled
                                ? $"🔴 Simulator: Cancelled delivery #{deliveryId}"
                                : $"✅ Simulator: Finished delivery #{deliveryId} - {finishType}");
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(
                            $"⚠️ Simulator: Failed to finish/cancel delivery #{deliveryId}: {ex.Message}");
                    }
                }

                // 3) Find couriers without active deliveries (work on in-memory lists)
                lock (BlMutex)
                {
                    deliveries = s_dal.Delivery.ReadAll().ToList();
                    orders = s_dal.Order.ReadAll().ToList(); // reload orders as well
                }

                var availableCouriers = couriers
                    .Where(c => !deliveries.Any(d => d.CourierId == c.Id && !d.TimeEndOfDelivery.HasValue))
                    .ToList();

                if (!availableCouriers.Any())
                {
                    // Notify observers and return if no available couriers
                    NotifyObservers(couriersToNotify, ordersToNotify);
                    return;
                }

                // 4) Try to assign each available courier one order (with 20% probability)
                foreach (var courier in availableCouriers)
                {
                    // Probability check: only 20% chance to attempt assignment
                    if (s_rand.NextDouble() > 0.20)
                        continue;

                    // Build available orders from DAL snapshot (no network calls here)
                    var ordersList = orders
                        .Where(o =>
                        {
                            var ordDeliveries = deliveries.Where(d => d.OrderId == o.Id).ToList();
                            return OrderManager.CalculateOrderStatus(ordDeliveries) == BO.OrderStatus.Open;
                        })
                        .Select(o => new { Order = o, Address = o.OrderAddress })
                        .ToList();

                    if (!ordersList.Any())
                        continue;

                    // Try up to 5 random orders to find a suitable match
                    const int maxAttempts = 5;
                    DO.Order? selectedOrder = null;

                    for (int attempt = 0; attempt < maxAttempts && ordersList.Any(); attempt++)
                    {
                        var item = ordersList[s_rand.Next(ordersList.Count)];
                        var order = item.Order;

                        // Check if order is still available (wasn't just assigned)
                        List<DO.Delivery> latestDeliveries;
                        lock (BlMutex)
                        {
                            latestDeliveries = s_dal.Delivery.ReadAll(d => d.OrderId == order.Id).ToList();
                        }

                        var status = OrderManager.CalculateOrderStatus(latestDeliveries);
                        bool stillAvailable = (status == BO.OrderStatus.Open);

                        if (!stillAvailable)
                        {
                            ordersList.Remove(item);
                            continue;
                        }

                        // Compute distance asynchronously OUTSIDE lock
                        double? distance = null;
                        try
                        {
                            // Skip orders without coordinates to avoid geocoding/routing surprises
                            bool badCoords =
                                order.Latitude == 0 || order.Longitude == 0 ||
                                order.Latitude < -90 || order.Latitude > 90 ||
                                order.Longitude < -180 || order.Longitude > 180;

                            if (badCoords)
                            {
                                ordersList.Remove(item);
                                continue;
                            }

                            // Prefer air distance using stored coordinates (fast, deterministic)
                            if (cfg.Latitude.HasValue && cfg.Longitude.HasValue)
                            {
                                distance = Tools.GetAirDistance(
                                    cfg.Latitude.Value,
                                    cfg.Longitude.Value,
                                    order.Latitude,
                                    order.Longitude);
                            }
                            else
                            {
                                // Fallback to routing API when company coordinates are not configured
                                if (!string.IsNullOrWhiteSpace(cfg.CompanyAddress))
                                {
                                    distance = await Tools.GetDistanceAsync(
                                        cfg.CompanyAddress,
                                        order.OrderAddress,
                                        (BO.DeliveryType)courier.TypeOfVehicle).ConfigureAwait(false);
                                }
                            }
                        }
                        catch
                        {
                            distance = null;
                        }

                        // If distance could not be calculated or it's beyond courier/config limits, skip
                        if (!distance.HasValue)
                        {
                            ordersList.Remove(item);
                            continue;
                        }

                        if (courier.MaxDistance.HasValue && distance.Value > courier.MaxDistance.Value)
                        {
                            ordersList.Remove(item);
                            continue;
                        }

                        if (cfg.MaxDeliveryDistance.HasValue && distance.Value > cfg.MaxDeliveryDistance.Value)
                        {
                            ordersList.Remove(item);
                            continue;
                        }

                        // Found suitable order
                        selectedOrder = order;
                        var selectedDistance = distance.Value;

                        // Create delivery under short lock to protect DAL
                        try
                        {
                            lock (BlMutex)
                            {
                                // Double-check order is still available before creating delivery
                                var checkDeliveries = s_dal.Delivery.ReadAll(d => d.OrderId == selectedOrder.Id).ToList();
                                var checkStatus = OrderManager.CalculateOrderStatus(checkDeliveries);

                                if (checkStatus != BO.OrderStatus.Open)
                                    continue;

                                var config = s_dal.Config;
                                var delivery = new DO.Delivery
                                {
                                    OrderId = selectedOrder.Id,
                                    CourierId = courier.Id,
                                    TypeOfDelivery = (DO.DeliveryType)selectedOrder.TypeOfOrder,
                                    TimeStartOfDelivery = config.Clock,
                                    Distance = selectedDistance,
                                    StatusOfTheEndDelivery = DO.DeliveryStatus.Created,
                                    TimeEndOfDelivery = null
                                };

                                s_dal.Delivery.Create(delivery);
                            }

                            couriersToNotify.Add(courier.Id);
                            ordersToNotify.Add(selectedOrder.Id);

                            Debug.WriteLine($"🚚 Simulator: Assigned Order #{selectedOrder.Id} to Courier #{courier.Id}");
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"⚠️ Simulator: Failed to assign order #{selectedOrder.Id}: {ex.Message}");
                        }

                        break; // assigned one order to this courier
                    }
                }

                // 5) Notify observers outside locks
                NotifyObservers(couriersToNotify, ordersToNotify);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"⚠️ Simulator error: {ex.Message}");
            }
        }
        finally
        {
            s_simulationMutex.UnsetInProgress();
        }
    }

    /// <summary>
    /// Stage 7 - System Operation: Simulates creation of new orders in the system.
    /// This represents real customers placing orders during the simulation.
    /// </summary>
    private static async System.Threading.Tasks.Task SimulateNewOrderCreation()
    {
        try
        {
            var config = GetConfig();

            // Generate random order data
            string[] addresses = new[]
            {
                "45 Herzl Street, Tel Aviv",
                "12 Ben Gurion Boulevard, Jerusalem",
                "78 Weizmann Street, Haifa",
                "23 Sokolov Street, Ramat Gan",
                "101 Dizengoff Street, Tel Aviv",
                "34 Abba Hillel Street, Ramat Gan",
                "56 Hanasi Street, Haifa",
                "89 Jaffa Street, Jerusalem"
            };

            string[] customerNames = new[]
            {
                "Moshe Cohen",
                "Sarah Levi",
                "Yossi Avraham",
                "Rachel Israeli",
                "David Mizrahi",
                "Miriam Goldberg"
            };

            string address = addresses[s_rand.Next(addresses.Length)];
            string customerName = customerNames[s_rand.Next(customerNames.Length)];
            string customerPhone = $"05{s_rand.Next(20000000, 99999999)}";

            // Get coordinates for the address (ASYNCHRONOUS network call)
            double lat, lon;
            try
            {
                (lat, lon) = await Tools.GetCoordinatesAsync(address).ConfigureAwait(false);
            }
            catch
            {
                // If geocoding fails, use default coordinates
                lat = 32.0853 + (s_rand.NextDouble() - 0.5) * 0.1;
                lon = 34.7818 + (s_rand.NextDouble() - 0.5) * 0.1;
            }

            var newOrder = new DO.Order
            {
                TypeOfOrder = (DO.DeliveryType)s_rand.Next(0, 4),
                OrderDescription = "Automatic simulation order",
                OrderAddress = address,
                Latitude = lat,
                Longitude = lon,
                CustomerName = customerName,
                CustomerPhone = customerPhone,
                Volume = s_rand.NextDouble() * 2.0 + 0.5, // 0.5-2.5 m³
                Weight = s_rand.NextDouble() * 20.0 + 1.0, // 1-21 kg
                IsFragile = s_rand.NextDouble() < 0.3, // 30% fragile
                CreationTime = config.Clock
            };

            // CRITICAL: Lock to prevent XML file corruption during concurrent writes
            int orderId;
            lock (BlMutex)
            {
                orderId = s_dal.Order.Create(newOrder);
            }

            Debug.WriteLine($"📦 Simulator: Created new order #{orderId} for {customerName}");

            // Notify observers (outside lock to prevent deadlocks)
            OrderManager.Observers.NotifyItemUpdated(orderId);
            OrderManager.Observers.NotifyListUpdated();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"⚠️ Simulator: Failed to create new order: {ex.Message}");
        }
    }

    #endregion Stage 7 base

    // Helper to map exceptions when geocoding failed
    private static Exception MapToBlInvalidAddress(Exception ex)
    {
        return ex is BO.BlInvalidAddressException ? ex : new BO.BlInvalidAddressException("Geocoding failed", ex);
    }
}
