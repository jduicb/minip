using BO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Helpers;

/// <summary>
/// Internal BL manager for Courier entity logic
/// </summary>
internal static class CourierManager //stage 4
{
    private static readonly DalApi.IDal s_dal = DalApi.Factory.Get; //stage 4

    #region Validation

    /// <summary>
    /// Validates Israeli ID number (must be 9 digits and pass checksum)
    /// </summary>
    internal static bool IsValidIsraeliId(int id)
    {
        string idStr = id.ToString();
        if (idStr.Length > 9)
            return false;
        
        // Pad to 9 digits
        idStr = idStr.PadLeft(9, '0');
        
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
    /// Validates phone number format (10 digits starting with 05)
    /// </summary>
    internal static bool IsValidPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;
        
        // Remove all non-digit characters
        string digits = Regex.Replace(phone, @"\D", "");
        
        // Must be exactly 10 digits and start with 05
        return digits.Length == 10 && digits.StartsWith("05");
    }

    /// <summary>
    /// Validates email format
    /// </summary>
    internal static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;
        
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    #endregion

    #region CRUD Operations

    /// <summary>
    /// Creates a new courier in the system
    /// </summary>
    internal static void CreateCourier(BO.Courier courier)
    {
        // Validate inputs
        if (!IsValidIsraeliId(courier.CourierId))
            throw new BlInvalidArgumentException("Invalid Israeli ID number");
        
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

        // Check if courier already exists
        if (s_dal.Courier.Read(courier.CourierId) != null)
            throw new BlAlreadyExistsException(courier.CourierId, typeof(DO.Courier));

        // Create DO.Courier
        var doCourier = new DO.Courier
        {
            Id = courier.CourierId,
            FullName = courier.FullName,
            PhoneNumber = courier.PhoneNumber,
            Email = courier.Email,
            Password = courier.Password,
            Active = courier.IsActive,
            MaxDistance = courier.MaxDistance,
            TypeOfVehicle = (DO.VehicleType)courier.DeliveryType,
            StartToWork = AdminManager.Now
        };

        s_dal.Courier.Create(doCourier);
    }

