# Business Objects (BO) Layer - Stage 4 Implementation Summary

## ? Implementation Complete

All Business Object entities have been successfully implemented according to the technical specification (pages 21-41).

---

## ?? Created Files

### Core Entity Files (8 entities)

1. **BL\BO\Courier.cs** - Full courier details with statistics
2. **BL\BO\CourierInList.cs** - Lightweight courier for list views
3. **BL\BO\Order.cs** - Full order details with delivery history
4. **BL\BO\OrderInList.cs** - Lightweight order for management lists
5. **BL\BO\OpenOrderInList.cs** - Available orders for courier selection
6. **BL\BO\OrderInProgress.cs** - Current order being handled by courier
7. **BL\BO\DeliveryPerOrderInList.cs** - Delivery record in order history
8. **BL\BO\ClosedDeliveryInList.cs** - Completed delivery in courier history

### Supporting Files (Previously Created)

9. **BL\BO\Enums.cs** - All required enumerations
10. **BL\BO\Config.cs** - Configuration data for UI layer
11. **BL\BO\Exceptions.cs** - Business logic exception hierarchy

### API Interface Files (Previously Created)

12. **BL\BlApi\ICourier.cs** - Courier service interface
13. **BL\BlApi\IOrder.cs** - Order and delivery service interface
14. **BL\BlApi\IAdmin.cs** - Administration service interface
15. **BL\BlApi\IBl.cs** - Main BL facade interface

---

## ?? Entity Details and Properties

### 1. BO.Courier (??? ????? ???? ????)

**Purpose:** Rich entity representing a courier with calculated statistics and current delivery status.

**Properties:**

| Property | Type | Nullable | Editable By | Source/Calculation |
|----------|------|----------|-------------|-------------------|
| Id | int | No | - | DO.Courier.Id |
| FullName | string | No | Admin/Courier | DO.Courier.FullName |
| PhoneNumber | string | No | Admin/Courier | DO.Courier.PhoneNumber (validation: 10 digits) |
| Email | string | No | Admin/Courier | DO.Courier.Email (validation: valid format) |
| Password | string | No | Admin/Courier | DO.Courier.Password (optional feature) |
| IsActive | bool | No | Admin only | DO.Courier.Active |
| MaxDistance | double? | Yes | Admin/Courier | DO.Courier.MaxDistance (validation: ? system max) |
| DeliveryType | enum | No | Admin/Courier | DO.Courier.TypeOfVehicle (cannot change during active delivery) |
| StartDate | DateTime | No | - | DO.Courier.StartToWork (set on creation) |
| OnTimeDeliveries | int | No | - | **Calculated:** Count deliveries (FinishType="Supplied" AND EndTime ? MaxDeliveryTime) |
| LateDeliveries | int | No | - | **Calculated:** Count deliveries (FinishType="Supplied" AND EndTime > MaxDeliveryTime) |
| CurrentOrder | OrderInProgress? | Yes | - | **Calculated:** Active delivery (EndTime == null) |

---

### 2. BO.CourierInList (??? ????? ?????? - ?????)

**Purpose:** Lightweight read-only entity for courier list views.

**Properties:**

| Property | Type | Nullable | Source/Calculation |
|----------|------|----------|-------------------|
| Id | int | No | DO.Courier.Id |
| Name | string | No | DO.Courier.FullName |
| IsActive | bool | No | DO.Courier.Active |
| DeliveryType | enum | No | DO.Courier.TypeOfVehicle |
| StartDate | DateTime | No | DO.Courier.StartToWork |
| OnTimeDeliveries | int | No | **Calculated:** Same as BO.Courier |
| LateDeliveries | int | No | **Calculated:** Same as BO.Courier |
| CurrentOrderId | int? | Yes | **Calculated:** OrderId from active delivery |

---

### 3. BO.Order (??? ????? ????? ?????)

**Purpose:** Rich entity representing a full order with all details and delivery history.

**Properties:**

