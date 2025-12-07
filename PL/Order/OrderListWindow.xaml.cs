using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PL.Order;

/// <summary>
/// Interaction logic for OrderListWindow.xaml
/// Window for displaying a list of all orders with filtering capabilities.
/// Uses Data Binding with DependencyProperty (Stage 5 requirements).
/// </summary>
public partial class OrderListWindow : Window
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;

    #region Dependency Properties

    /// <summary>
    /// DependencyProperty for OrderList - list of orders
    /// </summary>
    public IEnumerable<BO.OrderInList> OrderList
    {
        get { return (IEnumerable<BO.OrderInList>)GetValue(OrderListProperty); }
        set { SetValue(OrderListProperty, value); }
    }

    public static readonly DependencyProperty OrderListProperty =
        DependencyProperty.Register("OrderList", typeof(IEnumerable<BO.OrderInList>), 
            typeof(OrderListWindow), new PropertyMetadata(null));

    /// <summary>
    /// DependencyProperty for SelectedOrder - the selected order
    /// </summary>
    public BO.OrderInList? SelectedOrder
    {
        get { return (BO.OrderInList?)GetValue(SelectedOrderProperty); }
        set { SetValue(SelectedOrderProperty, value); }
    }

    public static readonly DependencyProperty SelectedOrderProperty =
        DependencyProperty.Register("SelectedOrder", typeof(BO.OrderInList), 
            typeof(OrderListWindow), new PropertyMetadata(null));

    /// <summary>
    /// Property for selected order status filter
    /// </summary>
    public BO.OrderStatus? SelectedOrderStatus
    {
        get { return (BO.OrderStatus?)GetValue(SelectedOrderStatusProperty); }
        set { SetValue(SelectedOrderStatusProperty, value); }
    }

    public static readonly DependencyProperty SelectedOrderStatusProperty =
        DependencyProperty.Register("SelectedOrderStatus", typeof(BO.OrderStatus?), 
            typeof(OrderListWindow), 
            new PropertyMetadata(null, OnFilterChanged));

    /// <summary>
    /// Property for selected order type filter
    /// </summary>
    public BO.OrderType? SelectedOrderType
    {
        get { return (BO.OrderType?)GetValue(SelectedOrderTypeProperty); }
        set { SetValue(SelectedOrderTypeProperty, value); }
    }

    public static readonly DependencyProperty SelectedOrderTypeProperty =
        DependencyProperty.Register("SelectedOrderType", typeof(BO.OrderType?), 
            typeof(OrderListWindow), 
            new PropertyMetadata(null, OnFilterChanged));

    /// <summary>
    /// Callback when filter changes - reload orders
    /// </summary>
    private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is OrderListWindow window)
        {
            window.LoadOrders();
        }
    }

    #endregion

    public OrderListWindow()
    {
        InitializeComponent();

        // Load initial data
        LoadOrders();

        Loaded += OrderListWindow_Loaded;
        Closed += OrderListWindow_Closed;
    }

    #region Observer Pattern (Stage 5 - simplified)

    /// <summary>
    /// Observer method for order list changes
    /// Stage 5 requirement - simplified without async
    /// </summary>
    private void OrderListObserver()
    {
        try
        {
            Dispatcher.Invoke(() => LoadOrders());
        }
        catch (Exception ex)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show($"Error updating order list:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            });
        }
    }

    /// <summary>
    /// Loaded event handler - register observer
    /// </summary>
    private void OrderListWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Order.AddObserver(OrderListObserver);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error registering observer:\n{ex.Message}",
                          "Error",
                          MessageBoxButton.OK,
                          MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Closed event handler - unregister observer
    /// </summary>
    private void OrderListWindow_Closed(object? sender, EventArgs e)
    {
        try
        {
            s_bl.Order.RemoveObserver(OrderListObserver);
        }
        catch
        {
            System.Diagnostics.Debug.WriteLine("Error removing observer during window close");
        }
    }

    #endregion

    /// <summary>
    /// Loads orders from BL based on current filters
    /// </summary>
    private void LoadOrders()
    {
        try
        {
            BO.OrderFilterProperty? filterProperty = null;
            object? filterValue = null;

            if (SelectedOrderStatus.HasValue)
            {
                filterProperty = BO.OrderFilterProperty.OrderStatus;
                filterValue = SelectedOrderStatus.Value;
            }
            else if (SelectedOrderType.HasValue)
            {
                filterProperty = BO.OrderFilterProperty.OrderType;
                filterValue = SelectedOrderType.Value;
            }

            var orders = s_bl.Order.GetOrderList(
                AppConstants.TEMP_ADMIN_ID, 
                filterProperty, 
                filterValue);
            
            OrderList = orders;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading order list:\n{ex.Message}", 
                          "Error", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Error);
        }
    }

    #region Button Click Events (Stage 5 - using Click instead of Commands)

    /// <summary>
    /// Add order button click
    /// </summary>
    private void AddOrderButton_Click(object sender, RoutedEventArgs e)
    {
        var orderWindow = new OrderWindow();
        orderWindow.Show();
    }

    /// <summary>
    /// Double-click event handler - opens order details
    /// </summary>
    private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (SelectedOrder != null)
        {
            var orderWindow = new OrderWindow(SelectedOrder.OrderId);
            orderWindow.Show();
        }
    }

    /// <summary>
    /// Cancel order button click handler
    /// </summary>
    private void CancelOrder_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is int orderId)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to cancel order #{orderId}?\n\n" +
                $"This action cannot be undone!",
                "Confirm Cancellation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                s_bl.Order.CancelOrder(AppConstants.TEMP_ADMIN_ID, orderId);

                MessageBox.Show(
                    $"Order #{orderId} cancelled successfully!",
                    "Cancellation Successful",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error cancelling order:\n{ex.Message}",
                    "Cancellation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }

    #endregion
}