    /// <summary>
    /// Gets full courier details including statistics and current order
    /// </summary>
    internal static BO.Courier GetCourier(int courierId)
    {
        var doCourier = s_dal.Courier.Read(courierId) 
            ?? throw new BlDoesNotExistException(courierId, typeof(DO.Courier));

        // Get all deliveries for this courier
        var deliveries = s_dal.Delivery.ReadAll(d => d.CourierId == courierId).ToList();

        // Calculate statistics
        var config = AdminManager.GetConfig();
        int onTime = 0, late = 0;
        
        foreach (var delivery in deliveries.Where(d => d.TimeEndOfDelivery.HasValue && d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered))
        {
            var order = s_dal.Order.Read(delivery.OrderId);
            if (order != null)
            {
                var maxDeliveryTime = order.CreationTime + config.OrderTakingTime;
                if (delivery.TimeEndOfDelivery!.Value <= maxDeliveryTime)
                    onTime++;
                else
                    late++;
            }
        }

        // Get current order (active delivery)
        var activeDelivery = deliveries.FirstOrDefault(d => !d.TimeEndOfDelivery.HasValue);
        BO.OrderInProgress? currentOrder = null;
        
        if (activeDelivery != null)
        {
            currentOrder = OrderManager.GetOrderInProgress(activeDelivery.Id);
        }

        return new BO.Courier
        {
            CourierId = doCourier.Id,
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

    /// <summary>
    /// Updates courier information
    /// </summary>
    internal static void UpdateCourier(BO.Courier courier)
    {
        var existingCourier = s_dal.Courier.Read(courier.CourierId)
            ?? throw new BlDoesNotExistException(courier.CourierId, typeof(DO.Courier));

        // Validate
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

        // Check if trying to change delivery type while having active delivery
        if (existingCourier.TypeOfVehicle != (DO.VehicleType)courier.DeliveryType)
        {
            var hasActiveDelivery = s_dal.Delivery.ReadAll(d => d.CourierId == courier.CourierId && !d.TimeEndOfDelivery.HasValue).Any();
            if (hasActiveDelivery)
                throw new BlCourierBusyException("Cannot change delivery type while courier has an active delivery");
        }

        var updatedCourier = new DO.Courier
        {
            Id = courier.CourierId,
            FullName = courier.FullName,
            PhoneNumber = courier.PhoneNumber,
            Email = courier.Email,
            Password = courier.Password,
            Active = courier.IsActive,
            MaxDistance = courier.MaxDistance,
            TypeOfVehicle = (DO.VehicleType)courier.DeliveryType,
            StartToWork = existingCourier.StartToWork // Cannot change start date
        };

        s_dal.Courier.Update(updatedCourier);
    }

    /// <summary>
    /// Deletes a courier from the system
    /// </summary>
    internal static void DeleteCourier(int courierId)
    {
        // Check if courier exists
        _ = s_dal.Courier.Read(courierId) 
            ?? throw new BlDoesNotExistException(courierId, typeof(DO.Courier));

        // Check if courier has delivery history
        var hasHistory = s_dal.Delivery.ReadAll(d => d.CourierId == courierId).Any();
        if (hasHistory)
            throw new BlCourierHasHistoryException($"Cannot delete courier {courierId} - has delivery history");

        s_dal.Courier.Delete(courierId);
    }

    /// <summary>
    /// Gets list of couriers with filtering and sorting
    /// </summary>
    internal static IEnumerable<BO.CourierInList> GetCourierList(bool? isActiveFilter, BO.CourierSortProperty? sortProperty)
    {
        var couriers = s_dal.Courier.ReadAll();

        // Apply filter
        if (isActiveFilter.HasValue)
            couriers = couriers.Where(c => c.Active == isActiveFilter.Value);

        var config = AdminManager.GetConfig();
        var courierList = couriers.Select(c =>
        {
            var deliveries = s_dal.Delivery.ReadAll(d => d.CourierId == c.Id).ToList();
            
            int onTime = 0, late = 0;
            foreach (var delivery in deliveries.Where(d => d.TimeEndOfDelivery.HasValue && d.StatusOfTheEndDelivery == DO.DeliveryStatus.Delivered))
            {
                var order = s_dal.Order.Read(delivery.OrderId);
                if (order != null)
                {
                    var maxDeliveryTime = order.CreationTime + config.OrderTakingTime;
                    if (delivery.TimeEndOfDelivery!.Value <= maxDeliveryTime)
                        onTime++;
                    else
                        late++;
                }
            }

            // Safe calculation of CurrentOrderId
            var activeDelivery = deliveries.FirstOrDefault(d => !d.TimeEndOfDelivery.HasValue);
            int? currentOrderId = null;
            if (activeDelivery != null)
            {
                // Read the delivery again to ensure we have the latest data
                var deliveryEntity = s_dal.Delivery.Read(activeDelivery.Id);
                currentOrderId = deliveryEntity?.OrderId;
            }

            return new BO.CourierInList
            {
                CourierId = c.Id,
                Name = c.FullName,
                IsActive = c.Active,
                DeliveryType = (BO.DeliveryType)c.TypeOfVehicle,
                StartDate = c.StartToWork,
                OnTimeDeliveries = onTime,
                LateDeliveries = late,
                CurrentOrderId = currentOrderId
            };
        }).ToList();

        // Apply sorting
        return (sortProperty ?? BO.CourierSortProperty.Id) switch
        {
            BO.CourierSortProperty.Id => courierList.OrderBy(c => c.CourierId),
            BO.CourierSortProperty.Name => courierList.OrderBy(c => c.Name),
            BO.CourierSortProperty.IsActive => courierList.OrderByDescending(c => c.IsActive),
            BO.CourierSortProperty.DeliveryType => courierList.OrderBy(c => c.DeliveryType),
            BO.CourierSortProperty.StartDate => courierList.OrderByDescending(c => c.StartDate),
            BO.CourierSortProperty.OnTimeDeliveries => courierList.OrderByDescending(c => c.OnTimeDeliveries),
            BO.CourierSortProperty.LateDeliveries => courierList.OrderBy(c => c.LateDeliveries),
            _ => courierList.OrderBy(c => c.CourierId)
        };
    }

    #endregion

    #region Authentication

    /// <summary>
    /// Authenticates a courier and returns their details
    /// </summary>
    internal static (BO.UserRole role, int id) Login(int id, string? password)
    {
        var config = AdminManager.GetConfig();
        
        // Check if admin
        if (id == config.ManagerId)
        {
            if (!string.IsNullOrEmpty(password) && password != config.ManagerPassword)
                throw new BlInvalidCredentialsException("Invalid admin credentials");
            return (BO.UserRole.Admin, id);
        }

        // Check if courier
        var courier = s_dal.Courier.Read(id);
        if (courier == null)
            throw new BlInvalidCredentialsException($"User {id} not found");

        if (!courier.Active)
            throw new BlUserInactiveException($"Courier {id} account is inactive");

        // Optional password check (if password is provided and courier has password)
        if (!string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(courier.Password))
        {
            if (password != courier.Password)
                throw new BlInvalidCredentialsException("Invalid courier credentials");
        }

        return (BO.UserRole.Courier, id);
    }

    #endregion

    //TO_DO: //stage 4
    //Add internal static methods for Courier entity business logic
    //...
}
