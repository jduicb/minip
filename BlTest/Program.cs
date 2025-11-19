using BlApi;
using BO;

namespace BlTest;

internal class Program
{
    private static readonly IBl s_bl = Factory.Get;
    private static int s_currentUserId = 0;
    private static UserRole s_currentUserRole = UserRole.Admin;

    private enum MainMenu
    {
        Exit = 0,
        Login = 1,
        AdminMenu = 2,
        CourierMenu = 3,
        ViewClock = 4
    }

    private enum AdminMenu
    {
        Back = 0,
        CourierManagement = 1,
        OrderManagement = 2,
        SystemConfiguration = 3,
        DatabaseManagement = 4
    }

    private enum CourierMenu
    {
        Back = 0,
        ViewMyDetails = 1,
        UpdateMyDetails = 2,
        ViewAvailableOrders = 3,
        SelectOrderForDelivery = 4,
        FinishCurrentDelivery = 5,
        ViewMyHistory = 6
    }

    static void Main(string[] args)
    {
        Console.WriteLine("=== BL Layer Test Program ===\n");
        
        while (true)
        {
            Console.WriteLine($"\nCurrent User: {(s_currentUserId == 0 ? "Not logged in" : $"ID {s_currentUserId} ({s_currentUserRole})")}");
            
            int choice = AskInt(
                "Main Menu:\n" +
                "1. Login\n" +
                "2. Admin Operations (requires admin login)\n" +
                "3. Courier Operations (requires courier login)\n" +
                "4. View System Clock\n" +
                "0. Exit\n" +
                "Enter choice: ", 0, 4);

            try
            {
                switch ((MainMenu)choice)
                {
                    case MainMenu.Exit:
                        Console.WriteLine("Goodbye!");
                        return;
                    case MainMenu.Login:
                        DoLogin();
                        break;
                    case MainMenu.AdminMenu:
                        if (s_currentUserRole == UserRole.Admin)
                            RunAdminMenu();
                        else
                            Console.WriteLine("❌ Admin login required!");
                        break;
                    case MainMenu.CourierMenu:
                        if (s_currentUserRole == UserRole.Courier)
                            RunCourierMenu();
                        else
                            Console.WriteLine("❌ Courier login required!");
                        break;
                    case MainMenu.ViewClock:
                        ViewClock();
                        break;
                }
            }
            catch (BlException ex)
            {
                PrintException(ex);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine($"💥 Unexpected Error ({ex.GetType().Name}): {ex.Message}");
                Console.ResetColor();
            }

            Pause();
        }
    }

    #region Login

    private static void DoLogin()
    {
        int id = AskInt("Enter user ID: ", 0, int.MaxValue);
        Console.Write("Enter password (optional, press Enter to skip): ");
        string? password = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(password))
            password = null;

