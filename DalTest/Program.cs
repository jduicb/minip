namespace DalTest;
using DalApi;
using DO;
using System;
using System.Globalization;
using System.Linq;

internal class Program
{
    static readonly IDal s_dal = Factory.Get; 
    private const string DateTimeFormat = "dd/MM/yyyy HH:mm:ss";

    private enum MainMenu
    {
        Exit = 0,
        Config = 1,
        Orders = 2,
        Deliveries = 3,
        Couriers = 4,
        InitializeData = 5,
        ViewAllData = 6
    }

    private enum ConfigMenu
    {
        Back = 0,
        ResetConfig = 1,
        ResetDatabase = 2,
        EditConfigValues = 3 // ? ADDED
    }

    private enum EntityMenu
    {
        Back = 0,
        Create = 1,
        Read = 2,
        ReadAll = 3,
        Update = 4,
        Delete = 5,
        DeleteAll = 6,
        Count = 7
    }

    private static void Main(string[] args)
    {
        while (true)
        {
            int choice = AskInt(
                "Main Menu:\n" +
                "1. Configuration (Config)\n" +
                "2. Orders\n" +
                "3. Deliveries\n" +
                "4. Couriers\n" +
                "5. Initialize Base Data\n" +
                "6. View All Data\n" +
                "0. Exit\n" +
                "Enter choice: ", 0, 6);

            switch ((MainMenu)choice)
            {
                case MainMenu.Exit:
                    return;
                case MainMenu.Config:
                    RunConfigMenu();
                    break;
                case MainMenu.Orders:
                    RunEntityMenu("Order");
                    break;
                case MainMenu.Deliveries:
                    RunEntityMenu("Delivery");
                    break;
                case MainMenu.Couriers:
                    RunEntityMenu("Courier");
                    break;
                case MainMenu.InitializeData:
                      InitializeWithOptions();
                    Pause();
                     break;
                case MainMenu.ViewAllData:
                    ViewAllData();
                    Pause();
                    break;
            }
        }
    }

    private static void RunConfigMenu()
    {
        while (true)
        {
            int choice = AskInt(
                "Config Menu:\n" +
                "1. Reset configuration\n" +
                "2. Reset database\n" +
                "3. Edit configuration values\n" + // ? ADDED
                "0. Back\n" +
                "Enter choice: ", 0, 3); // ? Changed max from 2 to 3

            switch ((ConfigMenu)choice)
            {
                case ConfigMenu.Back:
                    return;

                case ConfigMenu.ResetConfig:
                    s_dal.Config.Reset();
                    Console.WriteLine("Configuration was reset.");
                    Pause();
                    break;

                case ConfigMenu.ResetDatabase:
                    s_dal.ResetDB();
                    Console.WriteLine("Database was reset.");
                    Pause();
                    break;

                case ConfigMenu.EditConfigValues: // ? ADDED
                    EditConfigValues();
                    Pause();
                    break;
            }
        }
    }