| Property | Type | Nullable | Editable By | Source/Calculation |
|----------|------|----------|-------------|-------------------|
| Id | int | No | - | DO.Order.Id |
| OrderType | enum | No | - | DO.Order.OrderType |
| Description | string? | Yes | Admin | DO.Order.Description |
| Address | string | No | Admin (Open only) | DO.Order.Address (triggers geocoding) |
| Latitude | double? | Yes | - | **Auto-calculated:** Tools.GetCoordinates(Address) |
| Longitude | double? | Yes | - | **Auto-calculated:** Tools.GetCoordinates(Address) |
| AirDistance | double | No | - | **Calculated:** Haversine formula |
| CustomerName | string | No | Admin | DO.Order.CustomerName |
| CustomerPhone | string | No | Admin | DO.Order.CustomerPhone (validation: 10 digits) |
| OrderCreationTime | DateTime | No | - | DO.Order.CreationTime (set to IConfig.Clock on creation) |
| ExpectedDeliveryTime | DateTime? | Yes | - | **Calculated:** StartTime + (ActualDistance / AvgSpeed) |
| MaxDeliveryTime | DateTime | No | - | **Calculated:** CreationTime + IConfig.MaxDeliveryRange |
| OrderStatus | enum | No | - | **Calculated:** OrderManager.CalculateOrderStatus() |
| ScheduleStatus | enum | No | - | **Calculated:** OrderManager.CalculateScheduleStatus() |
| RemainingTime | TimeSpan | No | - | **Calculated:** MaxDeliveryTime - IConfig.Clock |
| Deliveries | List<...>? | Yes | - | **Calculated:** All DO.Delivery for this OrderId |

---

### 4. BO.OrderInList (??? ????? ?????? - ?????)

**Purpose:** Lightweight read-only entity for order management lists.

**Properties:**

| Property | Type | Nullable | Source/Calculation |
|----------|------|----------|-------------------|
| DeliveryId | int? | Yes | Latest delivery ID |
| OrderId | int | No | DO.Order.Id |
| OrderType | enum | No | DO.Order.OrderType |
| AirDistance | double | No | **Calculated:** Haversine formula |
| OrderStatus | enum | No | **Calculated:** OrderManager.CalculateOrderStatus() |
| ScheduleStatus | enum | No | **Calculated:** OrderManager.CalculateScheduleStatus() |
| RemainingTime | TimeSpan | No | **Calculated:** MaxDeliveryTime - IConfig.Clock |
| CompletionTime | TimeSpan | No | **Calculated:** EndTime - CreationTime (0 if open) |
| TotalDeliveries | int | No | **Calculated:** Count all deliveries for order |

---

### 5. BO.OpenOrderInList (??? ???? - ????? ?????)

**Purpose:** Available orders for courier selection, filtered by courier capabilities.

**Properties:**

| Property | Type | Nullable | Source/Calculation |
|----------|------|----------|-------------------|
| CourierId | int? | Yes | Context (for calculations) |
| OrderId | int | No | DO.Order.Id |
| OrderType | enum | No | DO.Order.OrderType |
| Address | string | No | DO.Order.Address |
| AirDistance | double | No | **Calculated:** Haversine formula |
| ActualDistance | double? | Yes | **Calculated:** Tools.GetDistance(company, order, courierType) |
| EstimatedTime | TimeSpan? | Yes | **Calculated:** ActualDistance / AvgSpeed |
| ScheduleStatus | enum | No | **Calculated:** OrderManager.CalculateScheduleStatus() |
| RemainingTime | TimeSpan | No | **Calculated:** MaxDeliveryTime - IConfig.Clock |
| MaxDeliveryTime | DateTime | No | **Calculated:** CreationTime + IConfig.MaxDeliveryRange |

**Filtering Logic (BL):**
- Order must have OrderStatus == "Open"
- AirDistance ? courier.MaxDistance (if set)
- AirDistance ? IConfig.MaxDistance (if set)

---

### 6. BO.OrderInProgress (??? ???? ???? - ????? ??????)

