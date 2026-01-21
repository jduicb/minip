using BO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Linq;
using DO;

namespace Helpers;

/// <summary>
/// Internal BL manager for Courier entity logic.
/// </summary>
internal static class CourierManager
{
    private static readonly DalApi.IDal s_dal = DalApi.Factory.Get;
    internal static readonly ObserverManager Observers = new();

    // Stage 7 - async mutexes for periodic updates and simulation (no waiting)
    private static readonly AsyncMutex s_periodicMutex = new(); // stage 7
    private static readonly AsyncMutex s_simulationMutex = new(); // stage 7

    #region DAL Exception Mapping Helpers

    private static Exception MapDalException(Exception ex) => ex switch
    {
        DalDoesNotExistException dne => new BlDoesNotExistException(dne.EntityId, dne.EntityType, dne),
        DalAlreadyExistsException ae => new BlAlreadyExistsException(ae.EntityId, ae.EntityType, ae),
        DalInvalidArgumentException ia => new BlInvalidArgumentException(ia.Message, ia),
        _ => ex
    };

    private static T WrapDal<T>(Func<T> action)
    {
        try
        {
            lock (AdminManager.BlMutex)
                return action();
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalAlreadyExistsException or DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
    }

    private static void WrapDal(Action action)
    {
        try
        {
            lock (AdminManager.BlMutex)
                action();
        }
        catch (Exception ex) when (ex is DalDoesNotExistException or DalAlreadyExistsException or DalInvalidArgumentException)
        {
            throw MapDalException(ex);
        }
    }

    #endregion

    #region Validation

    /// <summary>
    /// Validates Israeli ID number (must be 9 digits and pass checksum).
    /// </summary>
    /// <param name="id">ID value.</param>
    /// <returns>
    /// True if the ID is valid; otherwise, false.
    /// </returns>
    internal static bool IsValidIsraeliId(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return false;
        
        // Remove any non-digit characters
        string digits = Regex.Replace(id, @"\D", "");
        
        // Must be exactly 9 digits (pad with leading zeros if needed)
        if (digits.Length > 9)
            return false;
        string idStr = digits.PadLeft(9, '0');
        
        // Israeli ID checksum validation (Luhn-like algorithm)
        int sum = 0;
        for (int i = 0; i < 9; i++)
        {
            int digit = int.Parse(idStr[i].ToString());
            int step = digit * ((i % 2) + 1);
            sum += step > 9 ? step - 9 : step;
        }
        return sum % 10 == 0;
    }

    /// <summary>
    /// Overload for backward compatibility - accepts int directly.
    /// </summary>
    /// <param name="id">ID value.</param>
    /// <returns>
    /// True if the ID is valid; otherwise, false.
    /// </returns>
    internal static bool IsValidIsraeliId(int id)
    {
        return IsValidIsraeliId(id.ToString());
    }

    /// <summary>
    /// Validates phone number format (10 digits starting with 05).
    /// </summary>
    /// <param name="phone">Phone number.</param>
    /// <returns>
    /// True if the phone number is valid; otherwise, false.
    /// </returns>
    internal static bool IsValidPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;
        string digits = Regex.Replace(phone, @"\D", "");
        return digits.Length == 10 && digits.StartsWith("05");
    }