    // ? ADDED: New method for editing configuration
    private static void EditConfigValues()
    {
        Console.WriteLine("=== Edit Configuration Values ===\n");

        // Manager settings
        Console.WriteLine("--- Manager Settings ---");
        int managerId = AskInt("Enter manager ID (9 digits, 0 to skip): ", 0, 999999999);
        if (managerId > 0)
            s_dal.Config.ManagerId = managerId;

        string password = AskString("Enter manager password (empty to skip): ");
        if (!string.IsNullOrWhiteSpace(password))
            s_dal.Config.ManagerPassword = password;

        // Company location
        Console.WriteLine("\n--- Company Location ---");
        string address = AskString("Enter company address (empty to skip): ");
        if (!string.IsNullOrWhiteSpace(address))
            s_dal.Config.CompanyAddress = address;

        double lat = AskDoubleOrZero("Enter company latitude (0 to skip): ");
        if (lat != 0)
            s_dal.Config.Latitude = lat;

        double lng = AskDoubleOrZero("Enter company longitude (0 to skip): ");
        if (lng != 0)
            s_dal.Config.Longitude = lng;

        // Delivery settings
        Console.WriteLine("\n--- Delivery Settings ---");
        double maxDist = AskDoubleOrZero("Enter max delivery distance in km (0 to skip): ");
        if (maxDist > 0)
            s_dal.Config.MaxDeliveryDistance = maxDist;

        // Speed settings
        Console.WriteLine("\n--- Average Speeds (km/h) ---");
        double speedCar = AskDoubleOrZero("Enter avg speed for Car (0 to skip): ");
        if (speedCar > 0)
            s_dal.Config.AvgSpeedCar = speedCar;

        double speedBike = AskDoubleOrZero("Enter avg speed for Motorcycle (0 to skip): ");
        if (speedBike > 0)
            s_dal.Config.AvgSpeedBike = speedBike;

        double speedBicycle = AskDoubleOrZero("Enter avg speed for Bicycle (0 to skip): ");
        if (speedBicycle > 0)
            s_dal.Config.AvgSpeedBicycle = speedBicycle;

        double speedFoot = AskDoubleOrZero("Enter avg speed for On Foot (0 to skip): ");
        if (speedFoot > 0)
            s_dal.Config.AvgSpeedOnFoot = speedFoot;

        Console.WriteLine("\nConfiguration updated successfully.");
    }

