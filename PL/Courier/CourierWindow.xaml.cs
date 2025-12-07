using System;
using System.Windows;

namespace PL.Courier;

/// <summary>
/// Interaction logic for CourierWindow.xaml
/// Window for adding, editing, or viewing a single courier.
/// Supports two modes: Add (new courier), Edit (modify existing).
/// </summary>
public partial class CourierWindow : Window
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
    private readonly int _courierId;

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
    }

    #region Observer Pattern (Disabled for Edit Mode)

    // private void CourierWindow_Closed(object? sender, EventArgs e) { ... }
    // private void CourierObserver() { ... }

    #endregion

    #region Button Click Events

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentCourier == null)
            return;

        try
        {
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

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentCourier == null || _courierId == 0)
            return;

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

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    #endregion
}
