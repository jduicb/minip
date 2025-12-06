using System;
using System.Windows;
using System.Windows.Input;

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

    #region Commands

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand DeleteCommand { get; }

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
                StartDate = s_bl.Admin.GetClock(0),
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
                int adminId = 123456789;
                CurrentCourier = s_bl.Courier.GetCourierDetails(adminId, id);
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
        DataContext = this;

        SaveCommand = new RelayCommand(SaveCourier, () => CurrentCourier != null);
        CancelCommand = new RelayCommand(() => Close());
        DeleteCommand = new RelayCommand(DeleteCourier, () => _courierId > 0);

        if (id > 0)
        {
            Loaded += CourierWindow_Loaded;
            Closed += CourierWindow_Closed;
        }
    }

    private void CourierWindow_Loaded(object sender, RoutedEventArgs e)
    {
        if (_courierId > 0)
        {
            try
            {
                s_bl.Courier.AddObserver(_courierId, CourierObserver);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error registering observer: {ex.Message}");
            }
        }
    }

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
                System.Diagnostics.Debug.WriteLine($"Error removing observer: {ex.Message}");
            }
        }
    }

    private void CourierObserver()
    {
        try
        {
            Dispatcher.Invoke(() =>
            {
                int adminId = 123456789;
                CurrentCourier = s_bl.Courier.GetCourierDetails(adminId, _courierId);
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
        }
    }

    /// <summary>
    /// Saves courier data (Add or Update)
    /// </summary>
    private void SaveCourier()
    {
        if (CurrentCourier == null)
            return;

        try
        {
            if (!ValidateInputs())
                return;

            int adminId = 123456789;

            if (_courierId == 0)
            {
                s_bl.Courier.AddCourier(adminId, CurrentCourier);
                MessageBox.Show("Courier added successfully!", 
                              "Success", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            else
            {
                s_bl.Courier.UpdateCourier(adminId, CurrentCourier);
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
    /// Deletes the current courier
    /// Stage 5 requirement - Section 11.2
    /// </summary>
    private void DeleteCourier()
    {
        if (CurrentCourier == null || _courierId == 0)
            return;

        // 11.2.a - Confirm deletion with user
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
            // 11.2.b - Call BL Delete method
            int adminId = 123456789;
            s_bl.Courier.DeleteCourier(adminId, CurrentCourier.Id);

            // 11.2.c - Success message and close window
            MessageBox.Show("Courier deleted successfully!", 
                          "Success", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Information);

            Close();
        }
        catch (Exception ex)
        {
            // 11.2.d - Handle deletion failure
            MessageBox.Show(
                $"Error deleting courier:\n{ex.Message}\n\n" +
                $"The courier might be assigned to an active order and cannot be deleted.",
                "Deletion Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Validates courier inputs
    /// </summary>
    private bool ValidateInputs()
    {
        if (CurrentCourier == null)
            return false;

        if (CurrentCourier.Id <= 0)
        {
            MessageBox.Show("Please enter a valid ID (National ID number)", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(CurrentCourier.FullName))
        {
            MessageBox.Show("Please enter full name", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(CurrentCourier.PhoneNumber))
        {
            MessageBox.Show("Please enter phone number", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(CurrentCourier.Email))
        {
            MessageBox.Show("Please enter email address", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (_courierId == 0 && string.IsNullOrWhiteSpace(CurrentCourier.Password))
        {
            MessageBox.Show("Please enter password", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }
}