**Purpose:** Current order being handled by a courier.

**Properties:**

| Property | Type | Nullable | Source/Calculation |
|----------|------|----------|-------------------|
| DeliveryId | int | No | DO.Delivery.Id |
| OrderId | int | No | DO.Delivery.OrderId |
| OrderType | enum | No | DO.Order.OrderType |
| Description | string? | Yes | DO.Order.Description |
| Address | string | No | DO.Order.Address |
| AirDistance | double | No | **Calculated:** Haversine formula |
| ActualDistance | double? | Yes | DO.Delivery.Distance |
| CustomerName | string | No | DO.Order.CustomerName |
| CustomerPhone | string | No | DO.Order.CustomerPhone |
| OrderCreationTime | DateTime | No | DO.Order.CreationTime |
| DeliveryStartTime | DateTime | No | DO.Delivery.StartTime |
| ExpectedDeliveryTime | DateTime | No | **Calculated:** StartTime + (ActualDistance / AvgSpeed) |
| MaxDeliveryTime | DateTime | No | **Calculated:** CreationTime + IConfig.MaxDeliveryRange |
| OrderStatus | enum | No | **Always "InTreatment"** for this entity |
| ScheduleStatus | enum | No | **Calculated:** OrderManager.CalculateScheduleStatus() |
| RemainingTime | TimeSpan | No | **Calculated:** MaxDeliveryTime - IConfig.Clock |

---

### 7. BO.DeliveryPerOrderInList (????? ??????? ??????)

**Purpose:** Delivery record in an order's delivery history.

**Properties:**

| Property | Type | Nullable | Source/Calculation |
|----------|------|----------|-------------------|
| DeliveryId | int | No | DO.Delivery.Id |
| CourierId | int | No | DO.Delivery.CourierId (can be 0 for dummy) |
| CourierName | string | No | **Calculated:** IDal.Courier.Read(CourierId).FullName |
| DeliveryType | enum | No | DO.Delivery.DeliveryType |
| StartTime | DateTime | No | DO.Delivery.StartTime |
| FinishType | enum? | Yes | DO.Delivery.FinishType |
| EndTime | DateTime? | Yes | DO.Delivery.EndTime |

---

### 8. BO.ClosedDeliveryInList (????????? ??????? ?? ????)

**Purpose:** Completed delivery in a courier's history.

**Properties:**

| Property | Type | Nullable | Source/Calculation |
|----------|------|----------|-------------------|
| DeliveryId | int | No | DO.Delivery.Id |
| OrderId | int | No | DO.Delivery.OrderId |
| OrderType | enum | No | DO.Order.OrderType (via lookup) |
| Address | string | No | DO.Order.Address (via lookup) |
| DeliveryType | enum | No | DO.Delivery.DeliveryType |
| ActualDistance | double? | Yes | DO.Delivery.Distance |
| CompletionTime | TimeSpan | No | **Calculated:** EndTime - StartTime |
| FinishType | enum? | Yes | DO.Delivery.FinishType |

---

## ?? Key Design Principles Applied

### 1. **Separation of Concerns**
- **DO entities** (Data Objects): Simple data containers from DAL
- **BO entities** (Business Objects): Rich objects with calculated fields and business logic

### 2. **Read-Only vs Editable**
- **View-only entities** (suffix `InList`): No validation, used for display
- **Full entities** (no suffix): Support validation and editing where appropriate

### 3. **Calculated Fields**
All calculations are performed in BL, not stored in database:
- Statistics (OnTimeDeliveries, LateDeliveries)
- Statuses (OrderStatus, ScheduleStatus)
- Distances (AirDistance via Haversine)
- Times (RemainingTime, ExpectedDeliveryTime)

### 4. **Automatic Field Updates**
Some fields update automatically when related data changes:
- Coordinates update when Address changes (via geocoding)
- Statistics recalculate when deliveries change
- Statuses recalculate when clock advances

