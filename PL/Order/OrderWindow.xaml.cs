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
        DependencyProperty.Register("CurrentOrder", typeof(BO.Order), typeof(OrderWindow));

    public string WindowTitle
    {
        get { return (string)GetValue(WindowTitleProperty); }
        set { SetValue(WindowTitleProperty, value); }
    }

    public static readonly DependencyProperty WindowTitleProperty =
        DependencyProperty.Register("WindowTitle", typeof(string), typeof(OrderWindow),
            new PropertyMetadata("Add New Order"));

    public string ButtonText
    {
        get { return (string)GetValue(ButtonTextProperty); }
        set { SetValue(ButtonTextProperty, value); }
    }

    public static readonly DependencyProperty ButtonTextProperty =
        DependencyProperty.Register("ButtonText", typeof(string), typeof(OrderWindow),
            new PropertyMetadata("Add"));

    public bool IsEditMode => _orderId != 0;

    #endregion

    public OrderWindow(int id = 0)
    {
        _orderId = id;

        // Set WindowTitle and ButtonText BEFORE InitializeComponent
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

        // Load order data
        LoadOrder();
    }

    #region Data Loading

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

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    #endregion
}
