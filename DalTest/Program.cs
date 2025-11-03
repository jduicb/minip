namespace DalTest;
using Dal;
using DalApi;
using System;
using System.Globalization;
using System.Linq;

internal class Program
{
    static readonly IDal s_dal = new DalList();

    private enum MainMenu
    {
        Exit = 0,
        Config = 1,
        Orders = 2,
        Deliveries = 3,
        Couriers = 4,
        ResetDatabase = 5
    }

    private enum ConfigMenu
    {
        Back = 0,
        ResetConfig = 1,
        ResetDatabase = 2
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
                "5. Reset database\n" +
                "0. Exit\n" +
                "Enter choice: ", 0, 5);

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
                case MainMenu.ResetDatabase:
                    ConfirmAndResetDatabase();
                    break;
            }
        }
    }

    private static void ConfirmAndResetDatabase()
    {
        Console.Write("Are you sure you want to reset the database? (y/n): ");
        string? answer = Console.ReadLine();
        if (string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase))
        {
            s_dal.ResetDB();
            Console.WriteLine("Database reset and initialized successfully!");
        }
        Pause();
    }

    private static void RunConfigMenu()
    {
        while (true)
        {
            int choice = AskInt(
                "Config Menu:\n" +
                "1. Reset configuration\n" +
                "2. Reset database\n" +
                "0. Back\n" +
                "Enter choice: ", 0, 2);

            switch ((ConfigMenu)choice)
            {
                case ConfigMenu.Back:
                    return;

                case ConfigMenu.ResetConfig:
                    if (s_dal!.Config != null)
                    {
                        try
                        {
                            s_dal!.Config.Reset();
                            Console.WriteLine("Configuration was reset.");
                        }
                        catch
                        {
                            Console.WriteLine("Config reset is not implemented in IConfig.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Config object is not available.");
                    }

                    Pause();
                    break;

                case ConfigMenu.ResetDatabase:
                    s_dal.ResetDB();
                    Console.WriteLine("Database was reset.");
                    Pause();
                    break;
            }
        }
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
            int id = AskInt("Enter courier ID: ", 1, int.MaxValue);
            string name = AskString("Enter courier name: ");
            string phone = AskString("Enter courier phone: ");
            string email = AskString("Enter courier email: ");

            // Courier IDs remain manually assigned per project decision.
            var c = new DO.Courier
            {
                Id = id,
                FullName = name,
                PhoneNumber = phone,
                Email = email,
                Password = "",
                Active = true,
                MaxDistance = null,
                TypeOfVehicle = DO.VehicleType.Car,
                StartToWork = s_dal!.Config.Clock
            };

            s_dal!.Courier!.Create(c);
            Console.WriteLine("Courier created.");
        }
    }

    private static void DoRead(string entity)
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
        int id = AskInt("Enter ID to update: ", 1, int.MaxValue);

        if (entity == "Order")
        {
            var o = new DO.Order { Id = id };
            s_dal!.Order!.Update(o);
            Console.WriteLine("Order updated.");
        }
        else if (entity == "Delivery")
        {
            var d = new DO.Delivery { Id = id };
            s_dal!.Delivery!.Update(d);
            Console.WriteLine("Delivery updated.");
        }
        else
        {
            var c = new DO.Courier { Id = id };
            s_dal!.Courier!.Update(c);
            Console.WriteLine("Courier updated.");
        }
    }

    private static void DoDelete(string entity)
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

    private static string AskString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    private static DateTime AskDateTime(string prompt)
    {
        Console.Write(prompt);
        string? s = Console.ReadLine();
        if (DateTime.TryParseExact(s, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime dt))
            return dt;
        throw new FormatException("Invalid date/time format.");
    }

    private static void Pause()
    {
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }
}
