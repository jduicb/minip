# Stage 2 Optional Enhancements

## Current Status: ? Stage 2 Complete

Your project meets **all** Stage 2 requirements. The following are **optional** enhancements to improve demonstration and usability.

---

## ?? Optional Enhancement 1: Advanced Filtering in DalTest

### Purpose
Demonstrate the predicate/filter functionality in a user-friendly way.

### Implementation
Add new menu options to showcase LINQ filtering:

```csharp
// In Program.cs, add to MainMenu enum:
private enum MainMenu
{
  Exit = 0,
    Config = 1,
 Orders = 2,
    Deliveries = 3,
  Couriers = 4,
    InitializeData = 5,
 ViewAllData = 6,
    FilteredQueries = 7  // NEW
}
```

### Add Filtered Queries Menu:

```csharp
private static void RunFilteredQueriesMenu()
{
    while (true)
    {
        int choice = AskInt(
  "Filtered Queries Menu:\n" +
          "1. Show Active Couriers Only\n" +
            "2. Show Couriers by Vehicle Type\n" +
      "3. Show Orders by Address Pattern\n" +
            "4. Show Deliveries by Status\n" +
            "5. Show Deliveries by Date Range\n" +
      "6. Show Statistics\n" +
    "0. Back\n" +
       "Enter choice: ", 0, 6);

        switch (choice)
        {
   case 0:
   return;
    case 1:
  ShowActiveCouriersOnly();
         Pause();
           break;
   case 2:
    ShowCouriersByVehicleType();
                Pause();
      break;
      case 3:
         ShowOrdersByAddressPattern();
              Pause();
              break;
      case 4:
         ShowDeliveriesByStatus();
    Pause();
     break;
   case 5:
       ShowDeliveriesByDateRange();
                Pause();
   break;
         case 6:
    ShowStatistics();
         Pause();
        break;
        }
    }
}

private static void ShowActiveCouriersOnly()
{
    Console.WriteLine("\n=== ACTIVE COURIERS ===");
    var activeCouriers = s_dal.Courier.ReadAll(c => c.Active);
    foreach (var c in activeCouriers)
        Console.WriteLine(c);
    Console.WriteLine($"\nTotal: {activeCouriers.Count()} active couriers");
}

private static void ShowCouriersByVehicleType()
{
    Console.Write("Enter vehicle type (Car/Motorcycle/Bicycle/Foot): ");
    if (!Enum.TryParse<VehicleType>(Console.ReadLine(), true, out var vehicleType))
    {
  Console.WriteLine("Invalid vehicle type.");
   return;
    }

    Console.WriteLine($"\n=== COURIERS WITH {vehicleType.ToString().ToUpper()} ===");
    var filtered = s_dal.Courier.ReadAll(c => c.TypeOfVehicle == vehicleType);
    foreach (var c in filtered)
        Console.WriteLine(c);
    Console.WriteLine($"\nTotal: {filtered.Count()} couriers");
}

private static void ShowOrdersByAddressPattern()
{
    Console.Write("Enter address search pattern (e.g., 'Tel Aviv', 'Dizengoff'): ");
    string? pattern = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(pattern))
    {
        Console.WriteLine("Invalid pattern.");
  return;
    }

    Console.WriteLine($"\n=== ORDERS MATCHING '{pattern}' ===");
    var filtered = s_dal.Order.ReadAll(o => 
        o.OrderAddress.Contains(pattern, StringComparison.OrdinalIgnoreCase));
foreach (var o in filtered)
        Console.WriteLine(o);
  Console.WriteLine($"\nTotal: {filtered.Count()} orders");
}

private static void ShowDeliveriesByStatus()
{
 Console.Write("Enter delivery status (Created/Assigned/PickedUp/Delivered/Canceled): ");
    if (!Enum.TryParse<DeliveryStatus>(Console.ReadLine(), true, out var status))
    {
        Console.WriteLine("Invalid status.");
     return;
    }

    Console.WriteLine($"\n=== DELIVERIES WITH STATUS: {status.ToString().ToUpper()} ===");
    var filtered = s_dal.Delivery.ReadAll(d => d.StatusOfTheEndDelivery == status);
  foreach (var d in filtered)
  Console.WriteLine(d);
    Console.WriteLine($"\nTotal: {filtered.Count()} deliveries");
}

private static void ShowDeliveriesByDateRange()
{
    Console.WriteLine("Enter start date (dd/MM/yyyy HH:mm:ss):");
    DateTime startDate = AskDateTime("Start: ");
    Console.WriteLine("Enter end date (dd/MM/yyyy HH:mm:ss):");
    DateTime endDate = AskDateTime("End: ");

    Console.WriteLine($"\n=== DELIVERIES BETWEEN {startDate} AND {endDate} ===");
    var filtered = s_dal.Delivery.ReadAll(d => 
     d.TimeStartOfDelivery >= startDate && d.TimeStartOfDelivery <= endDate);
    foreach (var d in filtered)
        Console.WriteLine(d);
    Console.WriteLine($"\nTotal: {filtered.Count()} deliveries");
}

private static void ShowStatistics()
{
    Console.WriteLine("\n=== DELIVERY SYSTEM STATISTICS ===\n");

    // Courier statistics
    var allCouriers = s_dal.Courier.ReadAll().ToList();
    Console.WriteLine($"Total Couriers: {allCouriers.Count}");
    Console.WriteLine($"  Active: {allCouriers.Count(c => c.Active)}");
    Console.WriteLine($"  Inactive: {allCouriers.Count(c => !c.Active)}");
    
    Console.WriteLine("\nCouriers by Vehicle Type:");
    foreach (var vType in Enum.GetValues<VehicleType>())
    {
        int count = allCouriers.Count(c => c.TypeOfVehicle == vType);
        Console.WriteLine($"  {vType}: {count}");
    }

    // Order statistics
    var allOrders = s_dal.Order.ReadAll().ToList();
    Console.WriteLine($"\nTotal Orders: {allOrders.Count}");
    
    Console.WriteLine("\nOrders by Type:");
    foreach (var dType in Enum.GetValues<DeliveryType>())
 {
        int count = allOrders.Count(o => o.TypeOfOrder == dType);
 Console.WriteLine($"  {dType}: {count}");
    }

    // Delivery statistics
    var allDeliveries = s_dal.Delivery.ReadAll().ToList();
    Console.WriteLine($"\nTotal Deliveries: {allDeliveries.Count}");
  
    Console.WriteLine("\nDeliveries by Status:");
    foreach (var status in Enum.GetValues<DeliveryStatus>())
    {
        int count = allDeliveries.Count(d => d.StatusOfTheEndDelivery == status);
        Console.WriteLine($"  {status}: {count}");
    }

    // Distance statistics
    if (allDeliveries.Any(d => d.Distance.HasValue))
    {
      Console.WriteLine("\nDistance Statistics:");
        Console.WriteLine($"  Average: {allDeliveries.Where(d => d.Distance.HasValue).Average(d => d.Distance!.Value):F2} km");
        Console.WriteLine($"  Minimum: {allDeliveries.Where(d => d.Distance.HasValue).Min(d => d.Distance!.Value):F2} km");
        Console.WriteLine($"  Maximum: {allDeliveries.Where(d => d.Distance.HasValue).Max(d => d.Distance!.Value):F2} km");
    }
}
```