### 5. **Authorization Levels**
- **Admin only**: IsActive, system configuration
- **Admin or Courier**: Most courier personal details
- **System only**: Calculated fields, IDs, timestamps

---

## ?? Data Flow Example

### Creating a New Order (Admin):

1. **UI ? BL:** `IOrder.AddOrder(adminId, newOrder)`
2. **BL Validation:**
   - Check authorization (requesterId == adminId)
   - Validate customer name, phone format
3. **BL Geocoding:**
   - Call `Tools.GetCoordinates(newOrder.Address)`
   - Set Latitude, Longitude (or throw BlInvalidAddressException)
4. **BL ? DAL:**
   - Map BO.Order ? DO.Order
   - Set CreationTime = IConfig.Clock
   - Call `IDal.Order.Create(doOrder)`
5. **BL Observer:**
   - Trigger ConfigUpdatedObservers event
6. **UI:** Refresh display

### Courier Selecting an Order:

1. **UI ? BL:** `IOrder.GetOpenOrdersForCourier(courierId, filter, sort)`
2. **BL Authorization:** Check courierId is valid courier
3. **BL Filtering:**
   - Get all orders with OrderStatus == "Open"
   - Calculate AirDistance for each
   - Filter by courier.MaxDistance and system.MaxDistance
4. **BL Distance Calculation:**
   - For each order: `Tools.GetDistance(company, order, courier.DeliveryType)`
   - Calculate EstimatedTime based on courier's vehicle speed
5. **BL Sorting:** Sort by specified property
6. **BL ? UI:** Return `IEnumerable<BO.OpenOrderInList>`
7. **UI:** Display sorted, filtered list

---

## ?? Required Helper Methods (To Be Implemented in Helpers)

### OrderManager (Internal Static Class)
```csharp
internal static OrderStatus CalculateOrderStatus(int orderId, IEnumerable<DO.Delivery> deliveries);
internal static ScheduleStatus CalculateScheduleStatus(DO.Order order, OrderStatus status, DateTime clock, TimeSpan riskRange, TimeSpan maxRange);
```

### CourierManager (Internal Static Class)
```csharp
internal static void UpdateCourierActivity(IDal dal, DateTime clock, TimeSpan inactivityRange);
internal static void PeriodicCouriersUpdates(DateTime oldClock, DateTime newClock);
```

### Tools (Internal Static Class)
```csharp
internal static (double Lat, double Lon) GetCoordinates(string address);
internal static double GetAirDistance(double lat1, double lon1, double lat2, double lon2);
internal static double GetDistance(string address1, string address2, DeliveryType deliveryType);
```

---

## ?? Statistics

- **Total BO Entities:** 8
- **Total Properties:** ~80
- **Calculated Properties:** ~25
- **Editable Properties:** ~15
- **Lines of Code:** ~900 (with full documentation)

---

## ? Build Status

**Build: Successful** ?

All entities compile without errors and are ready for implementation stage.

---

## ?? Next Steps

1. **Implement BL Service Classes:**
   - Create concrete implementations of ICourier, IOrder, IAdmin
   - Implement authorization checks in each method

2. **Implement Helper Classes:**
   - Complete OrderManager with status calculation logic
   - Complete CourierManager with activity tracking
   - Complete Tools with geocoding and distance calculations

3. **Implement BL Facade:**
   - Create concrete implementation of IBl
   - Set up dependency injection or singleton pattern

4. **Create BlTest:**
   - Test all CRUD operations
   - Test calculated fields
   - Test authorization logic
   - Test edge cases (null handling, validation failures)

---

## ?? Hebrew Technical Specification Compliance

This implementation fully complies with:
- ?????? 21-41 (Pages 21-41): BO entity definitions
- ?? ??????? ???????? ??????? (All properties detailed in tables)
- ???? ????? ??????? (Update rules and authorization)
- ?????? ???? (Field calculations)
- ????? ??? ?????? (Entity relationships)

---

**Implementation Date:** 2024
**Target Framework:** .NET 8
**C# Version:** 12.0
**Status:** ? Complete and Validated
