using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;

namespace PL.Admin;

/// <summary>
/// Main admin window providing system management capabilities.
/// Allows database reset/init, clock management, configuration updates,
/// simulator control, and access to courier/order management screens.
/// </summary>
public partial class AdminMainWindow : Window, INotifyPropertyChanged
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
    private static AdminMainWindow? s_instance;

    #region INotifyPropertyChanged

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    #endregion

    #region Dependency Properties

    /// <summary>
    /// Current system configuration.
    /// </summary>
    public BO.Config Config
    {
        get { return (BO.Config)GetValue(ConfigProperty); }
        set { SetValue(ConfigProperty, value); }
    }

    public static readonly DependencyProperty ConfigProperty =
        DependencyProperty.Register("Config", typeof(BO.Config), typeof(AdminMainWindow));

    /// <summary>
    /// Order summary for status grid.
    /// </summary>
    public IEnumerable<OrderStatusSummary> OrderSummary
    {
        get { return (IEnumerable<OrderStatusSummary>)GetValue(OrderSummaryProperty); }
        set { SetValue(OrderSummaryProperty, value); }
    }

    public static readonly DependencyProperty OrderSummaryProperty =
        DependencyProperty.Register("OrderSummary", typeof(IEnumerable<OrderStatusSummary>), typeof(AdminMainWindow));

    #endregion

    #region Regular Properties

    /// <summary>
    /// Simulator interval in minutes.
    /// </summary>
    public int SimulatorInterval { get; set; } = 1;

    /// <summary>
    /// Indicates if simulator is currently running.
    /// </summary>
    private bool _isSimulatorRunning;
    public bool IsSimulatorRunning
    {
        get => _isSimulatorRunning;
        set
        {
            _isSimulatorRunning = value;
            OnPropertyChanged(nameof(IsSimulatorRunning));
            OnPropertyChanged(nameof(SimulatorButtonContent));
        }
    }

    public string SimulatorButtonContent => IsSimulatorRunning ? "? Stop Simulator" : "? Start Simulator";

    /// <summary>
    /// Currently selected order summary item.
    /// </summary>
    private OrderStatusSummary? _selectedOrderSummary;
    public OrderStatusSummary? SelectedOrderSummary
    {
        get => _selectedOrderSummary;
        set
        {
            _selectedOrderSummary = value;
            OnPropertyChanged(nameof(SelectedOrderSummary));
        }
    }

    #endregion

    /// <summary>
    /// Shows the singleton instance of the admin window.
    /// </summary>
    public static void ShowInstance()
    {
        if (s_instance == null || !s_instance.IsLoaded)
        {
            s_instance = new AdminMainWindow();
            s_instance.Show();
        }
        else
        {
            s_instance.Activate();
            s_instance.Focus();
        }
    }

    /// <summary>
    /// Initializes the admin window.
    /// </summary>
    private AdminMainWindow()
    {
        InitializeComponent();
        LoadConfig();
        LoadOrderSummary();

        Loaded += AdminMainWindow_Loaded;
        Closed += AdminMainWindow_Closed;
    }

    private void AdminMainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        RegisterObservers();
    }

    private void AdminMainWindow_Closed(object? sender, EventArgs e)
    {
        UnregisterObservers();
        s_instance = null;
    }

    #region Observer Management

    private void RegisterObservers()
    {
        try
        {
            s_bl.Admin.AddConfigObserver(LoadConfig);
            s_bl.Admin.AddClockObserver(LoadConfig);
            s_bl.Order.AddObserver(LoadOrderSummary);
        }
        catch
        {
            // Suppress registration errors
        }
    }

    private void UnregisterObservers()
    {
        try
        {
            s_bl.Admin.RemoveConfigObserver(LoadConfig);
            s_bl.Admin.RemoveClockObserver(LoadConfig);
            s_bl.Order.RemoveObserver(LoadOrderSummary);
        }
        catch
        {
            // Suppress cleanup errors
        }
    }

    #endregion

    #region Data Loading

    /// <summary>
    /// Loads configuration from BL.
    /// </summary>
    private void LoadConfig()
    {
        try
        {
            if (Dispatcher.CheckAccess())
            {
                Config = s_bl.Admin.GetConfig(AppConstants.TEMP_ADMIN_ID);
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    Config = s_bl.Admin.GetConfig(AppConstants.TEMP_ADMIN_ID);
                });
            }
        }
        catch (BO.BlException)
        {
            ShowError("Configuration Load Failed", 
                "Unable to load system configuration. Please restart the application.");
        }
    }

    /// <summary>
    /// Loads order summary statistics.
    /// </summary>
    private void LoadOrderSummary()
    {
        try
        {
            var orders = s_bl.Order.GetOrderList(AppConstants.TEMP_ADMIN_ID);
            var config = s_bl.Admin.GetConfig(AppConstants.TEMP_ADMIN_ID);

            var summary = from order in orders
                          group order by new { order.OrderStatus, order.ScheduleStatus } into g
                          select new OrderStatusSummary
                          {
                              OrderStatus = g.Key.OrderStatus,
                              ScheduleStatus = g.Key.ScheduleStatus,
                              Count = g.Count()
                          };

            if (Dispatcher.CheckAccess())
            {
                OrderSummary = summary.ToList();
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    OrderSummary = summary.ToList();
                });
            }
        }
        catch (BO.BlException)
        {
            ShowError("Summary Load Failed", 
                "Unable to load order summary. The data will refresh automatically when available.");
        }
    }

    #endregion

    #region Database Management

    private void ResetDB_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            "This will DELETE ALL DATA from the database.\n\nAre you absolutely sure?",
            "Confirm Database Reset",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            s_bl.Admin.ResetDB(AppConstants.TEMP_ADMIN_ID);
            MessageBox.Show(
                "Database reset successfully.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (BO.BlException)
        {
            ShowError("Database Reset Failed", 
                "An error occurred while resetting the database. Please try again or contact support.");
        }
    }

    private void InitDB_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            "This will initialize the database with sample data.\n\nContinue?",
            "Confirm Database Initialization",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            s_bl.Admin.InitializeDB(AppConstants.TEMP_ADMIN_ID);
            MessageBox.Show(
                "Database initialized successfully.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (BO.BlException)
        {
            ShowError("Database Initialization Failed", 
                "An error occurred while initializing the database. Please try again or contact support.");
        }
    }

    #endregion

    #region Clock Management

    private void ResetClock_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var newConfig = Config;
            newConfig.Clock = DateTime.Now;
            s_bl.Admin.SetConfig(AppConstants.TEMP_ADMIN_ID, newConfig);
            MessageBox.Show(
                "Clock reset to current time.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (BO.BlException)
        {
            ShowError("Clock Reset Failed", 
                "Unable to reset the system clock. Please try again.");
        }
    }

    private void AdvanceMinutes_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Admin.AdvanceClock(AppConstants.TEMP_ADMIN_ID, BO.TimeUnit.Minute);
        }
        catch (BO.BlException)
        {
            ShowError("Clock Update Failed", 
                "Unable to advance the system clock. Please check configuration and try again.");
        }
    }

    private void AdvanceHours_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Admin.AdvanceClock(AppConstants.TEMP_ADMIN_ID, BO.TimeUnit.Hour);
        }
        catch (BO.BlException)
        {
            ShowError("Clock Update Failed", 
                "Unable to advance the system clock. Please check configuration and try again.");
        }
    }

    private void AdvanceDays_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Admin.AdvanceClock(AppConstants.TEMP_ADMIN_ID, BO.TimeUnit.Day);
        }
        catch (BO.BlException)
        {
            ShowError("Clock Update Failed", 
                "Unable to advance the system clock. Please check configuration and try again.");
        }
    }

    #endregion

    #region Configuration Management

    private void SaveConfig_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Admin.SetConfig(AppConstants.TEMP_ADMIN_ID, Config);
            MessageBox.Show(
                "Configuration saved successfully.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (BO.BlInvalidArgumentException)
        {
            ShowError("Invalid Configuration", 
                "Some configuration values are invalid. Please check your entries and try again.");
        }
        catch (BO.BlException)
        {
            ShowError("Configuration Save Failed", 
                "Unable to save the configuration. Please check your entries and try again.");
        }
    }

    #endregion

    #region Simulator Management

    private void ToggleSimulator_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (IsSimulatorRunning)
            {
                // Stop simulator (will be implemented in Stage 7)
                IsSimulatorRunning = false;
                MessageBox.Show(
                    "Simulator stopped.",
                    "Simulator",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                // Start simulator (will be implemented in Stage 7)
                IsSimulatorRunning = true;
                MessageBox.Show(
                    $"Simulator started with interval: {SimulatorInterval} minute(s).",
                    "Simulator",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
        catch (Exception)
        {
            ShowError("Simulator Error", 
                "An error occurred while controlling the simulator. Please try again.");
            IsSimulatorRunning = false;
        }
    }

    #endregion

    #region Navigation

    private void ManageCouriers_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Courier.CourierListWindow.ShowInstance();
        }
        catch (Exception)
        {
            ShowError("Navigation Error", 
                "Unable to open courier management screen. Please try again.");
        }
    }

    private void ManageOrders_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Order.OrderListWindow.ShowInstance();
        }
        catch (Exception)
        {
            ShowError("Navigation Error", 
                "Unable to open order management screen. Please try again.");
        }
    }

    #endregion

    #region Order Summary Navigation

    private void OrderSummary_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (SelectedOrderSummary is null)
            return;

        try
        {
            Order.OrderListWindow.ShowInstance(
                SelectedOrderSummary.OrderStatus,
                SelectedOrderSummary.ScheduleStatus);
        }
        catch (Exception ex)
        {
            ShowError("Failed to Open Filtered Orders", 
                "An error occurred while opening the order list. Please try again.");
        }
    }

    #endregion

    #region Helper Methods

    private void ShowError(string title, string message)
    {
        if (Dispatcher.CheckAccess())
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }
        else
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }
    }

    #endregion
}

/// <summary>
/// Helper class for order summary display.
/// </summary>
public class OrderStatusSummary
{
    public BO.OrderStatus OrderStatus { get; set; }
    public BO.ScheduleStatus ScheduleStatus { get; set; }
    public int Count { get; set; }

    public override string ToString() =>
        $"{OrderStatus} - {ScheduleStatus}: {Count}";
}
