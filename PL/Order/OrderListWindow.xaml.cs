using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace PL.Order;

/// <summary>
/// Window for displaying a list of orders with filtering and sorting.
/// </summary>
public partial class OrderListWindow : Window
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;

    #region Dependency Properties

    /// <summary>
    /// List of orders displayed in the window.
    /// </summary>
    public IEnumerable<BO.OrderInList> OrderList
    {
        get { return (IEnumerable<BO.OrderInList>)GetValue(OrderListProperty); }
        set { SetValue(OrderListProperty, value); }
    }

    /// <summary>
    /// Dependency property for <see cref="OrderList"/>.
    /// </summary>
    public static readonly DependencyProperty OrderListProperty =
        DependencyProperty.Register("OrderList", typeof(IEnumerable<BO.OrderInList>), typeof(OrderListWindow));

    /// <summary>
    /// Currently selected order.
    /// </summary>
    public BO.OrderInList? SelectedOrder
    {
        get { return (BO.OrderInList?)GetValue(SelectedOrderProperty); }
        set { SetValue(SelectedOrderProperty, value); }
    }

    /// <summary>
    /// Dependency property for <see cref="SelectedOrder"/>.
    /// </summary>
    public static readonly DependencyProperty SelectedOrderProperty =
        DependencyProperty.Register("SelectedOrder", typeof(BO.OrderInList), typeof(OrderListWindow));

    /// <summary>
    /// Selected order status filter.
    /// </summary>
    public BO.OrderStatus? SelectedOrderStatus
    {
        get { return (BO.OrderStatus?)GetValue(SelectedOrderStatusProperty); }
        set { SetValue(SelectedOrderStatusProperty, value); }
    }

    /// <summary>
    /// Dependency property for <see cref="SelectedOrderStatus"/>.
    /// </summary>
    public static readonly DependencyProperty SelectedOrderStatusProperty =
        DependencyProperty.Register("SelectedOrderStatus", typeof(BO.OrderStatus?), typeof(OrderListWindow),
            new PropertyMetadata(null, OnFilterChanged));

    /// <summary>
    /// Selected order type filter.
    /// </summary>
    public BO.OrderType? SelectedOrderType
    {
        get { return (BO.OrderType?)GetValue(SelectedOrderTypeProperty); }
        set { SetValue(SelectedOrderTypeProperty, value); }
    }

    /// <summary>
    /// Dependency property for <see cref="SelectedOrderType"/>.
    /// </summary>
    public static readonly DependencyProperty SelectedOrderTypeProperty =
        DependencyProperty.Register("SelectedOrderType", typeof(BO.OrderType?), typeof(OrderListWindow),
            new PropertyMetadata(null, OnFilterChanged));

    private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is OrderListWindow window)
        {
            window.ApplyFilter();
        }
    }

    #endregion

    /// <summary>
    /// Initializes a new instance of the window.
    /// </summary>
    public OrderListWindow()
    {
        InitializeComponent();

        LoadOrderList();

        Loaded += OrderListWindow_Loaded;
        Closed += OrderListWindow_Closed;
    }

    private void OrderListWindow_Loaded(object sender, RoutedEventArgs e)
    {
        RegisterObserver();
    }

    private void OrderListWindow_Closed(object? sender, EventArgs e)
    {
        UnregisterObserver();
    }

    #region Observer Management

    /// <summary>
    /// Registers the window as an observer for order updates.
    /// </summary>
    private void RegisterObserver()
    {
        try
        {
            s_bl.Order.AddObserver(LoadOrderList);
        }
        catch
        {
            // Suppress errors during registration
        }
    }

    /// <summary>
    /// Unregisters the window from order update notifications.
    /// </summary>
    private void UnregisterObserver()
    {
        try
        {
            s_bl.Order.RemoveObserver(LoadOrderList);
        }
        catch
        {
            // Suppress errors during cleanup
        }
    }

    #endregion

    #region Data Loading

    /// <summary>
    /// Loads the order list from the business layer and applies filters.
    /// </summary>
    private void LoadOrderList()
    {
        try
        {
            var orders = s_bl.Order.GetOrderList(AppConstants.TEMP_ADMIN_ID);

            if (SelectedOrderStatus.HasValue)
            {
                orders = orders.Where(o => o.OrderStatus == SelectedOrderStatus.Value);
            }

            if (SelectedOrderType.HasValue)
            {
                orders = orders.Where(o => o.OrderType == SelectedOrderType.Value);
            }

            if (Dispatcher.CheckAccess())
            {
                OrderList = orders;
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    OrderList = orders;
                });
            }
        }
        catch (BO.BlException ex)
        {
            if (Dispatcher.CheckAccess())
            {
                MessageBox.Show($"Failed to load order list:\n{ex.Message}",
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Failed to load order list:\n{ex.Message}",
                                    "Error",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                });
            }
        }
    }

    /// <summary>
    /// Applies the current filter values.
    /// </summary>
    private void ApplyFilter()
    {
        LoadOrderList();
    }

    #endregion

    #region Click Event Handlers

    /// <summary>
    /// Opens a window for adding a new order.
    /// </summary>
    private void AddOrder_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var orderWindow = new OrderWindow();
            orderWindow.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to open add order screen:\n{ex.Message}",
                            "Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Opens an order details window on double-click.
    /// </summary>
    private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (SelectedOrder == null)
            return;

        try
        {
            var orderWindow = new OrderWindow(SelectedOrder.OrderId);
            orderWindow.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to open order details screen:\n{ex.Message}",
                            "Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Cancels the selected order.
    /// </summary>
    private void CancelOrder_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Button button || button.Tag is not int orderId)
            return;

        var result = MessageBox.Show($"Are you sure you want to cancel order {orderId}?\n\nThis action cannot be undone.",
                                     "Confirm Cancellation",
                                     MessageBoxButton.YesNo,
                                     MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            s_bl.Order.CancelOrder(AppConstants.TEMP_ADMIN_ID, orderId);
            MessageBox.Show("Order cancelled successfully.",
                            "Success",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
        }
        catch (BO.BlInvalidOperationException)
        {
            MessageBox.Show("Cannot cancel order that has already been completed.",
                            "Cancellation Not Allowed",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
        }
        catch (BO.BlDoesNotExistException)
        {
            MessageBox.Show("Order not found in system.",
                            "Order Not Found",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
        }
        catch (BO.BlException ex)
        {
            MessageBox.Show($"Failed to cancel order:\n{ex.Message}",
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

    #endregion
}
