using System;
using System.Windows;

namespace PL.Order;

/// <summary>
/// Window for viewing, adding, or editing an order.
/// </summary>
public partial class OrderWindow : Window
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
    private readonly int _orderId;

    // Stage 7 - ObserverMutex for order observer
    private readonly Helpers.ObserverMutex _orderMutex = new();

    #region Dependency Properties

    /// <summary>
    /// The order currently edited or displayed.
    /// </summary>
    public BO.Order? CurrentOrder
    {
        get { return (BO.Order?)GetValue(CurrentOrderProperty); }
        set { SetValue(CurrentOrderProperty, value); }
    }

    /// <summary>
    /// Dependency property for <see cref="CurrentOrder"/>.
    /// </summary>
    public static readonly DependencyProperty CurrentOrderProperty =
        DependencyProperty.Register("CurrentOrder", typeof(BO.Order), typeof(OrderWindow));

    /// <summary>
    /// Window title text.
    /// </summary>
    public string WindowTitle
    {
        get { return (string)GetValue(WindowTitleProperty); }
        set { SetValue(WindowTitleProperty, value); }
    }

    /// <summary>
    /// Dependency property for <see cref="WindowTitle"/>.
    /// </summary>
    public static readonly DependencyProperty WindowTitleProperty =
        DependencyProperty.Register("WindowTitle", typeof(string), typeof(OrderWindow),
            new PropertyMetadata("Add New Order"));

    /// <summary>
    /// Text for the main action button.
    /// </summary>
    public string ButtonText
    {
        get { return (string)GetValue(ButtonTextProperty); }
        set { SetValue(ButtonTextProperty, value); }
    }

    /// <summary>
    /// Dependency property for <see cref="ButtonText"/>.
    /// </summary>
    public static readonly DependencyProperty ButtonTextProperty =
        DependencyProperty.Register("ButtonText", typeof(string), typeof(OrderWindow),
            new PropertyMetadata("Add"));

    /// <summary>
    /// Indicates whether the window is in edit mode.
    /// </summary>
    public bool IsEditMode => _orderId != 0;

    #endregion

    /// <summary>
    /// Initializes a new instance of the window.
    /// </summary>
    /// <param name="id">Order id to edit; zero for a new order.</param>
    public OrderWindow(int id = 0)
    {
        _orderId = id;

        if (_orderId == 0)
        {
            WindowTitle = "Add New Order";
            ButtonText = "Add";
        }
        else
        {
            WindowTitle = "View/Edit Order";
            ButtonText = "Update";
        }

        InitializeComponent();

        LoadOrder();

        Loaded += OrderWindow_Loaded;
        Closed += OrderWindow_Closed;
    }

    private void OrderWindow_Loaded(object sender, RoutedEventArgs e)
    {
        RegisterObserver();
    }

    private void OrderWindow_Closed(object? sender, EventArgs e)
    {
        UnregisterObserver();
    }

    #region Observer Management

    /// <summary>
    /// Registers the window as an observer for order updates.
    /// </summary>
    private void RegisterObserver()
    {
        if (CurrentOrder is not null && CurrentOrder.Id != 0)
        {
            try
            {
                s_bl.Order.AddObserver(CurrentOrder.Id, OrderObserver);
            }
            catch
            {
                // Suppress errors during registration
            }
        }
    }

    /// <summary>
    /// Unregisters the window from order update notifications.
    /// </summary>
    private void UnregisterObserver()
    {
        try
        {
            if (CurrentOrder is not null && CurrentOrder.Id != 0)
                s_bl.Order.RemoveObserver(CurrentOrder.Id, OrderObserver);
        }
        catch
        {
            // Suppress errors during cleanup
        }
    }

    /// <summary>
    /// Observer callback to refresh the current order.
    /// </summary>
    private void OrderObserver()
    {
        if (_orderMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                if (CurrentOrder is null) return;
                var updated = s_bl.Order.GetOrderDetails(AppConstants.TEMP_ADMIN_ID, CurrentOrder.Id);
                CurrentOrder = updated;
            }
            catch
            {
                // Suppress errors during update
            }

            if (await _orderMutex.UnsetLoadInProgressAndCheckRestartRequested())
                OrderObserver();
        });
    }

    #endregion

    #region Data Loading

    /// <summary>
    /// Loads order data from the business layer.
    /// </summary>
    private void LoadOrder()
    {
        if (_orderId == 0)
        {
            CurrentOrder = new BO.Order
            {
                Id = 0,
                OrderType = BO.OrderType.Regular,
                Description = string.Empty,
                CustomerName = string.Empty,
                CustomerPhone = string.Empty,
                Address = string.Empty,
                Volume = 0,
                Weight = 0,
                IsFragile = false,
                OrderStatus = BO.OrderStatus.Open,
                ScheduleStatus = BO.ScheduleStatus.OnTime,
                OrderCreationTime = s_bl.Admin.GetClock(AppConstants.TEMP_ADMIN_ID),
                Deliveries = null
            };
        }
        else
        {
            try
            {
                CurrentOrder = s_bl.Order.GetOrderDetails(AppConstants.TEMP_ADMIN_ID, _orderId);
            }
            catch (BO.BlDoesNotExistException ex)
            {
                MessageBox.Show($"Order not found:\n{ex.Message}",
                                "Order Not Found",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                CurrentOrder = new BO.Order { Id = _orderId };
            }
            catch (BO.BlAuthorizationException ex)
            {
                MessageBox.Show($"Access denied:\n{ex.Message}",
                                "Access Denied",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                CurrentOrder = new BO.Order { Id = _orderId };
            }
            catch (BO.BlException ex)
            {
                MessageBox.Show($"Failed to load order:\n{ex.Message}",
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                CurrentOrder = new BO.Order { Id = _orderId };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error:\n{ex.Message}",
                                "System Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                CurrentOrder = new BO.Order { Id = _orderId };
            }
        }
    }

    #endregion

    #region Click Event Handlers

    /// <summary>
    /// Saves the order changes.
    /// </summary>
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentOrder == null)
            return;

        try
        {
            if (_orderId == 0)
            {
                s_bl.Order.AddOrder(AppConstants.TEMP_ADMIN_ID, CurrentOrder);
                MessageBox.Show("Order added successfully!",
                                "Success",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
            else
            {
                s_bl.Order.UpdateOrder(AppConstants.TEMP_ADMIN_ID, CurrentOrder);
                MessageBox.Show("Order updated successfully!",
                                "Success",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }

            Close();
        }
        catch (BO.BlInvalidArgumentException ex)
        {
            MessageBox.Show($"Invalid data:\n{ex.Message}",
                            "Validation Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
        }
        catch (BO.BlInvalidAddressException ex)
        {
            MessageBox.Show($"Invalid address:\n{ex.Message}\n\nPlease enter a valid, complete address.",
                            "Invalid Address",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
        }
        catch (BO.BlAlreadyExistsException ex)
        {
            MessageBox.Show($"Order already exists:\n{ex.Message}",
                            "Duplicate Order",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
        }
        catch (BO.BlOrderCannotBeUpdatedException ex)
        {
            MessageBox.Show($"Cannot update order:\n{ex.Message}",
                            "Update Not Allowed",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
        }
        catch (BO.BlAuthorizationException ex)
        {
            MessageBox.Show($"Access denied:\n{ex.Message}",
                            "Access Denied",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
        }
        catch (BO.BlException ex)
        {
            MessageBox.Show($"Failed to save order:\n{ex.Message}",
                            "Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Unexpected error:\n{ex.Message}",
                            "System Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Closes the window without saving.
    /// </summary>
    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    #endregion
}
