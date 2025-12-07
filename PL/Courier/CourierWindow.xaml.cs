using System;
using System.Windows;

namespace PL.Courier;

/// <summary>
/// Interaction logic for CourierWindow.xaml
/// Window for adding, editing, or viewing a single courier.
/// Supports two modes: Add (new courier), Edit (modify existing).
/// Uses DependencyProperty (Stage 5 - Section 9b requirements).
/// </summary>
public partial class CourierWindow : Window
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
    private readonly int _courierId; // 0 for Add mode, actual ID for Edit mode

    #region Dependency Properties

    /// <summary>
    /// DependencyProperty for CurrentCourier
    /// </summary>
    public BO.Courier? CurrentCourier
    {
        get { return (BO.Courier?)GetValue(CurrentCourierProperty); }
        set { SetValue(CurrentCourierProperty, value); }
    }

    public static readonly DependencyProperty CurrentCourierProperty =
        DependencyProperty.Register("CurrentCourier", typeof(BO.Courier), 
            typeof(CourierWindow), new PropertyMetadata(null));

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
            typeof(CourierWindow), new PropertyMetadata("Add New Courier"));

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
            typeof(CourierWindow), new PropertyMetadata("Add"));

    #endregion

    /// <summary>
    /// Constructor - supports both Add and Edit modes
    /// </summary>
    /// <param name="id">Courier ID (0 for Add mode, actual ID for Edit mode)</param>
    public CourierWindow(int id = 0)
    {
        _courierId = id;

        if (id == 0)
        {
            WindowTitle = "Add New Courier";
            ButtonText = "Add";
            
            CurrentCourier = new BO.Courier
            {
                Id = 0,
                FullName = string.Empty,
                PhoneNumber = string.Empty,
                Email = string.Empty,
                Password = string.Empty,
                IsActive = true,
                DeliveryType = BO.DeliveryType.Foot,
                MaxDistance = null,
                StartDate = s_bl.Admin.GetClock(AppConstants.TEMP_ADMIN_ID),
                OnTimeDeliveries = 0,
                LateDeliveries = 0,
                CurrentOrder = null
            };
        }
        else
        {
            WindowTitle = "Edit Existing Courier";
            ButtonText = "Update";
            
            try
            {
                CurrentCourier = s_bl.Courier.GetCourierDetails(AppConstants.TEMP_ADMIN_ID, id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading existing courier:\n{ex.Message}", 
                              "Error", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
                
                CurrentCourier = new BO.Courier { Id = id };
            }
        }

        InitializeComponent();

        // Register observers immediately for edit mode
        if (id > 0)
        {
            try
            {
                s_bl.Courier.AddObserver(_courierId, CourierObserver);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Warning: Could not register observer: {ex.Message}");
            }
        }

        Closed += CourierWindow_Closed;
    }

    #region Observer Pattern (Stage 5 - simplified)

    private void CourierWindow_Closed(object? sender, EventArgs e)
    {
        if (_courierId > 0)
        {
            try
            {
                s_bl.Courier.RemoveObserver(_courierId, CourierObserver);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error removing courier observer: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Observer method - called when courier data changes
    /// Stage 5 requirement - simplified version using Dispatcher.Invoke
    /// </summary>
    private void CourierObserver()
    {
        try
        {
            Dispatcher.Invoke(() =>
            {
                CurrentCourier = s_bl.Courier.GetCourierDetails(AppConstants.TEMP_ADMIN_ID, _courierId);
            });
        }
        catch (Exception ex)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show($"Error updating courier data:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            });
            System.Diagnostics.Debug.WriteLine($"Error in CourierObserver: {ex}");
        }
    }

    #endregion

    #region Button Click Events (Stage 5 - using Click instead of Commands)

    /// <summary>
    /// Save button click - saves courier data (Add or Update)
    /// </summary>
    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentCourier == null)
            return;

        try
        {
            if (!ValidateInputs())
                return;

            if (_courierId == 0)
            {
                s_bl.Courier.AddCourier(AppConstants.TEMP_ADMIN_ID, CurrentCourier);
                MessageBox.Show("Courier added successfully!", 
                              "Success", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            else
            {
                s_bl.Courier.UpdateCourier(AppConstants.TEMP_ADMIN_ID, CurrentCourier);
                MessageBox.Show("Courier details updated successfully!", 
                              "Success", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving courier data:\n{ex.Message}", 
                          "Error", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Delete button click - deletes the current courier
    /// Stage 5 requirement - Section 11.2
    /// </summary>
    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentCourier == null || _courierId == 0)
            return;

        // Confirm deletion with user
        var result = MessageBox.Show(
            $"Are you sure you want to delete this courier?\n\n" +
            $"Name: {CurrentCourier.FullName}\n" +
            $"ID: {CurrentCourier.Id}\n\n" +
            $"This action cannot be undone!",
            "Confirm Deletion",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            s_bl.Courier.DeleteCourier(AppConstants.TEMP_ADMIN_ID, CurrentCourier.Id);

            MessageBox.Show("Courier deleted successfully!", 
                          "Success", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Information);

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Error deleting courier:\n{ex.Message}\n\n" +
                $"The courier might be assigned to an active order and cannot be deleted.",
                "Deletion Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Cancel button click - closes the window
    /// </summary>
    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    #endregion

    #region Validation

    /// <summary>
    /// Validates courier inputs
    /// </summary>
    private bool ValidateInputs()
    {
        if (CurrentCourier == null)
            return false;

        // ID - Israeli ID validation with checksum
        if (!IsValidIsraeliId(CurrentCourier.Id))
        {
            MessageBox.Show("Invalid Israeli ID (must be 9 digits with valid checksum)", "Validation Error", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        // Full Name
        if (string.IsNullOrWhiteSpace(CurrentCourier.FullName))
        {
            MessageBox.Show("Please enter full name", "Validation Error", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        // Phone - Israeli format
        if (!IsValidIsraeliPhone(CurrentCourier.PhoneNumber))
        {
            MessageBox.Show("Invalid phone number (format: 05X-XXXXXXX)", "Validation Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        // Email
        if (!IsValidEmail(CurrentCourier.Email))
        {
            MessageBox.Show("Invalid email address", "Validation Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        // Password (new couriers only)
        if (_courierId == 0 && !IsValidPassword(CurrentCourier.Password))
        {
            MessageBox.Show($"Password must be at least {AppConstants.MIN_PASSWORD_LENGTH} characters", "Validation Error",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Validates Israeli ID number using checksum algorithm (Luhn-like)
    /// </summary>
    private bool IsValidIsraeliId(int id)
    {
        string idStr = id.ToString().PadLeft(AppConstants.ISRAELI_ID_LENGTH, '0');
        
        // Must be exactly 9 digits
        if (idStr.Length != AppConstants.ISRAELI_ID_LENGTH || !idStr.All(char.IsDigit))
            return false;
        
        // Israeli ID checksum validation (Luhn-like algorithm)
        int sum = 0;
        for (int i = 0; i < 9; i++)
        {
            int digit = int.Parse(idStr[i].ToString());
            int step = digit * ((i % 2) + 1);
            sum += step > 9 ? step - 9 : step;
        }
        return sum % 10 == 0;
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

    /// <summary>
    /// Validates email address format
    /// </summary>
    private bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) 
            return false;
        
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Validates password strength
    /// </summary>
    private bool IsValidPassword(string? password)
    {
        return !string.IsNullOrWhiteSpace(password) && 
               password.Length >= AppConstants.MIN_PASSWORD_LENGTH;
    }

    #endregion
}
