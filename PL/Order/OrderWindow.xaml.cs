using System;
using System.Windows;

namespace PL.Order;

/// <summary>
/// Interaction logic for OrderWindow.xaml
/// Window for adding, editing, or viewing a single order.
/// Supports two modes: Add (new order), Edit (view existing - limited editing).
/// Uses DependencyProperty (Stage 5 - Section 9 requirements).
/// </summary>
public partial class OrderWindow : Window
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
    private readonly int _orderId; // 0 for Add mode, actual ID for Edit mode

    #region Dependency Properties

    /// <summary>
    /// DependencyProperty for CurrentOrder
    /// </summary>
    public BO.Order? CurrentOrder
    {
        get { return (BO.Order?)GetValue(CurrentOrderProperty); }
        set { SetValue(CurrentOrderProperty, value); }
    }

    public static readonly DependencyProperty CurrentOrderProperty =
        DependencyProperty.Register("CurrentOrder", typeof(BO.Order), 
            typeof(OrderWindow), new PropertyMetadata(null));

    /// <summary>
    /// DependencyProperty for WindowTitle
    /// </summary>
    public string WindowTitle
    {
        get { return (string)GetValue(WindowTitleProperty); }
        set { SetValue(WindowTitleProperty, value); }
    }

    public static readonly DependencyProperty WindowTitleProperty =
        DependencyProperty.Register("WindowTitle", typeof(string), 
            typeof(OrderWindow), new PropertyMetadata("Add New Order"));

    /// <summary>
    /// DependencyProperty for ButtonText
    /// </summary>
    public string ButtonText
    {
        get { return (string)GetValue(ButtonTextProperty); }
        set { SetValue(ButtonTextProperty, value); }
    }

    public static readonly DependencyProperty ButtonTextProperty =
        DependencyProperty.Register("ButtonText", typeof(string), 
            typeof(OrderWindow), new PropertyMetadata("Add"));

    #endregion

    /// <summary>
    /// Constructor - supports both Add and Edit modes
    /// </summary>
    /// <param name="id">Order ID (0 for Add mode, actual ID for Edit mode)</param>
    public OrderWindow(int id = 0)
    {
        _orderId = id;

        if (id == 0)
        {
            // Add mode - create new order with default values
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
            // Edit mode - load existing order
            WindowTitle = $"Order Details - #{id}";
            ButtonText = "Update";
            
            try
            {
                CurrentOrder = s_bl.Order.GetOrderDetails(AppConstants.TEMP_ADMIN_ID, id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading order details:\n{ex.Message}", 
                              "Error", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
                
                CurrentOrder = new BO.Order { Id = id };
            }
        }

        InitializeComponent();

        // Register observers for edit mode
        if (id > 0)
        {
            try
            {
                s_bl.Order.AddObserver(_orderId, OrderObserver);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Warning: Could not register observer: {ex.Message}");
            }
        }

        Closed += OrderWindow_Closed;
    }

    #region Observer Pattern (Stage 5 - simplified)

    private void OrderWindow_Closed(object? sender, EventArgs e)
    {
        if (_orderId > 0)
        {
            try
            {
                s_bl.Order.RemoveObserver(_orderId, OrderObserver);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error removing order observer: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Observer method - simplified version using Dispatcher.Invoke
    /// </summary>
    private void OrderObserver()
    {
        try
        {
            Dispatcher.Invoke(() =>
            {
                CurrentOrder = s_bl.Order.GetOrderDetails(AppConstants.TEMP_ADMIN_ID, _orderId);
            });
        }
        catch (Exception ex)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show($"Error updating order data:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            });
            System.Diagnostics.Debug.WriteLine($"Error in OrderObserver: {ex}");
        }
    }

    #endregion

    #region Button Click Events (Stage 5 - using Click instead of Commands)

    /// <summary>
    /// Save button click - saves order data (Add or Update)
    /// </summary>
    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentOrder == null)
            return;

        try
        {
            if (!ValidateInputs())
                return;

            if (_orderId == 0)
            {
                // Add mode
                s_bl.Order.AddOrder(AppConstants.TEMP_ADMIN_ID, CurrentOrder);
                MessageBox.Show("Order added successfully!", 
                              "Success", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            else
            {
                // Update mode - only certain fields can be updated
                s_bl.Order.UpdateOrder(AppConstants.TEMP_ADMIN_ID, CurrentOrder);
                MessageBox.Show("Order details updated successfully!", 
                              "Success", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving order data:\n{ex.Message}", 
                          "Error", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Close button click
    /// </summary>
    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    #endregion

    #region Validation

    /// <summary>
    /// Validates order inputs
    /// </summary>
    private bool ValidateInputs()
    {
        if (CurrentOrder == null)
            return false;

        // Customer Name
        if (string.IsNullOrWhiteSpace(CurrentOrder.CustomerName))
        {
            MessageBox.Show("Please enter customer name", "Validation Error", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        // Phone - Israeli format
        if (!IsValidIsraeliPhone(CurrentOrder.CustomerPhone))
        {
            MessageBox.Show("Invalid phone number (format: 05X-XXXXXXX)", "Validation Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        // Address
        if (string.IsNullOrWhiteSpace(CurrentOrder.Address))
        {
            MessageBox.Show("Please enter delivery address", "Validation Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        // Volume and Weight must be positive
        if (CurrentOrder.Volume <= 0)
        {
            MessageBox.Show("Volume must be greater than zero", "Validation Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (CurrentOrder.Weight <= 0)
        {
            MessageBox.Show("Weight must be greater than zero", "Validation Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Validates Israeli phone number format
    /// </summary>
    private bool IsValidIsraeliPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) 
            return false;
        
        // Format: 05X-XXXXXXX or 05XXXXXXXX
        var cleanPhone = phone.Replace("-", "").Replace(" ", "");
        return cleanPhone.Length == AppConstants.ISRAELI_PHONE_LENGTH && 
               cleanPhone.StartsWith("05") && 
               cleanPhone.All(char.IsDigit);
    }

    #endregion
}
