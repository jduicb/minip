using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PL.Courier;

/// <summary>
/// Interaction logic for CourierListWindow.xaml
/// Window for displaying a list of all couriers with filtering capabilities.
/// </summary>
public partial class CourierListWindow : Window
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;

    #region Dependency Properties

    public IEnumerable<BO.CourierInList> CourierList
    {
        get { return (IEnumerable<BO.CourierInList>)GetValue(CourierListProperty); }
        set { SetValue(CourierListProperty, value); }
    }

    public static readonly DependencyProperty CourierListProperty =
        DependencyProperty.Register("CourierList", typeof(IEnumerable<BO.CourierInList>), typeof(CourierListWindow));

    public BO.CourierInList? SelectedCourier
    {
        get { return (BO.CourierInList?)GetValue(SelectedCourierProperty); }
        set { SetValue(SelectedCourierProperty, value); }
    }

    public static readonly DependencyProperty SelectedCourierProperty =
        DependencyProperty.Register("SelectedCourier", typeof(BO.CourierInList), typeof(CourierListWindow));

    #endregion

    #region Regular Properties (for ComboBox )

    // This will be bound to ComboBox SelectedValue
    // Nullable to support "All" option (null = show all delivery types)
    public BO.DeliveryType? FilterDeliveryType { get; set; } = null;

    #endregion

    public CourierListWindow()
    {
        InitializeComponent();

        LoadCourierList();

        Loaded += CourierListWindow_Loaded;
        Closed += CourierListWindow_Closed;
    }

    private void CourierListWindow_Loaded(object sender, RoutedEventArgs e)
    {
        RegisterObserver();
    }

    private void CourierListWindow_Closed(object? sender, EventArgs e)
    {
        UnregisterObserver();
    }

    #region Observer Management

    private void RegisterObserver()
    {
        try
        {
            s_bl.Courier.AddObserver(LoadCourierList);
        }
        catch
        {
            // Suppress errors during registration
        }
    }

    private void UnregisterObserver()
    {
        try
        {
            s_bl.Courier.RemoveObserver(LoadCourierList);
        }
        catch
        {
            // Suppress errors during cleanup
        }
    }

    #endregion

    #region Data Loading

    private void LoadCourierList()
    {
        try
        {
            // Get all couriers from BL
            var couriers = s_bl.Courier.GetCourierList(AppConstants.TEMP_ADMIN_ID, null);

            // Filter by DeliveryType if a specific type is selected
            if (FilterDeliveryType.HasValue)
            {
                couriers = couriers.Where(c => c.DeliveryType == FilterDeliveryType.Value);
            }

            if (Dispatcher.CheckAccess())
            {
                CourierList = couriers;
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    CourierList = couriers;
                });
            }
        }
        catch (BO.BlException ex)
        {
            if (Dispatcher.CheckAccess())
            {
                MessageBox.Show($"Failed to load courier list:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Failed to load courier list:\n{ex.Message}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                });
            }
        }
    }

    #endregion

    #region Event Handlers ()

    /// <summary>
    /// Handles the SelectionChanged event of the filter ComboBox
    /// </summary>
    private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // The FilterDeliveryType property is already updated via TwoWay binding
        // Now reload the list with the new filter
        LoadCourierList();
    }

    #endregion

    #region Click Event Handlers

    private void AddCourier_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var courierWindow = new CourierWindow();
            courierWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to open add courier screen:\n{ex.Message}",
                          "Error",
                          MessageBoxButton.OK,
                          MessageBoxImage.Error);
        }
    }

    private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (SelectedCourier == null)
            return;

        try
        {
            var courierWindow = new CourierWindow(SelectedCourier.Id);
            courierWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to open courier details screen:\n{ex.Message}",
                          "Error",
                          MessageBoxButton.OK,
                          MessageBoxImage.Error);
        }
    }

    private void DeleteCourier_Click(object sender, RoutedEventArgs e)
    {
        // Get the courier from the button's Tag
        if (sender is not System.Windows.Controls.Button button || button.Tag is not BO.CourierInList courier)
            return;

        var result = MessageBox.Show($"Are you sure you want to delete courier {courier.Id}?\n\nThis action cannot be undone.",
                                     "Confirm Deletion",
                                     MessageBoxButton.YesNo,
                                     MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            s_bl.Courier.DeleteCourier(AppConstants.TEMP_ADMIN_ID, courier.Id);
            MessageBox.Show("Courier deleted successfully.",
                          "Success",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }
        catch (BO.BlCourierHasHistoryException)
        {
            MessageBox.Show("Cannot delete courier with delivery history.",
                          "Deletion Not Allowed",
                          MessageBoxButton.OK,
                          MessageBoxImage.Warning);
        }
        catch (BO.BlDoesNotExistException)
        {
            MessageBox.Show("Courier not found in system.",
                          "Courier Not Found",
                          MessageBoxButton.OK,
                          MessageBoxImage.Warning);
        }
        catch (BO.BlException ex)
        {
            MessageBox.Show($"Failed to delete courier:\n{ex.Message}",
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
