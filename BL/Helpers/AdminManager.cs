using BO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Helpers;

/// <summary>
/// Internal BL manager for all Application's Configuration Variables and Clock logic policies
/// </summary>
internal static class AdminManager
{
    private static readonly DalApi.IDal s_dal = DalApi.Factory.Get;
    
    // Thread-safe lock object for configuration updates
    private static readonly object s_configLock = new object();

    /// <summary>
    /// Checks if the requester ID matches the admin ID from configuration.
    /// </summary>
    /// <param name="requesterId">ID to verify</param>
    /// <returns>True if requester is admin, false otherwise</returns>
    internal static bool IsAdmin(int requesterId)
    {
        return requesterId == s_dal.Config.ManagerId;
    }

    /// <summary>
    /// Verifies that the requester is an admin, throws exception if not.
    /// </summary>
    /// <param name="requesterId">ID to verify</param>
    /// <exception cref="BO.BlAuthorizationException">Thrown when requester is not admin</exception>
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
    /// Event for config update observers (Stage 5 - UI updates)
    /// </summary>
    internal static event Action? ConfigUpdatedObservers;
    
    /// <summary>
    /// Event for clock update observers (Stage 5 - UI updates)
    /// </summary>
    internal static event Action? ClockUpdatedObservers;

    /// <summary>
    /// Method to update application's clock from any BL class as may be required.
    /// Thread-safe via lock mechanism.
    /// ✅ FIX: Validates that clock doesn't go backwards and triggers periodic updates
    /// </summary>
    /// <param name="newClock">updated clock value</param>
    /// <exception cref="BlInvalidArgumentException">Thrown when newClock is invalid (goes backwards or unreasonable)</exception>
    internal static void UpdateClock(DateTime newClock)
    {
        DateTime oldClock;
        
        lock (s_configLock)
        {
            oldClock = s_dal.Config.Clock;
            
            // ✅ FIX: Prevent time from going backwards
            if (newClock < oldClock)
            {
                throw new BlInvalidArgumentException(
                    $"Clock cannot go backwards. Current: {oldClock:yyyy-MM-dd HH:mm:ss}, " +
                    $"Attempted: {newClock:yyyy-MM-dd HH:mm:ss}");
            }
            
            // ✅ FIX: Validate reasonable time ranges (within 100 years forward)
            var maxAllowedTime = oldClock.AddYears(100);
            if (newClock > maxAllowedTime)
            {
                throw new BlInvalidArgumentException(
                    $"Clock cannot advance more than 100 years. Current: {oldClock:yyyy-MM-dd HH:mm:ss}, " +
                    $"Attempted: {newClock:yyyy-MM-dd HH:mm:ss}");
            }
            
            // ✅ FIX: Warn if clock jumps more than 1 year
            var oneYearFromNow = oldClock.AddYears(1);
            if (newClock > oneYearFromNow)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"⚠️ Warning: Clock advanced by more than 1 year. " +
                    $"From: {oldClock:yyyy-MM-dd HH:mm:ss}, To: {newClock:yyyy-MM-dd HH:mm:ss}");
            }
            