    /// <summary>
    /// Validates email format.
    /// </summary>
    /// <param name="email">Email address.</param>
    /// <returns>
    /// True if the email is valid; otherwise, false.
    /// </returns>
    internal static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch { return false; }
    }

    #endregion

    #region CRUD Operations

    /// <summary>
    /// Creates a new courier in the system.
    /// </summary>
    /// <param name="courier">Courier data.</param>
    internal static void CreateCourier(BO.Courier courier)
    {
        lock (AdminManager.BlMutex) //stage 7
        {
            if (!IsValidIsraeliId(courier.Id))
                throw new BlInvalidArgumentException($"Invalid Israeli ID number: {courier.Id}. Must be 9 digits with valid checksum.");

            // Explicit check: Ensure courier ID doesn't already exist
            var existingCourier = WrapDal(() => s_dal.Courier.Read(courier.Id));
            if (existingCourier != null)
                throw new BlAlreadyExistsException(courier.Id, typeof(DO.Courier));
            
            if (!IsValidPhone(courier.PhoneNumber))
                throw new BlInvalidArgumentException("Phone number must be 10 digits starting with 05");
            if (!IsValidEmail(courier.Email))
                throw new BlInvalidArgumentException("Invalid email address format");
            if (courier.MaxDistance.HasValue)
            {
                var config = AdminManager.GetConfig();
                if (config.MaxDeliveryDistance.HasValue && courier.MaxDistance.Value > config.MaxDeliveryDistance.Value)
                    throw new BlInvalidArgumentException($"Courier max distance ({courier.MaxDistance.Value} km) cannot exceed system maximum ({config.MaxDeliveryDistance.Value} km)");
            }
            
            var doCourier = new DO.Courier
            {
                Id = courier.Id,
                FullName = courier.FullName,
                PhoneNumber = courier.PhoneNumber,
                Email = courier.Email,
                Password = courier.Password,
                Active = courier.IsActive,
                MaxDistance = courier.MaxDistance,
                TypeOfVehicle = (DO.VehicleType)courier.DeliveryType,
                StartToWork = AdminManager.Now
            };
            
            //  After Create, verify the returned ID matches what we sent
            int returnedId = WrapDal(() => s_dal.Courier.Create(doCourier));
            if (returnedId != courier.Id)
            {
                // This should NEVER happen if DAL is implemented correctly
                // But if it does, we catch it here and alert the developer
                throw new InvalidOperationException(
                    $"DAL integrity error: Courier.Create returned ID {returnedId} but expected {courier.Id}. " +
                    $"The DAL implementation may be incorrectly auto-generating IDs for couriers.");
            }
        }

        Observers.NotifyListUpdated();
    }

    /// <summary>
    /// Gets full courier details including statistics and current order.
    /// </summary>
    /// <param name="courierId">Courier id.</param>
    /// <returns>
    /// The courier details.
    /// </returns>
    internal static BO.Courier GetCourier(int courierId)
    {
        lock (AdminManager.BlMutex) //stage 7
        {
            try
            {
                var doCourier = WrapDal(() => s_dal.Courier.Read(courierId))
                    ?? throw new BlDoesNotExistException(courierId, typeof(DO.Courier));
                var deliveries = WrapDal(() => s_dal.Delivery.ReadAll(d => d.CourierId == courierId)).ToList();
                var config = AdminManager.GetConfig();
                var relevantOrderIds = deliveries
                    .Where(d => d.TimeEndOfDelivery.HasValue && d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered)
                    .Select(d => d.OrderId)
                    .Distinct()
                    .ToList();
                var allOrders = WrapDal(() => s_dal.Order.ReadAll())
                    .Where(o => relevantOrderIds.Contains(o.Id))
                    .ToList();
                var deliveredGroups =
                    from d in deliveries
                    where d.TimeEndOfDelivery.HasValue && d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered
                    //  Use in-memory list instead of DAL call
                    let order = allOrders.FirstOrDefault(o => o.Id == d.OrderId)
                    where order != null
                    let maxDeliveryTime = order!.CreationTime + config.OrderTakingTime
                    let isLate = d.TimeEndOfDelivery!.Value > maxDeliveryTime
                    group d by isLate into g
                    select new { IsLate = g.Key, Count = g.Count() };
                int onTime = deliveredGroups.FirstOrDefault(g => !g.IsLate)?.Count ?? 0;
                int late = deliveredGroups.FirstOrDefault(g => g.IsLate)?.Count ?? 0;
                var activeDelivery =
                    (from d in deliveries
                     where !d.TimeEndOfDelivery.HasValue
                     orderby d.Id descending
                     select d).FirstOrDefault();

                BO.OrderInProgress? currentOrder = activeDelivery != null ? OrderManager.GetOrderInProgress(activeDelivery.Id) : null;

                return new BO.Courier
                {
                    Id = doCourier.Id,
                    FullName = doCourier.FullName,
                    PhoneNumber = doCourier.PhoneNumber,
                    Email = doCourier.Email,
                    Password = doCourier.Password,
                    IsActive = doCourier.Active,
                    MaxDistance = doCourier.MaxDistance,
                    DeliveryType = (BO.DeliveryType)doCourier.TypeOfVehicle,
                    StartDate = doCourier.StartToWork,
                    OnTimeDeliveries = onTime,
                    LateDeliveries = late,
                    CurrentOrder = currentOrder
                };
            }
            catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException)
            {
                throw MapDalException(ex);
            }
        }
    }

    /// <summary>
    /// Updates courier information.
    /// </summary>
    /// <param name="courier">Courier data.</param>
    internal static void UpdateCourier(BO.Courier courier)
    {
        lock (AdminManager.BlMutex) //stage 7
        {
            try
            {
                // ? Read existing courier first
                var existingCourier = WrapDal(() => s_dal.Courier.Read(courier.Id))
                    ?? throw new BlDoesNotExistException(courier.Id, typeof(DO.Courier));
                // Validate inputs
                if (!IsValidPhone(courier.PhoneNumber))
                    throw new BlInvalidArgumentException("Phone number must be 10 digits starting with 05");
                if (!IsValidEmail(courier.Email))
                    throw new BlInvalidArgumentException("Invalid email address format");
                
                // Validate max distance
                if (courier.MaxDistance.HasValue)
                {
                    var config = AdminManager.GetConfig();
                    if (config.MaxDeliveryDistance.HasValue && courier.MaxDistance.Value > config.MaxDeliveryDistance.Value)
                        throw new BlInvalidArgumentException($"Courier max distance ({courier.MaxDistance.Value} km) cannot exceed system maximum ({config.MaxDeliveryDistance.Value} km)");
                }
                
                // Check delivery type change restriction
                if (existingCourier.TypeOfVehicle != (DO.VehicleType)courier.DeliveryType)
                {
                    var hasActiveDelivery = WrapDal(() => s_dal.Delivery.ReadAll(d => d.CourierId == courier.Id && !d.TimeEndOfDelivery.HasValue)).Any();
                    if (hasActiveDelivery)
                        throw new BlCourierBusyException("Cannot change delivery type while courier has an active delivery");
                }
                
                // ? Build update - preserve password if not changed
                var updatedCourier = new DO.Courier
                {
                    Id = courier.Id,
                    FullName = courier.FullName,
                    PhoneNumber = courier.PhoneNumber,
                    Email = courier.Email,
                    Password = string.IsNullOrWhiteSpace(courier.Password)
                        ? existingCourier.Password  // ? Preserve existing password
                        : courier.Password,         // ? Update with new password
                    Active = courier.IsActive,
                    MaxDistance = courier.MaxDistance,
                    TypeOfVehicle = (DO.VehicleType)courier.DeliveryType,
                    StartToWork = existingCourier.StartToWork // ? Also preserve start date
                };
                
                WrapDal(() => s_dal.Courier.Update(updatedCourier));
            }
            catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException)
            {
                throw MapDalException(ex);
            }
        }
        
        Observers.NotifyItemUpdated(courier.Id);
        Observers.NotifyListUpdated();
    }

    /// <summary>
    /// Deletes a courier from the system.
    /// </summary>
    /// <param name="courierId">Courier id.</param>
    internal static void DeleteCourier(int courierId)
    {
        lock (AdminManager.BlMutex) //stage 7
        {
            try
            {
                _ = WrapDal(() => s_dal.Courier.Read(courierId))
                    ?? throw new BlDoesNotExistException(courierId, typeof(DO.Courier));
                var hasHistory = WrapDal(() => s_dal.Delivery.ReadAll(d => d.CourierId == courierId)).Any();
                if (hasHistory)
                    throw new BlCourierHasHistoryException($"Cannot delete courier {courierId} - has delivery history");
                WrapDal(() => s_dal.Courier.Delete(courierId));
            }
            catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException)
            {
                throw MapDalException(ex);
            }
        }
        
        Observers.NotifyItemUpdated(courierId);
        Observers.NotifyListUpdated();
    }

    /// <summary>
    /// Gets list of couriers with filtering and sorting.
    /// </summary>
    /// <param name="isActiveFilter">Active filter value.</param>
    /// <param name="sortProperty">Sort property.</param>
    /// <returns>
    /// Courier list.
    /// </returns>
    internal static IEnumerable<BO.CourierInList> GetCourierList(bool? isActiveFilter, BO.CourierSortProperty? sortProperty)
    {
        lock (AdminManager.BlMutex) //stage 7
        {
            try
            {
                var config = AdminManager.GetConfig();
                var allCouriers = WrapDal(() => s_dal.Courier.ReadAll());
                var allDeliveries = WrapDal(() => s_dal.Delivery.ReadAll()).ToList();
                var relevantOrderIds = allDeliveries
                    .Where(d => d.TimeEndOfDelivery.HasValue && d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered)
                    .Select(d => d.OrderId)
                    .Distinct()
                    .ToList();
                var allOrders = WrapDal(() => s_dal.Order.ReadAll())
                    .Where(o => relevantOrderIds.Contains(o.Id))
                    .ToList();

                // Query syntax building courier list with let & select new (3rd instance), includes optional filter and ordering later
                var baseQuery = from c in allCouriers
                                where !isActiveFilter.HasValue || c.Active == isActiveFilter.Value
                                // Use in-memory list - efficient and fast
                                let deliveries = allDeliveries.Where(d => d.CourierId == c.Id).ToList()
                                let deliveredGroups =
                                    from d in deliveries
                                    where d.TimeEndOfDelivery.HasValue && d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered
                                    //  Use in-memory list instead of DAL call
                                    let order = allOrders.FirstOrDefault(o => o.Id == d.OrderId)
                                    where order != null
                                    let maxDeliveryTime = order!.CreationTime + config.OrderTakingTime
                                    let isLate = d.TimeEndOfDelivery!.Value > maxDeliveryTime
                                    group d by isLate into g
                                    select new { Late = g.Key, Count = g.Count() }
                                let onTime = deliveredGroups.FirstOrDefault(g => !g.Late)?.Count ?? 0
                                let late = deliveredGroups.FirstOrDefault(g => g.Late)?.Count ?? 0
                                let activeDelivery = (from d in deliveries where !d.TimeEndOfDelivery.HasValue orderby d.Id descending select d).FirstOrDefault()
                                select new BO.CourierInList
                                {
                                    Id = c.Id,
                                    Name = c.FullName,
                                    IsActive = c.Active,
                                    DeliveryType = (BO.DeliveryType)c.TypeOfVehicle,
                                    StartDate = c.StartToWork,
                                    OnTimeDeliveries = onTime,
                                    LateDeliveries = late,
                                    CurrentOrderId = activeDelivery?.OrderId
                                };

                var list = baseQuery.ToList(); // Extension method usage chain (Count 1)

                //  Sorting with Query Syntax (4th Query Syntax instance)
                IEnumerable<BO.CourierInList> sorted = sortProperty switch
                {
                    BO.CourierSortProperty.Name =>
                        from c in list
                        orderby c.Name
                        select c,
                    
                    BO.CourierSortProperty.OnTimeDeliveries =>
                        from c in list
                        orderby c.OnTimeDeliveries descending
                        select c,
                    
                    BO.CourierSortProperty.LateDeliveries =>
                        from c in list
                        orderby c.LateDeliveries ascending
                        select c,
                    
                    BO.CourierSortProperty.Id =>
                        from c in list
                        orderby c.Id
                        select c,
                    
                    // Method syntax for others (to show both styles)
                    BO.CourierSortProperty.IsActive => list.OrderByDescending(c => c.IsActive),
                    BO.CourierSortProperty.DeliveryType => list.OrderBy(c => c.DeliveryType),
                    BO.CourierSortProperty.StartDate => list.OrderByDescending(c => c.StartDate),
                    _ => list.OrderBy(c => c.Id)
                };
                return sorted.ToList(); // Extension method chain (Count 2)
            }
            catch (Exception ex) when (ex is DalInvalidArgumentException)
            {
                throw MapDalException(ex);
            }
        }
    }

    #endregion

    #region Authentication

    /// <summary>
    /// Authenticates a courier and returns their details.
    /// </summary>
    /// <param name="id">User id.</param>
    /// <param name="password">User password.</param>
    /// <returns>
    /// Authenticated user role and id.
    /// </returns>
    internal static (BO.UserRole role, int id) Login(int id, string? password)
    {
        lock (AdminManager.BlMutex) //stage 7
        {
            try
            {
                var config = AdminManager.GetConfig();
                
                // Check if this is the admin FIRST, before trying to read from Courier table
                if (id == config.ManagerId)
                {
                    if (!string.IsNullOrEmpty(password) && password != config.ManagerPassword)
                        throw new BlInvalidCredentialsException("Invalid admin credentials");
                    return (BO.UserRole.Admin, id);
                }
                
                // Not admin, try to find as courier
                var courier = WrapDal(() => s_dal.Courier.Read(id))
                    ?? throw new BlInvalidCredentialsException($"User {id} not found");
                
                if (!courier.Active)
                    throw new BlUserInactiveException($"Courier {id} account is inactive");
                
                if (!string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(courier.Password) && password != courier.Password)
                    throw new BlInvalidCredentialsException("Invalid courier credentials");
                
                return (BO.UserRole.Courier, id);
            }
            catch (Exception ex) when (ex is DalDoesNotExistException or DalInvalidArgumentException)
            {
                throw MapDalException(ex);
            }
        }
    }

    #endregion

    #region Periodic Updates (Stage 4 - for Stage 7 Simulator)

    /// <summary>
    /// Periodic update method - Updates courier activity status.
    /// Called from AdminManager every time the system clock is updated.
    /// Marks couriers as inactive if they haven't delivered within the configured inactivity period.
    /// </summary>
    internal static void UpdateCourierActivity()
    {
        if (s_periodicMutex.CheckAndSetInProgress())
            return;

        try
        {
            var updatedCourierIds = new List<int>();

            try
            {
                var config = AdminManager.GetConfig();
                var currentTime = config.Clock;
                var inactivityThreshold = currentTime - config.Inactivity;

                var activeCouriers = WrapDal(() => s_dal.Courier.ReadAll(c => c.Active).ToList());
                var allDeliveries = WrapDal(() => s_dal.Delivery.ReadAll().ToList());

                var relevantOrderIds = allDeliveries
                    .Where(d => d.TimeEndOfDelivery.HasValue && d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered)
                    .Select(d => d.OrderId)
                    .Distinct()
                    .ToList();

                var allOrders = WrapDal(() => s_dal.Order.ReadAll())
                    .Where(o => relevantOrderIds.Contains(o.Id))
                    .ToList();

                foreach (var courier in activeCouriers)
                {
                    try
                    {
                        var deliveries = allDeliveries.Where(d => d.CourierId == courier.Id).ToList();

                        var hasActiveDelivery = deliveries.Any(d => !d.TimeEndOfDelivery.HasValue);
                        if (hasActiveDelivery)
                            continue;

                        var completedDeliveries = deliveries
                            .Where(d => d.TimeEndOfDelivery.HasValue)
                            .OrderByDescending(d => d.TimeEndOfDelivery)
                            .ToList();

                        if (!completedDeliveries.Any())
                        {
                            if (courier.StartToWork < inactivityThreshold)
                            {
                                var updatedCourier = courier with { Active = false };
                                WrapDal(() => s_dal.Courier.Update(updatedCourier));

                                updatedCourierIds.Add(courier.Id);
                            }
                        }
                        else
                        {
                            var lastDeliveryTime = completedDeliveries.First().TimeEndOfDelivery!.Value;

                            if (lastDeliveryTime < inactivityThreshold)
                            {
                                var updatedCourier = courier with { Active = false };
                                WrapDal(() => s_dal.Courier.Update(updatedCourier));

                                updatedCourierIds.Add(courier.Id);
                            }
                        }
                    }
                    catch (Exception)
                    {
                        // ignore per-courier failure
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in UpdateCourierActivity: {ex.GetType().Name}: {ex.Message}");
            }

            // Notifications outside lock
            foreach (var id in updatedCourierIds)
                Observers.NotifyItemUpdated(id);

            if (updatedCourierIds.Count > 0)
                Observers.NotifyListUpdated();
        }
        finally
        {
            s_periodicMutex.UnsetInProgress();
        }
    }

    #endregion

    #region Simulator (Stage 7) - Courier activity simulation

    /// <summary>
    /// Simulates couriers' routine activity in the system.
    /// Called asynchronously (Task.Run) once per second by the simulator thread.
    /// </summary>
    internal static void SimulateCourierActivity()
    {
        if (s_simulationMutex.CheckAndSetInProgress())
            return;

        try
        {
            var updatedCourierIds = new HashSet<int>();

            // 1) Snapshot of active couriers (ToList INSIDE WrapDal)
            List<DO.Courier> activeCouriers = WrapDal(() => s_dal.Courier.ReadAll(c => c.Active).ToList());

            foreach (var courier in activeCouriers)
            {
                try
                {
                    // 2) Check if courier has an active delivery (DAL access INSIDE WrapDal)
                    DO.Delivery? activeDelivery = WrapDal(() => s_dal.Delivery
                        .ReadAll(d => d.CourierId == courier.Id && !d.TimeEndOfDelivery.HasValue)
                        .OrderByDescending(d => d.Id)
                        .FirstOrDefault());

                    // 3) If no active delivery -> maybe choose a new open order (30%)
                    if (activeDelivery is null)
                    {
                        if (Random.Shared.NextDouble() < 0.30)
                        {
                            // "As if courier opened open-orders screen and chose one randomly"
                            var openOrders = OrderManager.GetOpenOrders(courier.Id, null, null).ToList();
                            if (openOrders.Count == 0)
                                continue;

                            var chosen = openOrders[Random.Shared.Next(openOrders.Count)];
                            OrderManager.SelectOrderForDelivery(courier.Id, chosen.OrderId);

                            updatedCourierIds.Add(courier.Id);
                        }

                        continue;
                    }

                    // 4) Courier has an active delivery -> decide finish/cancel
                    var now = AdminManager.Now;
                    var elapsed = now - activeDelivery.TimeStartOfDelivery;

                    // Determine required time: based on distance + random reasonable buffer
                    double distanceKm = activeDelivery.Distance ?? 0;

                    // If distance missing, try to compute it (allowed: network call is OK inside simulator Task.Run)
                    if (!activeDelivery.Distance.HasValue)
                    {
                        DO.Order? order = WrapDal(() => s_dal.Order.Read(activeDelivery.OrderId));
                        string? companyAddress = WrapDal(() => s_dal.Config.CompanyAddress);

                        if (order != null && !string.IsNullOrWhiteSpace(companyAddress))
                        {
                            var calc = Tools.GetDistance(
                                companyAddress!,
                                order.OrderAddress,
                                (BO.DeliveryType)courier.TypeOfVehicle);

                            distanceKm = calc ?? 0;
                        }
                    }

                    var avgSpeed = GetAvgSpeed((BO.DeliveryType)courier.TypeOfVehicle); // km/h
                    var travelMinutes = (avgSpeed > 0) ? (distanceKm / avgSpeed) * 60.0 : 0.0;

                    // Random buffer: 2..10 minutes (can be adjusted, "reasonable")
                    var bufferMinutes = Random.Shared.Next(2, 11);

                    var required = TimeSpan.FromMinutes(travelMinutes + bufferMinutes);

                    // If enough time passed -> finish as supplied
                    if (elapsed >= required)
                    {
                        OrderManager.FinishDelivery(activeDelivery.Id, BO.DeliveryFinishType.Supplied);
                        updatedCourierIds.Add(courier.Id);
                    }
                    else
                    {
                        // If not enough time -> maybe cancel (3%)
                        if (Random.Shared.NextDouble() < 0.03)
                        {
                            OrderManager.FinishDelivery(activeDelivery.Id, BO.DeliveryFinishType.Cancelled);
                            updatedCourierIds.Add(courier.Id);
                        }
                    }
                }
                catch
                {
                    // Simulator must be resilient: ignore per-courier failure and continue
                }
            }

            // 5) Notifications OUTSIDE lock
            foreach (var id in updatedCourierIds)
                Observers.NotifyItemUpdated(id);

            if (updatedCourierIds.Count > 0)
                Observers.NotifyListUpdated();
        }
        finally
        {
            s_simulationMutex.UnsetInProgress();
        }
    }

    #endregion

    private static double GetAvgSpeed(BO.DeliveryType deliveryType)
    {
        var config = AdminManager.GetConfig();
        return deliveryType switch
        {
            BO.DeliveryType.Car => config.AvgSpeedCar,
            BO.DeliveryType.Motorcycle => config.AvgSpeedBike,
            BO.DeliveryType.Bicycle => config.AvgSpeedBicycle,
            BO.DeliveryType.Foot => config.AvgSpeedOnFoot,
            _ => config.AvgSpeedCar
        };
    }

    private static IEnumerable<T> Identity<T>(IEnumerable<T> seq) => seq.Where(_ => true).Select(x => x);
}
