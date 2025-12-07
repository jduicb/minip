using System;
using System.Windows;

namespace PL.Order;

/// <summary>
/// Interaction logic for OrderWindow.xaml
/// </summary>
public partial class OrderWindow : Window
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
    private readonly int _orderId;

    #region Dependency Properties

    public BO.Order? CurrentOrder
    {
        get { return (BO.Order?)GetValue(CurrentOrderProperty); }
        set { SetValue(CurrentOrderProperty, value); }
    }

    public static readonly DependencyProperty CurrentOrderProperty =
        DependencyProperty.Register("CurrentOrder", typeof(BO.Order), 
            typeof(OrderWindow), new PropertyMetadata(null));

    public string WindowTitle
    {
        get { return (string)GetValue(WindowTitleProperty); }
        set { SetValue(WindowTitleProperty, value); }
    }

    public static readonly DependencyProperty WindowTitleProperty =
        DependencyProperty.Register("WindowTitle", typeof(string), 
            typeof(OrderWindow), new PropertyMetadata("Add New Order"));

    public string ButtonText
    {
        get { return (string)GetValue(ButtonTextProperty); }
        set { SetValue(ButtonTextProperty, value); }
    }

    public static readonly DependencyProperty ButtonTextProperty =
        DependencyProperty.Register("ButtonText", typeof(string), 
            typeof(OrderWindow), new PropertyMetadata("Add"));

    #endregion

    public OrderWindow(int id = 0)
    {
        _orderId = id;

        if (id == 0)
        {
            WindowTitle = "Add New Order";
            ButtonText = "Add";
            
            CurrentOrder = new BO.Order
            {
                Id = 0,
                OrderType = BO.OrderType.Regular,
                Description = string.Empty,
                Address = string.Empty,
                CustomerName = string.Empty,
                CustomerPhone = string.Empty,
                Volume = 0,
                Weight = 0,
                IsFragile = false,
                OrderCreationTime = s_bl.Admin.GetClock(AppConstants.TEMP_ADMIN_ID),
                OrderStatus = BO.OrderStatus.Open,
                ScheduleStatus = BO.ScheduleStatus.OnTime,
                RemainingTime = TimeSpan.Zero,
                Deliveries = null
            };
        }
        else
        {
            WindowTitle = $"Order Details - #{id}";
            ButtonText = "Update";
            
            try
            {
                CurrentOrder = s_bl.Order.GetOrderDetails(AppConstants.TEMP_ADMIN_ID, id);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading order.", 
                              "Error", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
                
                CurrentOrder = new BO.Order { Id = id };
            }
        }

        InitializeComponent();
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentOrder == null)
            return;

        try
        {
            if (_orderId == 0)
            {
                s_bl.Order.AddOrder(AppConstants.TEMP_ADMIN_ID, CurrentOrder);
                MessageBox.Show("Order added.", 
                              "Success", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            else
            {
                s_bl.Order.UpdateOrder(AppConstants.TEMP_ADMIN_ID, CurrentOrder);
                MessageBox.Show("Order updated.", 
                              "Success", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error saving order.", 
                          "Error", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Error);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