**Benefit:** Showcases Stage 2 predicate filtering in action with real use cases.

---

## ?? Optional Enhancement 2: Initialization with More Realistic Data

### Purpose
Create more diverse and realistic initialization scenarios.

### Implementation
Update `InitOptions` to support additional parameters:

```csharp
public sealed class InitOptions
{
    public bool ResetFirst { get; init; } = true;
    public int NumCouriers { get; init; } = 10;
    public int NumOrders { get; init; } = 20;
    public int NumDeliveries { get; init; } = 15;
    public int Seed { get; init; } = 42;
    public bool AllowMultipleDeliveriesPerOrder { get; init; } = false;
    
    // NEW OPTIONAL FIELDS
    public double ActiveCourierPercentage { get; init; } = 1.0; // 100% active by default
    public int MinDeliveredDeliveries { get; init; } = 0; // Minimum completed deliveries
    public int MaxDeliveredDeliveries { get; init; } = 0; // Maximum completed deliveries
}
```

Update `SeedCouriers` to respect `ActiveCourierPercentage`:

```csharp
private static List<int> SeedCouriers(IDal dal, int count, Random rng, double activePercentage = 1.0)
{
    var ids = new List<int>();
    var vehicleTypes = Enum.GetValues<VehicleType>();
    DateTime baseTime = dal.Config.Clock;

    for (int i = 0; i < count; i++)
    {
        var courier = new Courier
        {
            FullName = $"Courier {i + 1}",
            PhoneNumber = $"050-{rng.Next(1000000, 9999999):D7}",
        Email = $"courier{i + 1}@deliveryco.com",
     Password = $"pass{i + 1}",
            Active = rng.NextDouble() < activePercentage, // Random active based on percentage
     MaxDistance = 20 + rng.Next(0, 30),
        TypeOfVehicle = vehicleTypes[i % vehicleTypes.Length],
            StartToWork = baseTime.AddDays(-rng.Next(1, 365))
 };

  int id = dal.Courier.Create(courier);
        ids.Add(id);
    }

    return ids;
}
```

