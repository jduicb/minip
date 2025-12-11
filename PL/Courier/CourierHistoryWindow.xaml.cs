using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PL.Courier;

/// <summary>
/// Window displaying delivery history for a specific courier.
/// Shows completed deliveries with filtering and sorting capabilities.
/// </summary>
public partial class CourierHistoryWindow : Window, INotifyPropertyChanged
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
    private readonly int _courierId;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    #region Properties

    private string _courierName = string.Empty;
    /// <summary>
    /// Name of the courier whose history is displayed.
    /// </summary>
    public string CourierName
    {
        get => _courierName;
        set
        {
            _courierName = value;
            OnPropertyChanged(nameof(CourierName));
        }
    }

    private IEnumerable<BO.ClosedDeliveryInList>? _deliveryHistory;
    /// <summary>
    /// List of closed deliveries for this courier.
    /// </summary>
    public IEnumerable<BO.ClosedDeliveryInList>? DeliveryHistory
    {
        get => _deliveryHistory;
        set
        {
            _deliveryHistory = value;
            OnPropertyChanged(nameof(DeliveryHistory));
            UpdateStatistics();
        }
    }

    private BO.ClosedDeliveryInList? _selectedDelivery;
    /// <summary>
    /// Currently selected delivery from the list.
    /// </summary>
    public BO.ClosedDeliveryInList? SelectedDelivery
    {
        get => _selectedDelivery;
        set
        {
            _selectedDelivery = value;
            OnPropertyChanged(nameof(SelectedDelivery));
        }
    }

    private BO.OrderType? _selectedOrderType;
    /// <summary>
    /// Selected order type filter (null = show all).
    /// </summary>
    public BO.OrderType? SelectedOrderType
    {
        get => _selectedOrderType;
        set
        {
            _selectedOrderType = value;
            OnPropertyChanged(nameof(SelectedOrderType));
        }
    }

    private int _onTimeCount;
    /// <summary>
    /// Number of on-time deliveries.
    /// </summary>
    public int OnTimeCount
    {
        get => _onTimeCount;
        set
        {
            _onTimeCount = value;
            OnPropertyChanged(nameof(OnTimeCount));
        }
    }

    private int _lateCount;
    /// <summary>
    /// Number of late deliveries.
    /// </summary>
    public int LateCount
    {
        get => _lateCount;
        set
        {
            _lateCount = value;
            OnPropertyChanged(nameof(LateCount));
        }
    }

    private int _totalCount;
    /// <summary>
    /// Total number of deliveries shown.
    /// </summary>
    public int TotalCount
    {
        get => _totalCount;
        set
        {
            _totalCount = value;
            OnPropertyChanged(nameof(TotalCount));
        }
    }

    #endregion

    /// <summary>
    /// Initializes a new instance of the courier history window.
    /// </summary>
    /// <param name="courierId">ID of the courier whose history to display.</param>
    public CourierHistoryWindow(int courierId)
    {
        _courierId = courierId;

        InitializeComponent();

        LoadCourierName();
        LoadDeliveryHistory();
        
        Loaded += CourierHistoryWindow_Loaded;
        Closed += CourierHistoryWindow_Closed;
    }

    private void CourierHistoryWindow_Loaded(object sender, RoutedEventArgs e)
    {
        RegisterObservers();
    }

    private void CourierHistoryWindow_Closed(object? sender, EventArgs e)
    {
        UnregisterObservers();
    }

    #region Data Loading

    /// <summary>
    /// Loads the courier's name from BL.
    /// </summary>
    private void LoadCourierName()
    {
        try
        {
            var courier = s_bl.Courier.GetCourierDetails(_courierId, _courierId);
            
            if (Dispatcher.CheckAccess())
            {
                CourierName = courier.FullName;
            }
            else
            {
                Dispatcher.Invoke(() => CourierName = courier.FullName);
            }
        }
        catch (BO.BlException)
        {
            var message = "Unable to retrieve courier details from the system.";

            if (Dispatcher.CheckAccess())
            {
                CourierName = "Unknown Courier";
                MessageBox.Show(message, "Data Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    CourierName = "Unknown Courier";
                    MessageBox.Show(message, "Data Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                });
            }
        }
    }

    /// <summary>
    /// Loads delivery history from BL with current filters.
    /// </summary>
    private void LoadDeliveryHistory()
    {
        try
        {
            var history = s_bl.Order.GetClosedDeliveriesForCourier(
                _courierId, 
                _courierId, 
                SelectedOrderType,
                BO.ClosedDeliverySortProperty.StartTime);

            if (Dispatcher.CheckAccess())
            {
                DeliveryHistory = history;
            }
            else
            {
                Dispatcher.Invoke(() => DeliveryHistory = history);
            }
        }
        catch (BO.BlAuthorizationException)
        {
            var message = "Access denied. You do not have permission to view this delivery history.";
            if (Dispatcher.CheckAccess())
            {
                DeliveryHistory = Enumerable.Empty<BO.ClosedDeliveryInList>();
                MessageBox.Show(message, "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    DeliveryHistory = Enumerable.Empty<BO.ClosedDeliveryInList>();
                    MessageBox.Show(message, "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                });
            }
        }
        catch (BO.BlDoesNotExistException)
        {
            var message = "The specified courier profile could not be found.";
            if (Dispatcher.CheckAccess())
            {
                DeliveryHistory = Enumerable.Empty<BO.ClosedDeliveryInList>();
                MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    DeliveryHistory = Enumerable.Empty<BO.ClosedDeliveryInList>();
                    MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
        }
        catch (BO.BlException)
        {
            var message = "An error occurred while loading the delivery history list. Please try again later.";
            if (Dispatcher.CheckAccess())
            {
                DeliveryHistory = Enumerable.Empty<BO.ClosedDeliveryInList>();
                MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    DeliveryHistory = Enumerable.Empty<BO.ClosedDeliveryInList>();
                    MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
        }
    }

    /// <summary>
    /// Updates statistics based on current delivery list.
    /// </summary>
    private void UpdateStatistics()
    {
        if (DeliveryHistory == null)
        {
            OnTimeCount = 0;
            LateCount = 0;
            TotalCount = 0;
            return;
        }

        var list = DeliveryHistory.ToList();
        TotalCount = list.Count;
        
        // Note: We don't have on-time/late distinction in ClosedDeliveryInList
        // For now, we count Supplied as on-time, others as late
        OnTimeCount = list.Count(d => d.FinishType == BO.DeliveryFinishType.Supplied);
        LateCount = list.Count(d => d.FinishType != BO.DeliveryFinishType.Supplied);
    }

    #endregion

    #region Event Handlers

    /// <summary>
    /// Handles filter selection change.
    /// </summary>
    private void Filter_Changed(object sender, SelectionChangedEventArgs e)
    {
        LoadDeliveryHistory();
    }

    /// <summary>
    /// Clears all filters and reloads full history.
    /// </summary>
    private void ClearFilter_Click(object sender, RoutedEventArgs e)
    {
        SelectedOrderType = null;
        LoadDeliveryHistory();
    }

    /// <summary>
    /// Closes the history window.
    /// </summary>
    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    #endregion

    #region Observer Management

    /// <summary>
    /// Registers observers for automatic updates.
    /// </summary>
    private void RegisterObservers()
    {
        try
        {
            s_bl.Order.AddObserver(LoadDeliveryHistory);
            s_bl.Courier.AddObserver(_courierId, LoadCourierName);
        }
        catch
        {
            // Suppress errors during registration
        }
    }

    /// <summary>
    /// Unregisters observers during cleanup.
    /// </summary>
    private void UnregisterObservers()
    {
        try
        {
            s_bl.Order.RemoveObserver(LoadDeliveryHistory);
            s_bl.Courier.RemoveObserver(_courierId, LoadCourierName);
        }
        catch
        {
            // Suppress errors during cleanup
        }
    }

    #endregion
}
