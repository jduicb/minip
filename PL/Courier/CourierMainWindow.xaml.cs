using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;

namespace PL.Courier;

/// <summary>
/// Main dashboard window for courier users.
/// Displays personal statistics, current delivery, and available orders.
/// </summary>
public partial class CourierMainWindow : Window, INotifyPropertyChanged
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
    private readonly int _courierId;
    private System.Threading.Timer? _clockTimer;

    // Stage 7 - ObserverMutex for each observer
    private readonly Helpers.ObserverMutex _courierDetailsMutex = new();
    private readonly Helpers.ObserverMutex _availableOrdersMutex = new();
    private readonly Helpers.ObserverMutex _clockMutex = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    #region Properties

    private BO.Courier? _courierDetails;
    /// <summary>
    /// Full courier details including statistics and current order.
    /// </summary>
    public BO.Courier? CourierDetails
    {
        get => _courierDetails;
        set
        {
            _courierDetails = value;
            OnPropertyChanged(nameof(CourierDetails));
        }
    }

    private IEnumerable<BO.OpenOrderInList>? _availableOrders;
    /// <summary>
    /// List of orders available for this courier to pick up.
    /// </summary>
    public IEnumerable<BO.OpenOrderInList>? AvailableOrders
    {
        get => _availableOrders;
        set
        {
            _availableOrders = value;
            OnPropertyChanged(nameof(AvailableOrders));
        }
    }

    private BO.OpenOrderInList? _selectedOrder;
    /// <summary>
    /// Currently selected order from the available list.
    /// </summary>
    public BO.OpenOrderInList? SelectedOrder
    {
        get => _selectedOrder;
        set
        {
            _selectedOrder = value;
            OnPropertyChanged(nameof(SelectedOrder));
        }
    }

    private DateTime _currentTime;
    /// <summary>
    /// Current system time (from BL clock).
    /// </summary>
    public DateTime CurrentTime
    {
        get => _currentTime;
        set
        {
            _currentTime = value;
            OnPropertyChanged(nameof(CurrentTime));
        }
    }

    #endregion

    /// <summary>
    /// Initializes a new instance of the courier main window.
    /// </summary>
    /// <param name="courierId">ID of the courier user.</param>
    public CourierMainWindow(int courierId)
    {
        _courierId = courierId;

        InitializeComponent();

        LoadCourierDetails();
        LoadAvailableOrders();
        UpdateCurrentTime();

        Loaded += CourierMainWindow_Loaded;
        Closed += CourierMainWindow_Closed;
    }

    private void CourierMainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        RegisterObservers();
        StartClockTimer();
    }

    private void CourierMainWindow_Closed(object? sender, EventArgs e)
    {
        UnregisterObservers();
        StopClockTimer();
    }

    #region Observer Management

    private void RegisterObservers()
    {
        try
        {
            s_bl.Courier.AddObserver(_courierId, LoadCourierDetails);
            s_bl.Order.AddObserver(LoadAvailableOrders);
            s_bl.Admin.AddClockObserver(UpdateCurrentTime);
        }
        catch
        {
            // Suppress errors during registration
        }
    }

    private void UnregisterObservers()
    {
        try
        {
            s_bl.Courier.RemoveObserver(_courierId, LoadCourierDetails);
            s_bl.Order.RemoveObserver(LoadAvailableOrders);
            s_bl.Admin.RemoveClockObserver(UpdateCurrentTime);
        }
        catch
        {
            // Suppress errors during cleanup
        }
    }

    #endregion

    #region Clock Timer

    private void StartClockTimer()
    {
        _clockTimer = new System.Threading.Timer(
            _ => Dispatcher.Invoke(UpdateCurrentTime),
            null,
            TimeSpan.Zero,
            TimeSpan.FromSeconds(1));
    }

    private void StopClockTimer()
    {
        _clockTimer?.Dispose();
        _clockTimer = null;
    }

    private void UpdateCurrentTime()
    {
        if (_clockMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                CurrentTime = s_bl.Admin.GetClock(App.CurrentUserId);
            }
            catch
            {
                // Suppress errors during update
            }

            if (await _clockMutex.UnsetLoadInProgressAndCheckRestartRequested())
                UpdateCurrentTime();
        });
    }

    #endregion

    #region Data Loading

    private void LoadCourierDetails()
    {
        if (_courierDetailsMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                var courier = s_bl.Courier.GetCourierDetails(_courierId, _courierId);
                CourierDetails = courier;
            }
            catch (BO.BlException)
            {
                ShowError("Failed to Load Courier Details",
                    "Unable to load your courier information. Please try restarting the application.");
            }

            if (await _courierDetailsMutex.UnsetLoadInProgressAndCheckRestartRequested())
                LoadCourierDetails();
        });
    }

    private void LoadAvailableOrders()
    {
        if (_availableOrdersMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                var orders = s_bl.Order.GetOpenOrdersForCourier(_courierId);
                AvailableOrders = orders;
            }
            catch (BO.BlException)
            {
                ShowError("Failed to Load Available Orders",
                    "Unable to load available orders. Please try refreshing.");
            }

            if (await _availableOrdersMutex.UnsetLoadInProgressAndCheckRestartRequested())
                LoadAvailableOrders();
        });
    }

    #endregion

    #region Event Handlers

    private void SelectOrder_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedOrder is null)
            return;

        if (CourierDetails?.CurrentOrder is not null)
        {
            MessageBox.Show(
                "You already have an active delivery. Please complete it before selecting a new order.",
                "Active Delivery",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show(
            $"Are you sure you want to select order #{SelectedOrder.OrderId}?\n\n" +
            $"Address: {SelectedOrder.Address}\n" +
            $"Distance: {SelectedOrder.AirDistance:F2} km",
            "Confirm Order Selection",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            s_bl.Order.SelectOrderForDelivery(_courierId, SelectedOrder.OrderId);
            MessageBox.Show(
                "Order selected successfully!\n\nYou can now deliver this order.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (BO.BlCourierBusyException)
        {
            MessageBox.Show(
                "You already have an active delivery.",
                "Courier Busy",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        catch (BO.BlInvalidOperationException ex)
        {
            MessageBox.Show(
                $"Cannot select this order:\n{ex.Message}",
                "Invalid Operation",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        catch (BO.BlDistanceCalculationFailedException ex)
        {
            MessageBox.Show($"Failed to calculate delivery route:\n{ex.Message}\n\nPlease contact support or try again later.",
                            "Distance Calculation Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
        }
        catch (BO.BlException ex)
        {
            // Surface BL exception details to help diagnose business logic errors
            var inner = ex.InnerException != null ? $"\nInner: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}" : string.Empty;
            MessageBox.Show($"BL Exception ({ex.GetType().Name}):\n{ex.Message}{inner}",
                            "Select Order Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
        }
    }

    private void CompleteDelivery_Click(object sender, RoutedEventArgs e)
    {
        if (CourierDetails?.CurrentOrder is null)
            return;

        var result = MessageBox.Show(
            $"Are you sure you want to complete the delivery for order #{CourierDetails.CurrentOrder.OrderId}?\n\n" +
            $"Customer: {CourierDetails.CurrentOrder.CustomerName}",
            "Confirm Delivery Completion",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            // Mark delivery as supplied (successfully delivered)
            s_bl.Order.FinishDelivery(_courierId, CourierDetails.CurrentOrder.DeliveryId, BO.DeliveryFinishType.Supplied);
            MessageBox.Show(
                "Delivery completed successfully!",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (BO.BlInvalidOperationException ex)
        {
            MessageBox.Show(
                $"Cannot complete delivery:\n{ex.Message}",
                "Invalid Operation",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        catch (BO.BlException)
        {
            ShowError("Failed to Complete Delivery",
                "An error occurred while completing the delivery. Please try again.");
        }
    }

    private void ViewOrderDetails_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedOrder is null)
            return;

        try
        {
            var detailsWindow = new Order.OrderWindow(SelectedOrder.OrderId);
            detailsWindow.Show();
        }
        catch (Exception ex)
        {
            ShowError("Failed to Open Order Details",
                $"Unable to open order details: {ex.Message}");
        }
    }

    private void AvailableOrders_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        ViewOrderDetails_Click(sender, e);
    }

    private void ViewHistory_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var historyWindow = new CourierHistoryWindow(_courierId);
            historyWindow.Show();
        }
        catch (Exception ex)
        {
            ShowError("Failed to Open History",
                $"Unable to open delivery history: {ex.Message}");
        }
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            "Are you sure you want to logout?",
            "Confirm Logout",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            Close();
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