            s_dal.Config.Clock = newClock;
        }
        
        // ✅ FIX: Perform periodic updates after clock change (outside lock to prevent deadlocks)
        // This is the critical part that was missing!
        
        // Update courier activity status (mark inactive couriers)
        CourierManager.UpdateCourierActivity();
        
        // ✅ NEW: Trigger periodic updates based on time change
        OrderManager.PeriodicOrdersUpdate(oldClock, newClock);
        
        // Calling all the observers of clock update
        ClockUpdatedObservers?.Invoke();
    }

    /// <summary>
    /// Method for providing current configuration variables values for any BL class that may need it.
    /// Thread-safe via lock mechanism.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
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
    [MethodImpl(MethodImplOptions.Synchronized)]
    internal static void SetConfig(BO.Config configuration)
    {
        // ✅ FIX: Validate configuration before applying changes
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
                // When company address changes, calculate and update coordinates
                if (!string.IsNullOrWhiteSpace(configuration.CompanyAddress))
                {
                    var (lat, lon) = Tools.GetCoordinates(configuration.CompanyAddress);
                    configuration.Latitude = lat;
                    configuration.Longitude = lon;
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
    /// <param name="configuration">Configuration to validate</param>
    /// <exception cref="BlInvalidArgumentException">Thrown when any configuration value is invalid</exception>
    private static void ValidateConfiguration(BO.Config configuration)
    {
        if (configuration == null)
            throw new BlInvalidArgumentException("Configuration cannot be null.");

        // Validate MaxDeliveryDistance (if set, must be positive)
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
    /// Helper method to ensure speed values are positive
    /// </summary>
    private static void EnsurePositiveSpeed(double speed, string propertyName)
    {
        if (speed <= 0)
            throw new BlInvalidArgumentException(
                $"{propertyName} must be positive. Got: {speed}");
    }

    /// <summary>
    /// Helper method to ensure TimeSpan values are non-negative
    /// </summary>
    private static void EnsureNonNegativeTimeSpan(TimeSpan value, string propertyName)
    {
        if (value < TimeSpan.Zero)
            throw new BlInvalidArgumentException(
                $"{propertyName} cannot be negative. Got: {value}");
    }

    /// <summary>
    /// Resets the database to empty state
    /// </summary>
    internal static void ResetDB()
    {
        lock (BlMutex)
        {
            s_dal.ResetDB();
            UpdateClock(Now);
            SetConfig(GetConfig());
        }
    }

    /// <summary>
    /// Initializes the database with sample data
    /// </summary>
    internal static void InitializeDB()
    {
        lock (BlMutex)
        {
            DalTest.Initialization.Do();
            UpdateClock(Now);
            SetConfig(GetConfig());
        }
    }

    #region Stage 7 base

    /// <summary>    
    /// Mutex to use from BL methods to get mutual exclusion while the simulator is running
    /// </summary>
    internal static readonly object BlMutex = new();

    /// <summary>
    /// The thread of the simulator
    /// </summary>
    private static volatile Thread? s_thread;

    /// <summary>
    /// The interval for clock updating in minutes (default value is 1, will be set on Start())    
    /// </summary>
    private static int s_interval = 1;

    /// <summary>
    /// The flag that signs whether simulator is running
    /// </summary>
    private static volatile bool s_stop = false;

    /// <summary>
    /// Optional task holder for any asynchronous simulation logic (Stage 7).
    /// </summary>
    private static Task? _simulateTask = null;

    /// <summary>
    /// Throws a temporary-availability exception if the simulator is running.
    /// Can be called from BL operations that must not run in parallel with the simulator.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public static void ThrowOnSimulatorIsRunning()
    {
        if (s_thread is not null)
            throw new BO.BlTemporaryNotAvailableException("Cannot perform the operation since Simulator is running");
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    internal static void Start(int interval)
    {
        if (s_thread is null)
        {
            s_interval = interval;
            s_stop = false;
            s_thread = new(clockRunner) { Name = "ClockRunner" };
            s_thread.Start();
        }
    }

    [MethodImpl(MethodImplOptions.Synchronized)]
    internal static void Stop()
    {
        if (s_thread is not null)
        {
            s_stop = true;
            s_thread.Interrupt();
            s_thread.Name = "ClockRunner stopped";
            s_thread = null;
        }
    }

    /// <summary>
    /// The simulator worker method, periodically advancing the logical clock
    /// and running any required simulation logic from Stage 7.
    /// </summary>
    private static void clockRunner()
    {
        while (!s_stop)
        {
            UpdateClock(Now.AddMinutes(s_interval));

            // TODO: Stage 7 - add calls here to any logic simulation that is required
            // Example: Courier activity simulation
            // if (_simulateTask is null || _simulateTask.IsCompleted)
            //     _simulateTask = Task.Run(() => CourierManager.SimulateCourierActivity());

            try
            {
                Thread.Sleep(1000);
            }
            catch (ThreadInterruptedException)
            {
            }
        }
    }

    #endregion Stage 7 base
}
