using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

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

    // Stage 7 - ObserverMutex for each observer
    private readonly Helpers.ObserverMutex _configMutex = new();
    private readonly Helpers.ObserverMutex _clockMutex = new();
    private readonly Helpers.ObserverMutex _simulatorStateMutex = new();
    private readonly Helpers.ObserverMutex _orderSummaryMutex = new();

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

    /// <summary>
    /// Simulator interval in minutes.
    /// </summary>
    public int SimulatorInterval
    {
        get { return (int)GetValue(SimulatorIntervalProperty); }
        set { SetValue(SimulatorIntervalProperty, value); }
    }

    public static readonly DependencyProperty SimulatorIntervalProperty =
        DependencyProperty.Register("SimulatorInterval", typeof(int), typeof(AdminMainWindow), new PropertyMetadata(1));

    /// <summary>
    /// Indicates if simulator is currently running.
    /// </summary>
    public bool IsSimulatorRunning
    {
        get { return (bool)GetValue(IsSimulatorRunningProperty); }
        set { SetValue(IsSimulatorRunningProperty, value); }
    }

    public static readonly DependencyProperty IsSimulatorRunningProperty =
        DependencyProperty.Register("IsSimulatorRunning", typeof(bool), typeof(AdminMainWindow), 
            new PropertyMetadata(false, OnIsSimulatorRunningChanged));

    private static void OnIsSimulatorRunningChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AdminMainWindow window)
        {
            window.OnPropertyChanged(nameof(SimulatorButtonContent));
        }
    }

    /// <summary>
    /// Button content text based on simulator state.
    /// </summary>
    public string SimulatorButtonContent => IsSimulatorRunning ? "? Stop Simulator" : "? Start Simulator";

    #endregion

    #region Regular Properties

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
        UpdateSimulatorState();

        Loaded += AdminMainWindow_Loaded;
        Closed += AdminMainWindow_Closed;
    }

    private void AdminMainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        RegisterObservers();
    }

    private void AdminMainWindow_Closed(object? sender, EventArgs e)
    {
        // Ensure simulator is stopped when window closes
        if (IsSimulatorRunning)
        {
            try
            {
                s_bl.Admin.StopSimulator();
            }
            catch
            {
                // Suppress errors during shutdown
            }
        }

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
            s_bl.Admin.AddSimulatorStateObserver(UpdateSimulatorState);
            s_bl.Order.AddObserver(LoadOrderSummary); // Register for order list changes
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
            s_bl.Admin.RemoveSimulatorStateObserver(UpdateSimulatorState);
            s_bl.Order.RemoveObserver(LoadOrderSummary); // Unregister from order list changes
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
        // Note: Both config and clock observers call this method,
        // so we use ONE mutex to handle both
        if (_configMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                Config = s_bl.Admin.GetConfig(AppConstants.TEMP_ADMIN_ID);
            }
            catch (BO.BlException)
            {
                ShowError("Configuration Load Failed", 
                    "Unable to load system configuration. Please restart the application.");
            }

            if (await _configMutex.UnsetLoadInProgressAndCheckRestartRequested())
                LoadConfig();
        });
    }

    /// <summary>
    /// Loads order summary statistics.
    /// </summary>
    private void LoadOrderSummary()
    {
        if (_orderSummaryMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        Dispatcher.BeginInvoke(async () =>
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

                OrderSummary = summary.ToList();
            }
            catch (BO.BlException)
            {
                ShowError("Summary Load Failed", 
                    "Unable to load order summary. The data will refresh automatically when available.");
            }

            if (await _orderSummaryMutex.UnsetLoadInProgressAndCheckRestartRequested())
                LoadOrderSummary();
        });
    }

    private void UpdateSimulatorState()
    {
        if (_simulatorStateMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                IsSimulatorRunning = s_bl.Admin.IsSimulatorRunning();
            }
            catch
            {
                // Suppress errors during update
            }

            if (await _simulatorStateMutex.UnsetLoadInProgressAndCheckRestartRequested())
                UpdateSimulatorState();
        });
    }

    #endregion

    #region Database Management

    private void ResetDB_Click(object sender, RoutedEventArgs e)
    {
        if (IsSimulatorRunning)
        {
            MessageBox.Show(
                "Cannot reset database while simulator is running. Please stop the simulator first.",
                "Operation Not Available",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show(
            "This will DELETE ALL DATA from the database.\n\nAre you sure you want to continue?",
            "Confirm Database Reset",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            s_bl.Admin.ResetDB(AppConstants.TEMP_ADMIN_ID);
            MessageBox.Show(
                "Database has been reset successfully.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (BO.BlException)
        {
            ShowError("Failed to Reset Database", 
                "An error occurred while resetting the database. Please try again or contact support.");
        }
    }

    private void InitDB_Click(object sender, RoutedEventArgs e)
    {
        if (IsSimulatorRunning)
        {
            MessageBox.Show(
                "Cannot initialize database while simulator is running. Please stop the simulator first.",
                "Operation Not Available",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show(
            "This will initialize the database with sample data.\n\nAre you sure you want to continue?",
            "Confirm Database Initialization",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            s_bl.Admin.InitializeDB(AppConstants.TEMP_ADMIN_ID);
            MessageBox.Show(
                "Database has been initialized successfully.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (BO.BlException)
        {
            ShowError("Failed to Initialize Database", 
                "An error occurred while initializing the database. Please try again or contact support.");
        }
    }

    #endregion

    #region Clock Management

    private void ResetClock_Click(object sender, RoutedEventArgs e)
    {
        if (IsSimulatorRunning)
        {
            MessageBox.Show(
                "Cannot reset clock while simulator is running. Please stop the simulator first.",
                "Operation Not Available",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        try
        {
            var newConfig = new BO.Config
            {
                Clock = DateTime.Now,
                ManagerId = Config.ManagerId,
                ManagerPassword = Config.ManagerPassword,
                CompanyAddress = Config.CompanyAddress,
                Latitude = Config.Latitude,
                Longitude = Config.Longitude,
                MaxDeliveryDistance = Config.MaxDeliveryDistance,
                AvgSpeedCar = Config.AvgSpeedCar,
                AvgSpeedBike = Config.AvgSpeedBike,
                AvgSpeedBicycle = Config.AvgSpeedBicycle,
                AvgSpeedOnFoot = Config.AvgSpeedOnFoot,
                OrderTakingTime = Config.OrderTakingTime,
                RiskRange = Config.RiskRange,
                Inactivity = Config.Inactivity
            };
            s_bl.Admin.SetConfig(AppConstants.TEMP_ADMIN_ID, newConfig);
            MessageBox.Show(
                "Clock has been reset to current time.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (BO.BlException)
        {
            ShowError("Failed to Reset Clock", 
                "Unable to reset the system clock. Please try again.");
        }
    }

    private void AdvanceMinutes_Click(object sender, RoutedEventArgs e)
    {
        if (IsSimulatorRunning)
        {
            MessageBox.Show(
                "Cannot advance clock manually while simulator is running. Please stop the simulator first.",
                "Operation Not Available",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        try
        {
            s_bl.Admin.AdvanceClock(AppConstants.TEMP_ADMIN_ID, BO.TimeUnit.Minute);
        }
        catch (BO.BlException)
        {
            ShowError("Failed to Advance Clock", 
                "Unable to advance the system clock. Please check configuration and try again.");
        }
    }

    private void AdvanceHours_Click(object sender, RoutedEventArgs e)
    {
        if (IsSimulatorRunning)
        {
            MessageBox.Show(
                "Cannot advance clock manually while simulator is running. Please stop the simulator first.",
                "Operation Not Available",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        try
        {
            s_bl.Admin.AdvanceClock(AppConstants.TEMP_ADMIN_ID, BO.TimeUnit.Hour);
        }
        catch (BO.BlException)
        {
            ShowError("Failed to Advance Clock", 
                "Unable to advance the system clock. Please check configuration and try again.");
        }
    }

    private void AdvanceDays_Click(object sender, RoutedEventArgs e)
    {
        if (IsSimulatorRunning)
        {
            MessageBox.Show(
                "Cannot advance clock manually while simulator is running. Please stop the simulator first.",
                "Operation Not Available",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        try
        {
            s_bl.Admin.AdvanceClock(AppConstants.TEMP_ADMIN_ID, BO.TimeUnit.Day);
        }
        catch (BO.BlException)
        {
            ShowError("Failed to Advance Clock", 
                "Unable to advance the system clock. Please check configuration and try again.");
        }
    }

    private void AdvanceMonths_Click(object sender, RoutedEventArgs e)
    {
        if (IsSimulatorRunning)
        {
            MessageBox.Show(
                "Cannot advance clock manually while simulator is running. Please stop the simulator first.",
                "Operation Not Available",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        try
        {
            s_bl.Admin.AdvanceClock(AppConstants.TEMP_ADMIN_ID, BO.TimeUnit.Month);
        }
        catch (BO.BlException)
        {
            ShowError("Failed to Advance Clock", 
                "Unable to advance the system clock. Please check configuration and try again.");
        }
    }

    private void AdvanceYears_Click(object sender, RoutedEventArgs e)
    {
        if (IsSimulatorRunning)
        {
            MessageBox.Show(
                "Cannot advance clock manually while simulator is running. Please stop the simulator first.",
                "Operation Not Available",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        try
        {
            s_bl.Admin.AdvanceClock(AppConstants.TEMP_ADMIN_ID, BO.TimeUnit.Year);
        }
        catch (BO.BlException)
        {
            ShowError("Failed to Advance Clock", 
                "Unable to advance the system clock. Please check configuration and try again.");
        }
    }

    #endregion

    #region Configuration Management

    private void SaveConfig_Click(object sender, RoutedEventArgs e)
    {
        // Check for validation errors before saving
        var validationErrors = GetValidationErrors(this);
        if (validationErrors.Any())
        {
            string errorMessage = "Please correct the following validation errors:\n\n" +
                                  string.Join("\n", validationErrors);
            MessageBox.Show(
                errorMessage,
                "Validation Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            return;
        }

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
                s_bl.Admin.StopSimulator();
                MessageBox.Show(
                    "Simulator stopped successfully.",
                    "Simulator",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                if (SimulatorInterval <= 0)
                {
                    MessageBox.Show(
                        "Please enter a valid interval (positive number).",
                        "Invalid Interval",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                s_bl.Admin.StartSimulator(SimulatorInterval);
                MessageBox.Show(
                    $"Simulator started with interval of {SimulatorInterval} minute(s).",
                    "Simulator",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
        catch (BO.BlInvalidOperationException ex)
        {
            ShowError("Simulator Error", ex.Message);
        }
        catch (BO.BlException ex)
        {
            ShowError("Simulator Error", $"Failed to toggle simulator: {ex.Message}");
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
        catch (Exception)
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

    /// <summary>
    /// Recursively checks if any element in the visual tree has validation errors.
    /// </summary>
    private static bool HasValidationErrors(DependencyObject obj)
    {
        if (obj == null)
            return false;

        // Check if current element has validation errors
        if (Validation.GetHasError(obj))
            return true;

        // Check all children
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
        {
            var child = VisualTreeHelper.GetChild(obj, i);
            if (HasValidationErrors(child))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Collects all validation error messages from the visual tree.
    /// </summary>
    private static List<string> GetValidationErrors(DependencyObject obj)
    {
        var errors = new List<string>();
        
        if (obj == null)
            return errors;

        // Check if current element has validation errors
        if (Validation.GetHasError(obj))
        {
            var validationErrors = Validation.GetErrors(obj);
            foreach (ValidationError error in validationErrors)
            {
                // Try to get the property name from the binding
                string propertyName = "Unknown field";
                if (obj is FrameworkElement element)
                {
                    // Try to get a more user-friendly name
                    if (element.Parent is StackPanel parent)
                    {
                        // Look for the TextBlock label above this control
                        var index = parent.Children.IndexOf(element);
                        if (index > 0 && parent.Children[index - 1] is TextBlock label)
                        {
                            propertyName = label.Text.TrimEnd(':');
                        }
                    }
                }

                errors.Add($"• {propertyName}: {error.ErrorContent}");
            }
        }

        // Check all children
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
        {
            var child = VisualTreeHelper.GetChild(obj, i);
            errors.AddRange(GetValidationErrors(child));
        }

        return errors;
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
