using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace PL.Courier;

/// <summary>
/// Interaction logic for CourierListWindow.xaml
/// Window for displaying a list of all couriers with filtering capabilities.
/// Uses Data Binding with DependencyProperty (Stage 5 requirements).
/// </summary>
public partial class CourierListWindow : Window
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;

    #region Dependency Properties

    /// <summary>
    /// DependencyProperty for CourierList - list of couriers
    /// </summary>
    public IEnumerable<BO.CourierInList> CourierList
    {
        get { return (IEnumerable<BO.CourierInList>)GetValue(CourierListProperty); }
        set { SetValue(CourierListProperty, value); }
    }

    public static readonly DependencyProperty CourierListProperty =
        DependencyProperty.Register("CourierList", typeof(IEnumerable<BO.CourierInList>), 
            typeof(CourierListWindow), new PropertyMetadata(null));

    /// <summary>
    /// DependencyProperty for SelectedCourier - the selected courier
    /// </summary>
    public BO.CourierInList? SelectedCourier
    {
        get { return (BO.CourierInList?)GetValue(SelectedCourierProperty); }
        set { SetValue(SelectedCourierProperty, value); }
    }

    public static readonly DependencyProperty SelectedCourierProperty =
        DependencyProperty.Register("SelectedCourier", typeof(BO.CourierInList), 
            typeof(CourierListWindow), new PropertyMetadata(null));

    /// <summary>
    /// DependencyProperty for FilterIndex - filter index
    /// </summary>
    public int FilterIndex
    {
        get { return (int)GetValue(FilterIndexProperty); }
        set { SetValue(FilterIndexProperty, value); }
    }

    public static readonly DependencyProperty FilterIndexProperty =
        DependencyProperty.Register("FilterIndex", typeof(int), 
            typeof(CourierListWindow), 
            new PropertyMetadata(0, OnFilterIndexChanged));

    /// <summary>
    /// Callback when FilterIndex changes - reload couriers
    /// </summary>
    private static void OnFilterIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is CourierListWindow window)
        {
            window.LoadCouriers();
        }
    }

    #endregion

    public CourierListWindow()
    {
        InitializeComponent();
        
        // Load initial data
        LoadCouriers();

        Loaded += CourierListWindow_Loaded;
        Closed += CourierListWindow_Closed;
    }

    #region Observer Pattern (Stage 5 - simplified)

    /// <summary>
    /// Observer method for courier list changes
    /// Stage 5 requirement - simplified version without async
    /// </summary>
    private void CourierListObserver()
    {
        try
        {
            Dispatcher.Invoke(() => LoadCouriers());
        }
        catch (Exception ex)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show($"Error updating courier list:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            });
            System.Diagnostics.Debug.WriteLine($"Error in CourierListObserver: {ex}");
        }
    }

    /// <summary>
    /// Loaded event handler - register observer
    /// </summary>
    private void CourierListWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Courier.AddObserver(CourierListObserver);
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
    private void CourierListWindow_Closed(object? sender, EventArgs e)
    {
        try
        {
            s_bl.Courier.RemoveObserver(CourierListObserver);
        }
        catch
        {
            System.Diagnostics.Debug.WriteLine("Error removing observer during window close");
        }
    }

    #endregion

    /// <summary>
    /// Loads couriers from BL based on current filter
    /// </summary>
    private void LoadCouriers()
    {
        try
        {
            bool? isActiveFilter = FilterIndex switch
            {
                1 => true,   // Active only
                2 => false,  // Inactive only
                _ => null    // All
            };
            
            var couriers = s_bl.Courier.GetCourierList(AppConstants.TEMP_ADMIN_ID, isActiveFilter);
            CourierList = couriers;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading courier list:\n{ex.Message}", 
                          "Error", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Error);
        }
    }

    #region Button Click Events (Stage 5 - using Click instead of Commands)

    /// <summary>
    /// Add courier button click
    /// </summary>
    private void AddCourierButton_Click(object sender, RoutedEventArgs e)
    {
        var courierWindow = new CourierWindow();
        courierWindow.Show();
    }

    /// <summary>
    /// ListView double-click - opens courier details
    /// </summary>
    private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (SelectedCourier != null)
        {
            var courierWindow = new CourierWindow(SelectedCourier.Id);
            courierWindow.Show();
        }
    }

    /// <summary>
    /// Delete courier button click
    /// </summary>
    private void DeleteCourier_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button button && button.Tag is BO.CourierInList courier)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to delete this courier?\n\n" +
                $"Name: {courier.Name}\n" +
                $"ID: {courier.Id}\n\n" +
                $"This action cannot be undone!",
                "Confirm Deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                s_bl.Courier.DeleteCourier(AppConstants.TEMP_ADMIN_ID, courier.Id);

                MessageBox.Show(
                    $"Courier '{courier.Name}' deleted successfully!",
                    "Deletion Successful",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error deleting courier:\n{ex.Message}",
                    "Deletion Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }

    #endregion
}