---

## ?? Optional Enhancement 3: Unit Tests

### Purpose
Automated verification of Stage 2 compliance (LINQ usage, predicate filtering).

### Implementation
Create a new test project:

```bash
dotnet new xunit -n DalTests
dotnet add DalTests reference DalFacade
dotnet add DalTests reference DalList
```

Create `CrudTests.cs`:

```csharp
using DalApi;
using Dal;
using DO;
using Xunit;

namespace DalTests;

public class CrudTests
{
    private readonly IDal _dal = new DalList();

    [Fact]
    public void Create_ValidCourier_ReturnsId()
    {
        // Arrange
        _dal.ResetDB();
    var courier = new Courier
        {
            FullName = "Test Courier",
            PhoneNumber = "050-1234567",
          Email = "test@test.com",
            Password = "pass",
      Active = true,
  TypeOfVehicle = VehicleType.Car,
            StartToWork = DateTime.Now
        };

    // Act
   int id = _dal.Courier.Create(courier);

        // Assert
 Assert.True(id > 0);
 }

    [Fact]
    public void Read_ExistingId_ReturnsCourier()
    {
        // Arrange
        _dal.ResetDB();
   var courier = new Courier
        {
            FullName = "Test Courier",
     PhoneNumber = "050-1234567",
            Email = "test@test.com",
          Password = "pass",
  Active = true,
            TypeOfVehicle = VehicleType.Car,
        StartToWork = DateTime.Now
    };
        int id = _dal.Courier.Create(courier);

        // Act
        var result = _dal.Courier.Read(id);

    // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Courier", result.FullName);
    }

    [Fact]
    public void Read_NonExistingId_ReturnsNull()
    {
        // Arrange
      _dal.ResetDB();

        // Act
        var result = _dal.Courier.Read(9999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ReadAll_WithPredicate_ReturnsFilteredResults()
    {
        // Arrange
        _dal.ResetDB();
        _dal.Courier.Create(new Courier { FullName = "Active Courier", PhoneNumber = "050-1111111", Email = "a@test.com", Password = "pass", Active = true, TypeOfVehicle = VehicleType.Car, StartToWork = DateTime.Now });
        _dal.Courier.Create(new Courier { FullName = "Inactive Courier", PhoneNumber = "050-2222222", Email = "b@test.com", Password = "pass", Active = false, TypeOfVehicle = VehicleType.Car, StartToWork = DateTime.Now });

        // Act
        var activeCouriers = _dal.Courier.ReadAll(c => c.Active);

        // Assert
    Assert.Single(activeCouriers);
        Assert.Equal("Active Courier", activeCouriers.First().FullName);
    }

    [Fact]
    public void Update_ExistingCourier_UpdatesSuccessfully()
    {
        // Arrange
        _dal.ResetDB();
        var courier = new Courier
        {
  FullName = "Original Name",
  PhoneNumber = "050-1234567",
         Email = "test@test.com",
        Password = "pass",
    Active = true,
   TypeOfVehicle = VehicleType.Car,
      StartToWork = DateTime.Now
        };
    int id = _dal.Courier.Create(courier);

 // Act
        var updated = _dal.Courier.Read(id)!;
        updated.FullName = "Updated Name";
        _dal.Courier.Update(updated);

        // Assert
        var result = _dal.Courier.Read(id);
     Assert.Equal("Updated Name", result!.FullName);
    }

    [Fact]
    public void Update_NonExistingCourier_ThrowsException()
    {
      // Arrange
        _dal.ResetDB();
      var courier = new Courier
        {
            Id = 9999,
      FullName = "Non-Existing",
    PhoneNumber = "050-1234567",
            Email = "test@test.com",
     Password = "pass",
            Active = true,
      TypeOfVehicle = VehicleType.Car,
            StartToWork = DateTime.Now
        };

        // Act & Assert
        Assert.Throws<DalDoesNotExistException>(() => _dal.Courier.Update(courier));
    }

    [Fact]
    public void Delete_ExistingId_DeletesSuccessfully()
    {
// Arrange
        _dal.ResetDB();
    var courier = new Courier
        {
 FullName = "Test Courier",
 PhoneNumber = "050-1234567",
            Email = "test@test.com",
        Password = "pass",
  Active = true,
         TypeOfVehicle = VehicleType.Car,
            StartToWork = DateTime.Now
 };
        int id = _dal.Courier.Create(courier);

   // Act
        _dal.Courier.Delete(id);

      // Assert
        var result = _dal.Courier.Read(id);
        Assert.Null(result);
    }

    [Fact]
    public void Delete_NonExistingId_ThrowsException()
    {
   // Arrange
        _dal.ResetDB();

 // Act & Assert
        Assert.Throws<DalDoesNotExistException>(() => _dal.Courier.Delete(9999));
    }

    [Fact]
    public void DeleteAll_RemovesAllCouriers()
    {
        // Arrange
        _dal.ResetDB();
        _dal.Courier.Create(new Courier { FullName = "Courier 1", PhoneNumber = "050-1111111", Email = "a@test.com", Password = "pass", Active = true, TypeOfVehicle = VehicleType.Car, StartToWork = DateTime.Now });
        _dal.Courier.Create(new Courier { FullName = "Courier 2", PhoneNumber = "050-2222222", Email = "b@test.com", Password = "pass", Active = true, TypeOfVehicle = VehicleType.Car, StartToWork = DateTime.Now });

     // Act
        _dal.Courier.DeleteAll();

        // Assert
        var allCouriers = _dal.Courier.ReadAll();
        Assert.Empty(allCouriers);
    }
}
```

