using System;
using System.Globalization;
using Dal;
using DalApi;
using DalList;

namespace DalTest;

internal static class Program
{
    private static IOrder? s_dalOrder = new OrderImplementation();
    private static ICourier? s_dalCourier = new CourierImplementation();
    private static IDelivery? s_dalDelivery = new DeliveryImplementation();
    private static IConfig? s_dalConfig = new ConfigImplementation();

    private enum MainMenu
    {
        Exit = 0,
        Config = 1,
        Orders = 2,
        Deliveries = 3,
        Couriers = 4
    }

    private enum ConfigMenu
    {
        Back = 0,
        ShowClock = 1,
        ResetConfig = 2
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

    private static void Main()
    {
        while (true)
        {
            try
            {
                int choice = AskInt(
                    "Main Menu:\n" +
                    "1. Configuration (Config)\n" +
                    "2. Orders\n" +
                    "3. Deliveries\n" +
                    "4. Couriers\n" +
                    "0. Exit\n" +
                    "Enter choice: ", 0, 4);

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
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private static void RunConfigMenu()
    {
        while (true)
        {
            try
            {
                int choice = AskInt(
                    "Config Menu:\n" +
                    "1. Show system clock\n" +
                    "2. Reset config\n" +
                    "0. Back\n" +
                    "Enter choice: ", 0, 2);

                switch ((ConfigMenu)choice)
                {
                    case ConfigMenu.Back:
                        return;

                    case ConfigMenu.ShowClock:
                        Console.WriteLine("Clock: " + DataSource.Config.Clock.ToString("dd/MM/yyyy HH:mm:ss"));
                        Pause();
                        break;

                    case ConfigMenu.ResetConfig:
                        try
                        {
                            // as in the PDF: s_dalConfig.ResetConfig();
                            s_dalConfig!.ResetConfig();
                        }
                        catch
                        {
                            // fallback to real config object
                            DataSource.Config.Reset();
                        }
                        Console.WriteLine("Configuration was reset.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                Pause();
            }
        }
    }

    private static void RunEntityMenu(string entity)
    {
        while (true)
        {
            try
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
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                Pause();
            }
        }
    }

    private static void DoCreate(string entity)
    {
        int id = AskInt("Enter ID: ", 1, int.MaxValue);

        if (entity == "Order")
        {
            var o = new DO.Order { Id = id };
            s_dalOrder!.Create(o);
            Console.WriteLine("Order created.");
        }
        else if (entity == "Delivery")
        {
            var d = new DO.Delivery { Id = id };
            s_dalDelivery!.Create(d);
            Console.WriteLine("Delivery created.");
        }
        else if (entity == "Courier")
        {
            var c = new DO.Courier { Id = id };
            s_dalCourier!.Create(c);
            Console.WriteLine("Courier created.");
        }
    }

    private static void DoRead(string entity)
    {
        int id = AskInt("Enter ID to read: ", 1, int.MaxValue);

        if (entity == "Order")
        {
            var o = s_dalOrder!.Read(id);
            Console.WriteLine(o == null ? "Not found." : o.ToString());
        }
        else if (entity == "Delivery")
        {
            var d = s_dalDelivery!.Read(id);
            Console.WriteLine(d == null ? "Not found." : d.ToString());
        }
        else if (entity == "Courier")
        {
            var c = s_dalCourier!.Read(id);
            Console.WriteLine(c == null ? "Not found." : c.ToString());
        }
    }

    private static void DoReadAll(string entity)
    {
        if (entity == "Order")
        {
            foreach (var o in s_dalOrder!.ReadAll())
                Console.WriteLine(o);
        }
        else if (entity == "Delivery")
        {
            foreach (var d in s_dalDelivery!.ReadAll())
                Console.WriteLine(d);
        }
        else if (entity == "Courier")
        {
            foreach (var c in s_dalCourier!.ReadAll())
                Console.WriteLine(c);
        }
    }

    private static void DoUpdate(string entity)
    {
        int id = AskInt("Enter ID to update: ", 1, int.MaxValue);

        if (entity == "Order")
        {
            var o = new DO.Order { Id = id };
            s_dalOrder!.Update(o);
            Console.WriteLine("Order updated.");
        }
        else if (entity == "Delivery")
        {
            var d = new DO.Delivery { Id = id };
            s_dalDelivery!.Update(d);
            Console.WriteLine("Delivery updated.");
        }
        else if (entity == "Courier")
        {
            var c = new DO.Courier { Id = id };
            s_dalCourier!.Update(c);
            Console.WriteLine("Courier updated.");
        }
    }

    private static void DoDelete(string entity)
    {
        int id = AskInt("Enter ID to delete: ", 1, int.MaxValue);

        if (entity == "Order")
            s_dalOrder!.Delete(id);
        else if (entity == "Delivery")
            s_dalDelivery!.Delete(id);
        else if (entity == "Courier")
            s_dalCourier!.Delete(id);

        Console.WriteLine("Deleted.");
    }

    private static void DoDeleteAll(string entity)
    {
        if (entity == "Order")
            s_dalOrder!.DeleteAll();
        else if (entity == "Delivery")
            s_dalDelivery!.DeleteAll();
        else if (entity == "Courier")
            s_dalCourier!.DeleteAll();

        Console.WriteLine("All items deleted.");
    }

    private static void DoCount(string entity)
    {
        if (entity == "Order")
            Console.WriteLine("Orders count: " + s_dalOrder!.ReadAll().Count);
        else if (entity == "Delivery")
            Console.WriteLine("Deliveries count: " + s_dalDelivery!.ReadAll().Count);
        else if (entity == "Courier")
            Console.WriteLine("Couriers count: " + s_dalCourier!.ReadAll().Count);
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
