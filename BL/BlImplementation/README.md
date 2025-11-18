# Business Logic Implementation - Stage 4

## Overview
This document describes the BL implementation structure created according to the mini-project guidelines (Section 9?).

## Structure

### BlImplementation Folder
All implementation classes are internal and located under `BL\BlImplementation\`:

1. **Bl.cs** - Main facade implementing `IBl`
   - Aggregates all service implementations
   - Provides access to Courier, Order, and Admin services

2. **AdminImplementation.cs** - Implements `IAdmin`
   - Database management (ResetDB, InitializeDB)
   - Clock management (GetClock, AdvanceClock)
   - Configuration management (GetConfig, SetConfig, GetConfigVariable, SetConfigVariable)
   - Delegates to `AdminManager` for actual logic

3. **CourierImplementation.cs** - Implements `ICourier`
   - Authentication (Login)
   - CRUD operations (AddCourier, GetCourierDetails, UpdateCourier, DeleteCourier)
   - List operations (GetCourierList)
   - Will delegate to `CourierManager` for actual logic (to be implemented)

4. **OrderImplementation.cs** - Implements `IOrder`
   - Order management (AddOrder, GetOrderDetails, UpdateOrder, CancelOrder, DeleteOrder)
   - Delivery operations (SelectOrderForDelivery, FinishDelivery)
   - List operations (GetOrderList, GetOrderSummary, GetClosedDeliveriesForCourier, GetOpenOrdersForCourier)
   - Will delegate to `OrderManager` for actual logic (to be implemented)

### BlApi Folder
Public interfaces and factory:

1. **Factory.cs** - Provides access to BL implementation
   - `Factory.Get` returns an instance of `IBl`
   - Pattern matches DAL layer factory

## Implementation Guidelines Followed

1. ? **Namespace**: All implementation classes use `BlImplementation` namespace
2. ? **Access Modifier**: All implementation classes are `internal`
3. ? **Naming Convention**: Classes named as `{Interface}Implementation` (e.g., `AdminImplementation`)
4. ? **Interface Implementation**: Each class inherits from its corresponding interface
5. ? **Global Usings**: Removed default global usings, added only necessary ones
6. ? **Delegation Pattern**: Methods delegate to Manager classes (AdminManager, CourierManager, OrderManager)

## Current Status

### Completed
- ? All implementation class structures created
- ? All interface methods declared with XML documentation
- ? AdminImplementation fully functional (delegates to AdminManager)
- ? Factory pattern implemented
- ? Project compiles successfully

### TODO (Next Steps)
The following methods are stubbed with `NotImplementedException` and need to be implemented:

#### CourierManager Helper Methods Needed:
- Login logic (authenticate admin/courier)
- GetCourierList with filtering and sorting
- GetCourierDetails with statistics calculation
- UpdateCourier with validation
- DeleteCourier with history check
- AddCourier with validation

#### OrderManager Helper Methods Needed:
- GetOrderSummary with status aggregation
- GetOrderList with filtering and sorting
- GetOrderDetails with delivery history
- UpdateOrder with geocoding
- CancelOrder with delivery record creation
- AddOrder with geocoding and validation
- FinishDelivery with status update
- SelectOrderForDelivery with distance calculation
- GetClosedDeliveriesForCourier with filtering
- GetOpenOrdersForCourier with distance filtering

#### Additional Validations Needed:
- Authorization checks (admin vs courier permissions)
- Phone number format validation
- Email format validation
- Israeli ID format validation
- Address geocoding (using Tools.GetCoordinates)
- Distance calculations (using Tools.GetDistance)

## Usage Example

```csharp
using BlApi;

// Get BL instance
IBl bl = Factory.Get;

// Admin operations
bl.Admin.ResetDB(adminId);
bl.Admin.InitializeDB(adminId);
DateTime currentTime = bl.Admin.GetClock(userId);
bl.Admin.AdvanceClock(adminId, BO.TimeUnit.Hour);

// Courier operations
var (role, id) = bl.Courier.Login(courierId, password);
var couriers = bl.Courier.GetCourierList(adminId);
var courier = bl.Courier.GetCourierDetails(requesterId, courierId);

// Order operations
var orders = bl.Order.GetOrderList(adminId);
var order = bl.Order.GetOrderDetails(adminId, orderId);
bl.Order.SelectOrderForDelivery(courierId, orderId);
bl.Order.FinishDelivery(courierId, deliveryId, BO.DeliveryFinishType.Supplied);
```

## Notes

1. All authorization checks are marked with TODO comments
2. All validation logic is marked with TODO comments
3. Methods that require complex logic have detailed TODO comments explaining what needs to be implemented
4. The `DeleteOrder` method is fully implemented as it always throws `BlOperationNotSupportedException`
5. All exception types used are defined in `BL\BO\Exceptions.cs`

## References

- Guidelines: Mini-Project Document, Section 9? (????? ????? ????? ???? ?? ???? ????)
- Example: ???? 3 - ??????? ?????? ?????? ?? ???? ????