Run tests:
```bash
dotnet test
```

---

## ?? Optional Enhancement 4: Code Analysis / Quality Tools

### Purpose
Verify LINQ-only usage automatically.

### Implementation

Add code analysis rules to `DalList.csproj` and `DalXml.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <LangVersion>12.0</LangVersion>
    <Nullable>enable</Nullable>
    <EnableNETAnalyzers>true</EnableNETAnalyzers>
    <AnalysisLevel>latest</AnalysisLevel>
    <TreatWarningsAsErrors>false</TreatWarningsAsErrors>
  </PropertyGroup>

  <!-- ... existing content ... -->
</Project>
```

Create custom analyzer or use SonarAnalyzer:
```bash
dotnet add package SonarAnalyzer.CSharp
```

---

## ?? Optional Enhancement 5: Better Error Messages

### Purpose
Improve user experience in DalTest with clearer error messages.

### Implementation

Update exception handling in `Program.cs`:

```csharp
private static void DoCreate(string entity)
{
    try
    {
        // ... existing code ...
    }
    catch (DalInvalidArgumentException ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"? Invalid argument: {ex.Message}");
   Console.ResetColor();
    }
    catch (DalDoesNotExistException ex)
    {
  Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"??  Entity not found: {ex.Message}");
      Console.WriteLine($"   Entity Type: {ex.EntityType.Name}, ID: {ex.EntityId}");
        Console.ResetColor();
    }
    catch (DalAlreadyExistsException ex)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"?? Duplicate detected: {ex.Message}");
 Console.WriteLine($"   Entity Type: {ex.EntityType.Name}, ID: {ex.EntityId}");
        Console.ResetColor();
 }
 catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
     Console.WriteLine($"?? Unexpected error: {ex.Message}");
 Console.WriteLine($" Stack trace: {ex.StackTrace}");
        Console.ResetColor();
  }
}
```

---

## ?? Summary

All enhancements above are **OPTIONAL**. Your Stage 2 submission is already complete and meets all requirements.

### Priority Recommendations:
1. **High Value**: Enhancement 1 (Filtered Queries Menu) - Best demonstrates Stage 2 predicate functionality
2. **Medium Value**: Enhancement 3 (Unit Tests) - Good for automated verification
3. **Low Value**: Enhancements 2, 4, 5 - Nice to have but not critical

### Time Estimate:
- Enhancement 1: ~30-45 minutes
- Enhancement 3: ~1-2 hours
- Enhancement 2: ~15-30 minutes
- Enhancement 4: ~10-15 minutes
- Enhancement 5: ~10-15 minutes

**Choose based on your available time and demonstration needs.**
