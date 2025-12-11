using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PL.Courier;

/// <summary>
/// Window for displaying a list of couriers with filtering.
/// </summary>
public partial class CourierListWindow : Window
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
    private static CourierListWindow? s_instance;

    #region Dependency Properties

    /// <summary>
    /// List of couriers displayed in the window.
    /// </summary>
    public IEnumerable<BO.CourierInList> CourierList
    {
        get { return (IEnumerable<BO.CourierInList>)GetValue(CourierListProperty); }
        set { SetValue(CourierListProperty, value); }
    }

    /// <summary>
    /// Dependency property for <see cref="CourierList"/>.
    /// </summary>
    public static readonly DependencyProperty CourierListProperty =
        DependencyProperty.Register("CourierList", typeof(IEnumerable<BO.CourierInList>), typeof(CourierListWindow));

    /// <summary>
    /// Currently selected courier.
    /// </summary>
    public BO.CourierInList? SelectedCourier
    {
        get { return (BO.CourierInList?)GetValue(SelectedCourierProperty); }
        set { SetValue(SelectedCourierProperty, value); }
    }

    /// <summary>
    /// Dependency property for <see cref="SelectedCourier"/>.
    /// </summary>
    public static readonly DependencyProperty SelectedCourierProperty =
        DependencyProperty.Register("SelectedCourier", typeof(BO.CourierInList), typeof(CourierListWindow));

    #endregion

    #region Filter Dependency Properties

    /// <summary>
    /// Optional delivery type filter.
    /// </summary>
    public BO.DeliveryType? FilterDeliveryType
    {
        get => (BO.DeliveryType?)GetValue(FilterDeliveryTypeProperty);
        set => SetValue(FilterDeliveryTypeProperty, value);
    }

    /// <summary>
    /// Dependency property for <see cref="FilterDeliveryType"/>.
    /// </summary>
    public static readonly DependencyProperty FilterDeliveryTypeProperty =
        DependencyProperty.Register(
            nameof(FilterDeliveryType),
            typeof(BO.DeliveryType?),
            typeof(CourierListWindow),
            new PropertyMetadata(null, OnFilterPropertyChanged));

    /// <summary>
    /// Optional active status filter.
    /// </summary>
    public bool? FilterIsActive
    {
        get => (bool?)GetValue(FilterIsActiveProperty);
        set => SetValue(FilterIsActiveProperty, value);
    }

    /// <summary>
    /// Dependency property for <see cref="FilterIsActive"/>.
    /// </summary>
    public static readonly DependencyProperty FilterIsActiveProperty =
        DependencyProperty.Register(
            nameof(FilterIsActive),
            typeof(bool?),
            typeof(CourierListWindow),
            new PropertyMetadata(null, OnFilterPropertyChanged));

    #endregion

    /// <summary>
    /// Gets or shows the singleton instance of the window.
    /// </summary>
    public static void ShowInstance()
    {
        if (s_instance == null || !s_instance.IsLoaded)
        {
            s_instance = new CourierListWindow();
            s_instance.Show();
        }
        else
        {
            s_instance.Activate();
            s_instance.Focus();
        }
    }

    /// <summary>
    /// Initializes a new instance of the window.
    /// </summary>
    private CourierListWindow()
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
        s_instance = null;
    }

    #region Observer Management

    /// <summary>
    /// Registers the window as an observer of courier changes.
    /// </summary>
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

    /// <summary>
    /// Unregisters the window from courier notifications.
    /// </summary>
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

    /// <summary>
    /// Loads the courier list from the business layer and applies filters.
    /// </summary>
    private void LoadCourierList()
    {
        try
        {
            var couriers = s_bl.Courier.GetCourierList(AppConstants.TEMP_ADMIN_ID, null);

            if (FilterDeliveryType.HasValue)
            {
                couriers = couriers.Where(c => c.DeliveryType == FilterDeliveryType.Value);
            }

            if (FilterIsActive.HasValue)
            {
                couriers = couriers.Where(c => c.IsActive == FilterIsActive.Value);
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
        catch (BO.BlException)
        {
            if (Dispatcher.CheckAccess())
            {
                MessageBox.Show(
                    "An error occurred while loading the courier list. Please try again.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show(
                        "An error occurred while loading the courier list. Please try again.",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                });
            }
        }
        catch (Exception)
        {
            const string message = "An unexpected system error occurred while loading the courier list.";
            if (Dispatcher.CheckAccess())
            {
                MessageBox.Show(
                    message,
                    "System Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show(
                        message,
                        "System Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                });
            }
        }
    }

    private static void OnFilterPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is CourierListWindow window)
        {
            window.LoadCourierList();
        }
    }

    #endregion

    #region Event Handlers ()

    /// <summary>
    /// Handles selection changes in the filter ComboBox.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e">Event data.</param>
    private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        LoadCourierList();
    }

    #endregion

    #region Click Event Handlers

    /// <summary>
    /// Opens a window for adding a new courier.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e">Event data.</param>
    private void AddCourier_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var courierWindow = new CourierWindow();
            courierWindow.Show();
        }
        catch (Exception)
        {
            MessageBox.Show(
                "An unexpected system error occurred while opening the add courier screen.",
                "System Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Opens a courier details window on double-click.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e">Event data.</param>
    private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (SelectedCourier == null)
            return;

        try
        {
            var courierWindow = new CourierWindow(SelectedCourier.Id);
            courierWindow.Show();
        }
        catch (Exception)
        {
            MessageBox.Show(
                "An unexpected system error occurred while opening the courier details screen.",
                "System Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Deletes the selected courier.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e">Event data.</param>
    private void DeleteCourier_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedCourier is null)
            return;

        var courier = SelectedCourier;

        var result = MessageBox.Show(
            $"Are you sure you want to delete courier {courier.Id}?\n\nThis action cannot be undone.",
            "Confirm Deletion",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            s_bl.Courier.DeleteCourier(AppConstants.TEMP_ADMIN_ID, courier.Id);
            MessageBox.Show(
                "Courier deleted successfully.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (BO.BlCourierHasHistoryException)
        {
            MessageBox.Show(
                "Cannot delete courier with delivery history.",
                "Deletion Not Allowed",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        catch (BO.BlDoesNotExistException)
        {
            MessageBox.Show(
                "Courier not found in system.",
                "Courier Not Found",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        catch (BO.BlException)
        {
            MessageBox.Show(
                "An error occurred while deleting the courier. Please try again.",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        catch (Exception)
        {
            MessageBox.Show(
                "An unexpected system error occurred while deleting the courier.",
                "System Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    #endregion
}