        try
        {
            var (role, userId) = s_bl.Courier.Login(id, password);
            s_currentUserId = userId;
            s_currentUserRole = role;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✅ Login successful! Role: {role}, ID: {userId}");
            Console.ResetColor();
        }
        catch (BlException ex)
        {
            PrintException(ex);
        }
    }

    #endregion

    #region Admin Menu

    private static void RunAdminMenu()
    {
        while (true)
        {
            int choice = AskInt(
                "\n=== ADMIN MENU ===\n" +
                "1. Courier Management\n" +
                "2. Order Management\n" +
                "3. System Configuration\n" +
                "4. Database Management\n" +
                "0. Back\n" +
                "Enter choice: ", 0, 4);

            try
            {
                switch ((AdminMenu)choice)
                {
                    case AdminMenu.Back:
                        return;
                    case AdminMenu.CourierManagement:
                        RunCourierManagement();
                        break;
                    case AdminMenu.OrderManagement:
                        RunOrderManagement();
                        break;
                    case AdminMenu.SystemConfiguration:
                        RunSystemConfiguration();
                        break;
                    case AdminMenu.DatabaseManagement:
                        RunDatabaseManagement();
                        break;
                }
            }
            catch (BlException ex)
            {
                PrintException(ex);
            }

            Pause();
        }
    }

    private static void RunCourierManagement()
    {
        int choice = AskInt(
            "\n=== COURIER MANAGEMENT ===\n" +
            "1. View all couriers\n" +
            "2. View courier details\n" +
            "3. Add new courier\n" +
            "4. Update courier\n" +
            "5. Delete courier\n" +
            "0. Back\n" +
            "Enter choice: ", 0, 5);

        try
        {
            switch (choice)
            {
                case 1:
                    ViewAllCouriers();
                    break;
                case 2:
                    ViewCourierDetails();
                    break;
                case 3:
                    AddCourier();
                    break;
                case 4:
                    UpdateCourier();
                    break;
                case 5:
                    DeleteCourier();
                    break;
            }
        }
        catch (BlException ex)
        {
            PrintException(ex);
        }
    }

    private static void ViewAllCouriers()
    {
        Console.WriteLine("\n=== ALL COURIERS ===");
        var couriers = s_bl.Courier.GetCourierList(s_currentUserId);
        foreach (var courier in couriers)
        {
            Console.WriteLine(courier);
        }
        Console.WriteLine($"\nTotal: {couriers.Count()} couriers");
    }

    private static void ViewCourierDetails()
    {
        int courierId = AskInt("Enter courier ID: ", 1, int.MaxValue);
        var courier = s_bl.Courier.GetCourierDetails(s_currentUserId, courierId);
        Console.WriteLine("\n=== COURIER DETAILS ===");
        Console.WriteLine(courier);
        if (courier.CurrentOrder != null)
        {
            Console.WriteLine("\nCurrent Order:");
            Console.WriteLine(courier.CurrentOrder);
        }
    }

    private static void AddCourier()
    {
        Console.WriteLine("\n=== ADD NEW COURIER ===");
        var newCourier = new Courier
        {
            Id = AskInt("Enter courier ID (9 digits): ", 100000000, 999999999),
            FullName = AskString("Enter full name: "),
            PhoneNumber = AskString("Enter phone (10 digits): "),
            Email = AskString("Enter email: "),
            Password = AskString("Enter password: "),
            IsActive = true,
            MaxDistance = AskOptionalDouble("Enter max distance (km, or press Enter for no limit): "),
            DeliveryType = AskEnum<DeliveryType>("Enter delivery type")
        };

        s_bl.Courier.AddCourier(s_currentUserId, newCourier);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("✅ Courier added successfully!");
        Console.ResetColor();
    }

    private static void UpdateCourier()
    {
        int courierId = AskInt("Enter courier ID to update: ", 1, int.MaxValue);
        var courier = s_bl.Courier.GetCourierDetails(s_currentUserId, courierId);
        
        Console.WriteLine("\nCurrent details:");
        Console.WriteLine(courier);
        
        Console.WriteLine("\nEnter new values (press Enter to keep current):");
        courier.FullName = AskOptionalString("Full name", courier.FullName);
        courier.PhoneNumber = AskOptionalString("Phone", courier.PhoneNumber);
        courier.Email = AskOptionalString("Email", courier.Email);
        
        s_bl.Courier.UpdateCourier(s_currentUserId, courier);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("✅ Courier updated successfully!");
        Console.ResetColor();
    }

    private static void DeleteCourier()
    {
        int courierId = AskInt("Enter courier ID to delete: ", 1, int.MaxValue);
        Console.Write("Are you sure? (yes/no): ");
        if (Console.ReadLine()?.ToLower() == "yes")
        {
            s_bl.Courier.DeleteCourier(s_currentUserId, courierId);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✅ Courier deleted successfully!");
            Console.ResetColor();
        }
    }

    private static void RunOrderManagement()
    {
        int choice = AskInt(
            "\n=== ORDER MANAGEMENT ===\n" +
            "1. View all orders\n" +
            "2. View order details\n" +
            "3. Add new order\n" +
            "4. Update order\n" +
            "5. Cancel order\n" +
            "6. View order summary\n" +
            "0. Back\n" +
            "Enter choice: ", 0, 6);

        try
        {
            switch (choice)
            {
                case 1:
                    ViewAllOrders();
                    break;
                case 2:
                    ViewOrderDetails();
                    break;
                case 3:
                    AddOrder();
                    break;
                case 4:
                    UpdateOrder();
                    break;
                case 5:
                    CancelOrder();
                    break;
                case 6:
                    ViewOrderSummary();
                    break;
            }
        }
        catch (BlException ex)
        {
            PrintException(ex);
        }
    }

    private static void ViewAllOrders()
    {
        Console.WriteLine("\n=== ALL ORDERS ===");
        var orders = s_bl.Order.GetOrderList(s_currentUserId);
        foreach (var order in orders)
        {
            Console.WriteLine(order);
        }
        Console.WriteLine($"\nTotal: {orders.Count()} orders");
    }

    private static void ViewOrderDetails()
    {
        int orderId = AskInt("Enter order ID: ", 1, int.MaxValue);
        var order = s_bl.Order.GetOrderDetails(s_currentUserId, orderId);
        Console.WriteLine("\n=== ORDER DETAILS ===");
        Console.WriteLine(order);
        
        if (order.Deliveries != null && order.Deliveries.Any())
        {
            Console.WriteLine("\nDelivery History:");
            foreach (var delivery in order.Deliveries)
            {
                Console.WriteLine($"  {delivery}");
            }
        }
    }

    private static void AddOrder()
    {
        Console.WriteLine("\n=== ADD NEW ORDER ===");
        var newOrder = new Order
        {
            OrderType = AskEnum<OrderType>("Enter order type"),
            Description = AskString("Enter description: "),
            Address = AskString("Enter address: "),
            CustomerName = AskString("Enter customer name: "),
            CustomerPhone = AskString("Enter customer phone: "),
            Volume = AskOptionalDouble("Enter package volume (m³, or press Enter to skip): "),
            Weight = AskOptionalDouble("Enter package weight (kg, or press Enter to skip): "),
            IsFragile = AskYesNo("Is package fragile? (y/n): ")
        };

        s_bl.Order.AddOrder(s_currentUserId, newOrder);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ Order created successfully! ID: {newOrder.Id}");
        Console.ResetColor();
    }

    private static void UpdateOrder()
    {
        int orderId = AskInt("Enter order ID to update: ", 1, int.MaxValue);
        var order = s_bl.Order.GetOrderDetails(s_currentUserId, orderId);
        
        Console.WriteLine("\nCurrent details:");
        Console.WriteLine(order);
        
        Console.WriteLine("\nEnter new values (press Enter to keep current):");
        order.Description = AskOptionalString("Description", order.Description);
        order.Address = AskOptionalString("Address", order.Address);
        order.CustomerName = AskOptionalString("Customer name", order.CustomerName);
        order.CustomerPhone = AskOptionalString("Customer phone", order.CustomerPhone);
        
        var volume = AskOptionalDouble("Volume (m³)", order.Volume);
        if (volume.HasValue) order.Volume = volume.Value;
        
        var weight = AskOptionalDouble("Weight (kg)", order.Weight);
        if (weight.HasValue) order.Weight = weight.Value;
        
        Console.Write($"Is fragile? (current: {order.IsFragile}, y/n or Enter to keep): ");
        string? fragileInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(fragileInput))
        {
            order.IsFragile = fragileInput.Trim().ToLower() is "y" or "yes";
        }
        
        s_bl.Order.UpdateOrder(s_currentUserId, order);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("✅ Order updated successfully!");
        Console.ResetColor();
    }

    private static void CancelOrder()
    {
        int orderId = AskInt("Enter order ID to cancel: ", 1, int.MaxValue);
        Console.Write("Are you sure? (yes/no): ");
        if (Console.ReadLine()?.ToLower() == "yes")
        {
            s_bl.Order.CancelOrder(s_currentUserId, orderId);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✅ Order cancelled successfully!");
            Console.ResetColor();
        }
    }

    private static void ViewOrderSummary()
    {
        Console.WriteLine("\n=== ORDER SUMMARY ===");
        var summary = s_bl.Order.GetOrderSummary(s_currentUserId);
        foreach (var kvp in summary.OrderBy(x => x.Key))
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }
    }

    private static void RunSystemConfiguration()
    {
        int choice = AskInt(
            "\n=== SYSTEM CONFIGURATION ===\n" +
            "1. View current configuration\n" +
            "2. Update configuration (full)\n" +
            "3. Get specific config variable\n" +
            "4. Set specific config variable\n" +
            "5. Advance clock\n" +
            "0. Back\n" +
            "Enter choice: ", 0, 5);

        try
        {
            switch (choice)
            {
                case 1:
                    ViewConfiguration();
                    break;
                case 2:
                    UpdateConfiguration();
                    break;
                case 3:
                    GetConfigVariable();
                    break;
                case 4:
                    SetConfigVariable();
                    break;
                case 5:
                    AdvanceClock();
                    break;
            }
        }
        catch (BlException ex)
        {
            PrintException(ex);
        }
    }

    private static void ViewConfiguration()
    {
        var config = s_bl.Admin.GetConfig(s_currentUserId);
        Console.WriteLine("\n=== CURRENT CONFIGURATION ===");
        Console.WriteLine($"Clock: {config.Clock}");
        Console.WriteLine($"Manager ID: {config.ManagerId}");
        Console.WriteLine($"Company Address: {config.CompanyAddress ?? "Not set"}");
        Console.WriteLine($"Max Delivery Distance: {config.MaxDeliveryDistance?.ToString() ?? "No limit"} km");
        Console.WriteLine($"Avg Speed Car: {config.AvgSpeedCar} km/h");
        Console.WriteLine($"Avg Speed Bike: {config.AvgSpeedBike} km/h");
        Console.WriteLine($"Avg Speed Bicycle: {config.AvgSpeedBicycle} km/h");
        Console.WriteLine($"Avg Speed On Foot: {config.AvgSpeedOnFoot} km/h");
        Console.WriteLine($"Order Taking Time: {config.OrderTakingTime}");
        Console.WriteLine($"Risk Range: {config.RiskRange}");
        Console.WriteLine($"Inactivity: {config.Inactivity}");
    }

    private static void UpdateConfiguration()
    {
        var config = s_bl.Admin.GetConfig(s_currentUserId);
        Console.WriteLine("\nEnter new values (press Enter to keep current):");
        
        config.CompanyAddress = AskOptionalString("Company Address", config.CompanyAddress);
        
        var maxDist = AskOptionalDouble("Max Delivery Distance (km)", config.MaxDeliveryDistance);
        if (maxDist.HasValue)
            config.MaxDeliveryDistance = maxDist.Value;
            
        config.AvgSpeedCar = AskOptionalDouble("Avg Speed Car (km/h)", config.AvgSpeedCar) ?? config.AvgSpeedCar;
        config.AvgSpeedBike = AskOptionalDouble("Avg Speed Bike (km/h)", config.AvgSpeedBike) ?? config.AvgSpeedBike;
        
        s_bl.Admin.SetConfig(s_currentUserId, config);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("✅ Configuration updated successfully!");
        Console.ResetColor();
    }

    private static void GetConfigVariable()
    {
        var configVar = AskEnum<ConfigVariable>("Select configuration variable to view");
        var value = s_bl.Admin.GetConfigVariable(s_currentUserId, configVar);
        Console.WriteLine($"\n{configVar} = {value}");
    }

    private static void SetConfigVariable()
    {
        var configVar = AskEnum<ConfigVariable>("Select configuration variable to set");
        Console.Write("Enter new value: ");
        string? input = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("❌ Value cannot be empty");
            return;
        }
        
        // Try to parse as appropriate type based on the variable
        object value;
        if (configVar == ConfigVariable.CompanyAddress)
        {
            value = input;
        }
        else if (configVar == ConfigVariable.RiskRange || configVar == ConfigVariable.MaxDeliveryRange || 
                 configVar == ConfigVariable.InactivityRange)
        {
            if (TimeSpan.TryParse(input, out TimeSpan timeValue))
                value = timeValue;
            else
            {
                Console.WriteLine("❌ Invalid TimeSpan format (use hh:mm:ss)");
                return;
            }
        }
        else
        {
            if (double.TryParse(input, out double doubleValue))
                value = doubleValue;
            else
            {
                Console.WriteLine("❌ Invalid number format");
                return;
            }
        }
        
        s_bl.Admin.SetConfigVariable(s_currentUserId, configVar, value);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ {configVar} updated successfully!");
        Console.ResetColor();
    }

    private static void AdvanceClock()
    {
        var timeUnit = AskEnum<TimeUnit>("Enter time unit to advance");
        s_bl.Admin.AdvanceClock(s_currentUserId, timeUnit);
        var newClock = s_bl.Admin.GetClock(s_currentUserId);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ Clock advanced! New time: {newClock}");
        Console.ResetColor();
    }

    private static void RunDatabaseManagement()
    {
        int choice = AskInt(
            "\n=== DATABASE MANAGEMENT ===\n" +
            "1. Initialize database (with sample data)\n" +
            "2. Reset database (clear all data)\n" +
            "0. Back\n" +
            "Enter choice: ", 0, 2);

        try
        {
            switch (choice)
            {
                case 1:
                    Console.Write("This will initialize the database with sample data. Continue? (yes/no): ");
                    if (Console.ReadLine()?.ToLower() == "yes")
                    {
                        s_bl.Admin.InitializeDB(s_currentUserId);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("✅ Database initialized successfully!");
                        Console.ResetColor();
                    }
                    break;
                case 2:
                    Console.Write("This will DELETE ALL DATA. Are you sure? (yes/no): ");
                    if (Console.ReadLine()?.ToLower() == "yes")
                    {
                        s_bl.Admin.ResetDB(s_currentUserId);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("✅ Database reset successfully!");
                        Console.ResetColor();
                    }
                    break;
            }
        }
        catch (BlException ex)
        {
            PrintException(ex);
        }
    }

    #endregion

    #region Courier Menu

    private static void RunCourierMenu()
    {
        while (true)
        {
            int choice = AskInt(
                "\n=== COURIER MENU ===\n" +
                "1. View my details\n" +
                "2. Update my details\n" +
                "3. View available orders\n" +
                "4. Select order for delivery\n" +
                "5. Finish current delivery\n" +
                "6. View my delivery history\n" +
                "0. Back\n" +
                "Enter choice: ", 0, 6);

            try
            {
                switch ((CourierMenu)choice)
                {
                    case CourierMenu.Back:
                        return;
                    case CourierMenu.ViewMyDetails:
                        ViewMyCourierDetails();
                        break;
                    case CourierMenu.UpdateMyDetails:
                        UpdateMyCourierDetails();
                        break;
                    case CourierMenu.ViewAvailableOrders:
                        ViewAvailableOrders();
                        break;
                    case CourierMenu.SelectOrderForDelivery:
                        SelectOrderForDelivery();
                        break;
                    case CourierMenu.FinishCurrentDelivery:
                        FinishCurrentDelivery();
                        break;
                    case CourierMenu.ViewMyHistory:
                        ViewMyHistory();
                        break;
                }
            }
            catch (BlException ex)
            {
                PrintException(ex);
            }

            Pause();
        }
    }

    private static void ViewMyCourierDetails()
    {
        var courier = s_bl.Courier.GetCourierDetails(s_currentUserId, s_currentUserId);
        Console.WriteLine("\n=== MY DETAILS ===");
        Console.WriteLine(courier);
        
        if (courier.CurrentOrder != null)
        {
            Console.WriteLine("\n📦 Current Order:");
            Console.WriteLine(courier.CurrentOrder);
        }
        else
        {
            Console.WriteLine("\n✅ No active delivery");
        }
    }

    private static void UpdateMyCourierDetails()
    {
        var courier = s_bl.Courier.GetCourierDetails(s_currentUserId, s_currentUserId);
        
        Console.WriteLine("\nEnter new values (press Enter to keep current):");
        courier.FullName = AskOptionalString("Full name", courier.FullName);
        courier.PhoneNumber = AskOptionalString("Phone", courier.PhoneNumber);
        courier.Email = AskOptionalString("Email", courier.Email);
        
        var maxDist = AskOptionalDouble("Max distance (km)", courier.MaxDistance);
        if (maxDist.HasValue)
            courier.MaxDistance = maxDist.Value;
        
        s_bl.Courier.UpdateCourier(s_currentUserId, courier);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("✅ Details updated successfully!");
        Console.ResetColor();
    }

    private static void ViewAvailableOrders()
    {
        Console.WriteLine("\n=== AVAILABLE ORDERS ===");
        var orders = s_bl.Order.GetOpenOrdersForCourier(s_currentUserId);
        
        if (!orders.Any())
        {
            Console.WriteLine("No available orders matching your criteria.");
            return;
        }
        
        foreach (var order in orders)
        {
            Console.WriteLine(order);
        }
        Console.WriteLine($"\nTotal: {orders.Count()} available orders");
    }

    private static void SelectOrderForDelivery()
    {
        int orderId = AskInt("Enter order ID to deliver: ", 1, int.MaxValue);
        s_bl.Order.SelectOrderForDelivery(s_currentUserId, orderId);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("✅ Order selected for delivery!");
        Console.ResetColor();
    }

    private static void FinishCurrentDelivery()
    {
        var courier = s_bl.Courier.GetCourierDetails(s_currentUserId, s_currentUserId);
        
        if (courier.CurrentOrder == null)
        {
            Console.WriteLine("❌ You don't have an active delivery.");
            return;
        }
        
        Console.WriteLine("\nCurrent delivery:");
        Console.WriteLine(courier.CurrentOrder);
        
        var finishType = AskEnum<DeliveryFinishType>("How did the delivery finish?");
        s_bl.Order.FinishDelivery(s_currentUserId, courier.CurrentOrder.DeliveryId, finishType);
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("✅ Delivery finished!");
        Console.ResetColor();
    }

    private static void ViewMyHistory()
    {
        Console.WriteLine("\n=== MY DELIVERY HISTORY ===");
        var history = s_bl.Order.GetClosedDeliveriesForCourier(s_currentUserId, s_currentUserId);
        
        if (!history.Any())
        {
            Console.WriteLine("No delivery history yet.");
            return;
        }
        
        foreach (var delivery in history)
        {
            Console.WriteLine(delivery);
        }
        Console.WriteLine($"\nTotal: {history.Count()} completed deliveries");
    }

    #endregion

    #region Helper Methods

    private static void ViewClock()
    {
        try
        {
            var clock = s_bl.Admin.GetClock(s_currentUserId);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n🕐 System Clock: {clock}");
            Console.ResetColor();
        }
        catch (BlException ex)
        {
            PrintException(ex);
        }
    }

    /// <summary>
    /// Prints exception information including exception type name, message, and inner exception details
    /// </summary>
    private static void PrintException(Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n❌ Exception Type: {ex.GetType().Name}");
        Console.WriteLine($"Message: {ex.Message}");
        
        if (ex.InnerException != null)
        {
            Console.WriteLine($"\nInner Exception Type: {ex.InnerException.GetType().Name}");
            Console.WriteLine($"Inner Exception Message: {ex.InnerException.Message}");
        }
        
        Console.ResetColor();
    }

    private static int AskInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"❌ Invalid input. Please enter a number between {min} and {max}.");
        }
    }

    private static string AskString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    private static string AskOptionalString(string prompt, string? current)
    {
        Console.Write($"{prompt} (current: \"{current ?? "empty"}\"): ");
        string? input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? (current ?? string.Empty) : input.Trim();
    }

    private static double? AskOptionalDouble(string prompt, double? current = null)
    {
        while (true)
        {
            string display = current?.ToString() ?? "not set";
            Console.Write($"{prompt} (current: {display}, or press Enter to skip): ");
            string? input = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(input))
                return current;
                
            if (double.TryParse(input, out double value))
                return value;
                
            Console.WriteLine("❌ Invalid number.");
        }
    }

    private static T AskEnum<T>(string prompt) where T : struct, Enum
    {
        var values = Enum.GetValues<T>();
        Console.WriteLine($"\n{prompt}:");
        for (int i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {values[i]}");
        }
        
        int choice = AskInt("Enter choice: ", 1, values.Length);
        return values[choice - 1];
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }

    private static bool AskYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
                return false;
            
            string normalized = input.Trim().ToLowerInvariant();
            if (normalized is "y" or "yes")
                return true;
            if (normalized is "n" or "no")
                return false;
            
            Console.WriteLine("❌ Invalid input. Please enter y or n.");
        }
    }

    #endregion
}