    // ? ADDED: Helper method
    private static double AskDoubleOrZero(string prompt)
    {
        Console.Write(prompt);
        string? s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s))
            return 0;
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
            return v;
        return 0;
    }

    private static void RunEntityMenu(string entity)
    {
        while (true)
        {
            int choice = AskInt(
                $"Entity Menu: {entity}\n" +
                "1. Create\n" +
                "2. Read by ID\n" +
                "3. Read all\n" +
                "4. Update\n" +
                "5. Delete by ID\n" +
                "6. Delete all\n" +
                "7. Count\n" +
                "0. Back\n" +
                "Enter choice: ", 0, 7);

            switch ((EntityMenu)choice)
            {
                case EntityMenu.Back:
                    return;

                case EntityMenu.Create:
                    DoCreate(entity);
                    Pause();
                    break;

                case EntityMenu.Read:
                    DoRead(entity);
                    Pause();
                    break;

                case EntityMenu.ReadAll:
                    DoReadAll(entity);
                    Pause();
                    break;

                case EntityMenu.Update:
                    DoUpdate(entity);
                    Pause();
                    break;

                case EntityMenu.Delete:
                    DoDelete(entity);
                    Pause();
                    break;

                case EntityMenu.DeleteAll:
                    DoDeleteAll(entity);
                    Pause();
                    break;

                case EntityMenu.Count:
                    DoCount(entity);
                    Pause();
                    break;
            }
        }
    }

    private static void DoCreate(string entity)
    {
        try
        {
            if (entity == "Order")
            {
                string description = AskString("Enter order description: ");
                string address = AskString("Enter order address: ");
                string customerName = AskString("Enter customer name: ");
                string customerPhone = AskString("Enter customer phone: ");

                var o = new DO.Order
                {
                    TypeOfOrder = DO.DeliveryType.Regular,
                    OrderDescription = description,
                    OrderAddress = address,
                    Latitude = 0,
                    Longitude = 0,
                    CustomerName = customerName,
                    CustomerPhone = customerPhone
                };

                int id = s_dal!.Order!.Create(o);
                Console.WriteLine($"Order created with ID {id}.");
            }
            else if (entity == "Delivery")
            {
                int orderId = AskInt("Enter order ID: ", 1, int.MaxValue);
                int courierId = AskInt("Enter courier ID: ", 1, int.MaxValue);
                double distance = AskDouble("Enter distance: ");

                var d = new DO.Delivery
                {
                    OrderId = orderId,
                    CourierId = courierId,
                    TypeOfDelivery = DO.DeliveryType.Regular,
                    TimeStartOfDelivery = s_dal!.Config.Clock,
                    Distance = distance,
                    StatusOfTheEndDelivery = DO.DeliveryStatus.Created,
                    TimeEndOfDelivery = null
                };

                int id = s_dal!.Delivery!.Create(d);
                Console.WriteLine($"Delivery created with ID {id}.");
            }
            else
            {
                string name = AskString("Enter courier name: ");
                string phone = AskString("Enter courier phone: ");
                string email = AskString("Enter courier email: ");

                var c = new DO.Courier
                {
                    FullName = name,
                    PhoneNumber = phone,
                    Email = email,
                    Password = "",
                    Active = true,
                    MaxDistance = null,
                    TypeOfVehicle = DO.VehicleType.Car,
                    StartToWork = s_dal!.Config.Clock
                };

                int id = s_dal!.Courier!.Create(c);
                Console.WriteLine($"Courier created with ID {id}.");
            }
        }
        catch (DalInvalidArgumentException ex)
        {
            Console.WriteLine($"Invalid argument: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    private static void DoRead(string entity)
    {
        try
        {
            int id = AskInt("Enter ID to read: ", 1, int.MaxValue);

            if (entity == "Order")
            {
                var o = s_dal!.Order!.Read(id);
                Console.WriteLine(o == null ? "Not found." : o.ToString());
            }
            else if (entity == "Delivery")
            {
                var d = s_dal!.Delivery!.Read(id);
                Console.WriteLine(d == null ? "Not found." : d.ToString());
            }
            else
            {
                var c = s_dal!.Courier!.Read(id);
                Console.WriteLine(c == null ? "Not found." : c.ToString());
            }
        }
        catch (DalInvalidArgumentException ex)
        {
            Console.WriteLine($"Invalid argument: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    private static void DoReadAll(string entity)
    {
        if (entity == "Order")
        {
            foreach (var o in s_dal!.Order!.ReadAll())
                Console.WriteLine(o);
        }
        else if (entity == "Delivery")
        {
            foreach (var d in s_dal!.Delivery!.ReadAll())
                Console.WriteLine(d);
        }
        else
        {
            foreach (var c in s_dal!.Courier!.ReadAll())
                Console.WriteLine(c);
        }
    }

    private static void DoUpdate(string entity)
    {
        try
        {
            int id = AskInt("Enter ID to update: ", 1, int.MaxValue);

            if (entity == "Order")
            {
                var order = s_dal!.Order!.Read(id);
                if (order is null)
                {
                    Console.WriteLine("Order not found.");
                    return;
                }

                order.TypeOfOrder = AskOptionalEnum("Enter order type", order.TypeOfOrder);
                order.OrderDescription = AskOptionalString("Enter order description", order.OrderDescription);
                order.OrderAddress = AskOptionalString("Enter order address", order.OrderAddress);
                order.Latitude = AskOptionalDouble("Enter latitude", order.Latitude);
                order.Longitude = AskOptionalDouble("Enter longitude", order.Longitude);
                order.CustomerName = AskOptionalString("Enter customer name", order.CustomerName);
                order.CustomerPhone = AskOptionalString("Enter customer phone", order.CustomerPhone);

                s_dal!.Order!.Update(order);
                Console.WriteLine("Order updated.");
            }
            else if (entity == "Delivery")
            {
                var delivery = s_dal!.Delivery!.Read(id);
                if (delivery is null)
                {
                    Console.WriteLine("Delivery not found.");
                    return;
                }

                delivery.OrderId = AskOptionalInt("Enter order ID", delivery.OrderId, 1, int.MaxValue);
                delivery.CourierId = AskOptionalInt("Enter courier ID", delivery.CourierId, 1, int.MaxValue);
                delivery.TypeOfDelivery = AskOptionalEnum("Enter delivery type", delivery.TypeOfDelivery);
                delivery.TimeStartOfDelivery = AskOptionalDateTime("Enter delivery start time", delivery.TimeStartOfDelivery);
                delivery.Distance = AskOptionalNullableDouble("Enter distance", delivery.Distance);
                delivery.StatusOfTheEndDelivery = AskOptionalNullableEnum("Enter delivery status", delivery.StatusOfTheEndDelivery);
                delivery.TimeEndOfDelivery = AskOptionalNullableDateTime("Enter delivery end time", delivery.TimeEndOfDelivery);

                s_dal!.Delivery!.Update(delivery);
                Console.WriteLine("Delivery updated.");
            }
            else
            {
                var courier = s_dal!.Courier!.Read(id);
                if (courier is null)
                {
                    Console.WriteLine("Courier not found.");
                    return;
                }

                courier.FullName = AskOptionalString("Enter courier name", courier.FullName);
                courier.PhoneNumber = AskOptionalString("Enter courier phone", courier.PhoneNumber);
                courier.Email = AskOptionalString("Enter courier email", courier.Email);
                courier.Password = AskOptionalString("Enter courier password", courier.Password);
                courier.Active = AskOptionalBool("Is courier active? (y/n)", courier.Active);
                courier.MaxDistance = AskOptionalNullableDouble("Enter max distance", courier.MaxDistance);
                courier.TypeOfVehicle = AskOptionalEnum("Enter vehicle type", courier.TypeOfVehicle);
                courier.StartToWork = AskOptionalDateTime("Enter start work time", courier.StartToWork);

                s_dal!.Courier!.Update(courier);
                Console.WriteLine("Courier updated.");
            }
        }
        catch (DalDoesNotExistException ex)
        {
            Console.WriteLine($"Not found: {ex.Message}");
        }
        catch (DalInvalidArgumentException ex)
        {
            Console.WriteLine($"Invalid argument: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    private static void DoDelete(string entity)
    {
        try
        {
            int id = AskInt("Enter ID to delete: ", 1, int.MaxValue);

            if (entity == "Order")
                s_dal!.Order!.Delete(id);
            else if (entity == "Delivery")
                s_dal!.Delivery!.Delete(id);
            else
                s_dal!.Courier!.Delete(id);

            Console.WriteLine("Deleted.");
        }
        catch (DalDoesNotExistException ex)
        {
            Console.WriteLine($"Not found: {ex.Message}");
        }
        catch (DalInvalidArgumentException ex)
        {
            Console.WriteLine($"Invalid argument: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    private static void DoDeleteAll(string entity)
    {
        if (entity == "Order")
            s_dal!.Order!.DeleteAll();
        else if (entity == "Delivery")
            s_dal!.Delivery!.DeleteAll();
        else
            s_dal!.Courier!.DeleteAll();

        Console.WriteLine("All items deleted.");
    }

    private static void DoCount(string entity)
    {
        if (entity == "Order")
            Console.WriteLine("Orders count: " + s_dal!.Order!.ReadAll().Count());
        else if (entity == "Delivery")
            Console.WriteLine("Deliveries count: " + s_dal!.Delivery!.ReadAll().Count());
        else
            Console.WriteLine("Couriers count: " + s_dal!.Courier!.ReadAll().Count());
    }

    private static int AskInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (int.TryParse(s, out int v) && v >= min && v <= max)
                return v;
            Console.WriteLine("Invalid input.");
        }
    }

    private static double AskDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? s = Console.ReadLine();
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                return v;
            Console.WriteLine("Invalid input.");
        }
    }

    private static string AskOptionalString(string prompt, string? current)
    {
        string displayValue = current ?? "empty";
        Console.Write($"{prompt} (leave empty to keep \"{displayValue}\"): ");
        string? input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? (current ?? string.Empty) : input.Trim();
    }

    private static int AskOptionalInt(string prompt, int current, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt} (leave empty to keep {current}): ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                return current;
            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine("Invalid input.");
        }
    }

    private static double AskOptionalDouble(string prompt, double current)
    {
        while (true)
        {
            Console.Write($"{prompt} (leave empty to keep {current.ToString(CultureInfo.InvariantCulture)}): ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                return current;
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                return value;
            Console.WriteLine("Invalid input.");
        }
    }

    private static double? AskOptionalNullableDouble(string prompt, double? current)
    {
        while (true)
        {
            string display = current?.ToString(CultureInfo.InvariantCulture) ?? "empty";
            Console.Write($"{prompt} (leave empty to keep {display}, type 'null' to clear): ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                return current;
            if (string.Equals(input.Trim(), "null", StringComparison.OrdinalIgnoreCase))
                return null;
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                return value;
            Console.WriteLine("Invalid input.");
        }
    }

    private static DateTime AskOptionalDateTime(string prompt, DateTime current)
    {
        while (true)
        {
            Console.Write($"{prompt} (leave empty to keep {current.ToString(DateTimeFormat, CultureInfo.InvariantCulture)}): ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                return current;
            if (DateTime.TryParseExact(input, DateTimeFormat, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime value))
                return value;
            Console.WriteLine($"Invalid date/time format. Use {DateTimeFormat}.");
        }
    }

    private static DateTime? AskOptionalNullableDateTime(string prompt, DateTime? current)
    {
        while (true)
        {
            string display = current.HasValue
                ? current.Value.ToString(DateTimeFormat, CultureInfo.InvariantCulture)
                : "empty";
            Console.Write($"{prompt} (leave empty to keep {display}, type 'null' to clear): ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                return current;
            if (string.Equals(input.Trim(), "null", StringComparison.OrdinalIgnoreCase))
                return null;
            if (DateTime.TryParseExact(input, DateTimeFormat, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime value))
                return value;
            Console.WriteLine($"Invalid date/time format. Use {DateTimeFormat}.");
        }
    }

    private static bool AskOptionalBool(string prompt, bool current)
    {
        while (true)
        {
            Console.Write($"{prompt} (leave empty to keep {(current ? "yes" : "no")}, enter y/n): ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                return current;

            string normalized = input.Trim().ToLowerInvariant();
            if (normalized is "y" or "yes" or "true")
                return true;
            if (normalized is "n" or "no" or "false")
                return false;

            Console.WriteLine("Invalid input.");
        }
    }

    private static TEnum AskOptionalEnum<TEnum>(string prompt, TEnum current)
        where TEnum : struct, Enum
    {
        string options = string.Join(", ", Enum.GetNames(typeof(TEnum)));
        while (true)
        {
            Console.Write($"{prompt} ({options}, leave empty to keep {current}): ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                return current;
            if (Enum.TryParse<TEnum>(input, true, out var value))
                return value;
            Console.WriteLine("Invalid input.");
        }
    }

    private static TEnum? AskOptionalNullableEnum<TEnum>(string prompt, TEnum? current)
        where TEnum : struct, Enum
    {
        string options = string.Join(", ", Enum.GetNames(typeof(TEnum)));
        while (true)
        {
            string display = current.HasValue ? current.Value.ToString() : "empty";
            Console.Write($"{prompt} ({options}, leave empty to keep {display}, type 'null' to clear): ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                return current;
            if (string.Equals(input.Trim(), "null", StringComparison.OrdinalIgnoreCase))
                return null;
            if (Enum.TryParse<TEnum>(input, true, out var value))
                return value;
            Console.WriteLine("Invalid input.");
        }
    }

    private static string AskString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    private static DateTime AskDateTime(string prompt)
    {
        Console.Write(prompt);
        string? s = Console.ReadLine();
        if (DateTime.TryParseExact(s, DateTimeFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime dt))
            return dt;
        throw new FormatException("Invalid date/time format.");
    }

    private static void Pause()
    {
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }

    private static void ViewAllData()
    {
        Console.WriteLine("\n=== ALL COURIERS ===");
        foreach (var c in s_dal!.Courier!.ReadAll())
            Console.WriteLine(c);

        Console.WriteLine("\n=== ALL ORDERS ===");
        foreach (var o in s_dal!.Order!.ReadAll())
            Console.WriteLine(o);

        Console.WriteLine("\n=== ALL DELIVERIES ===");
        foreach (var d in s_dal!.Delivery!.ReadAll())
            Console.WriteLine(d);
    }

    private static void InitializeWithOptions()
    {
        Console.WriteLine("\n=== INITIALIZE DATA WITH OPTIONS ===\n");
        
        Initialization.Do();
    }
}
