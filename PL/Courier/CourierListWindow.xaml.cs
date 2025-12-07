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

    #region Commands

    public ICommand AddCourierCommand { get; }
    public ICommand OpenCourierCommand { get; }
    public ICommand DeleteCourierCommand { get; }

    #endregion

    public CourierListWindow()
    {
        InitializeComponent();
        
        // Stage 5.7b.2 - DataContext defined in XAML
        // DataContext = this;

        // Initialize commands
        AddCourierCommand = new RelayCommand(AddCourier);
        OpenCourierCommand = new RelayCommand(OpenCourier, () => SelectedCourier != null);
        DeleteCourierCommand = new RelayCommand<BO.CourierInList>(DeleteCourier);

        // Load initial data
        LoadCouriers();

        Loaded += CourierListWindow_Loaded;
        Closed += CourierListWindow_Closed;
    }

    #region Observer Pattern (Stage 5 - Chapter 8)

    /// <summary>
    /// Observer method for courier list changes
    /// Called by BL.ObserverManager whenever the courier list is updated
    /// Stage 5 requirement - Chapter 8.6
    /// Uses async Dispatcher to prevent UI freezing
    /// </summary>
    private async void CourierListObserver()
    {
        try
        {
            // Use InvokeAsync with Background priority to prevent UI blocking
            await Dispatcher.InvokeAsync(() =>
            {
                LoadCouriers();
            }, System.Windows.Threading.DispatcherPriority.Background);
        }
        catch (Exception ex)
        {
            await Dispatcher.InvokeAsync(() =>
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
    /// Stage 5 requirement - Chapter 8.7
    /// </summary>
    private void CourierListWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            // Register observer for courier list changes
            s_bl.Courier.AddObserver(CourierListObserver);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error registering observer:\n{ex.Message}",
                          "Error",
                          MessageBoxButton.OK,
                          MessageBoxImage.Error);
            System.Diagnostics.Debug.WriteLine($"Error registering observer: {ex}");
        }
    }

    /// <summary>
    /// Closed event handler - unregister observer
    /// </summary>
    private void CourierListWindow_Closed(object? sender, EventArgs e)
    {
        try
        {
            // Remove observer to prevent memory leaks
            s_bl.Courier.RemoveObserver(CourierListObserver);
        }
        catch
        {
            // Ignore cleanup errors - log only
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
            // Get filter based on FilterIndex
            bool? isActiveFilter = FilterIndex switch
            {
                1 => true,   // Active only
                2 => false,  // Inactive only
                _ => null    // All
            };
            
            var couriers = s_bl.Courier.GetCourierList(AppConstants.TEMP_ADMIN_ID, isActiveFilter);
            CourierList = couriers;
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show("You don't have permission to view the courier list", "Authorization Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            System.Diagnostics.Debug.WriteLine($"Authorization error: {ex}");
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show($"Invalid operation: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            System.Diagnostics.Debug.WriteLine($"Invalid operation: {ex}");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading courier list:\n{ex.Message}", 
                          "Error", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Error);
            System.Diagnostics.Debug.WriteLine($"Unexpected error loading couriers: {ex}");
        }
    }

    /// <summary>
    /// Opens window to add a new courier
    /// </summary>
    private void AddCourier()
    {
        var courierWindow = new CourierWindow();
        courierWindow.Show();
        // No need to manually reload - observer will handle it automatically!
        // LoadCouriers(); // Removed - Stage 5 requirement
    }

    /// <summary>
    /// Opens courier details window for selected courier
    /// </summary>
    private void OpenCourier()
    {
        if (SelectedCourier != null)
        {
            var courierWindow = new CourierWindow(SelectedCourier.Id);
            courierWindow.Show();
        }
    }

    /// <summary>
    /// Deletes a courier from the list after confirmation
    /// Stage 5 requirement - Section 11
    /// </summary>
    /// <param name="courier">The courier to delete</param>
    private void DeleteCourier(BO.CourierInList? courier)
    {
        if (courier == null)
            return;

        // 11.1.a - Confirm deletion with user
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
            // 11.1.b - Call BL Delete method
            s_bl.Courier.DeleteCourier(AppConstants.TEMP_ADMIN_ID, courier.Id);

            // 11.1.c - Success message
            MessageBox.Show(
                $"Courier '{courier.Name}' deleted successfully!",
                "Deletion Successful",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            // No need to manually reload - observer will handle it automatically!
            // LoadCouriers(); // Removed - Stage 5 requirement
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(
                "You don't have permission to delete couriers.",
                "Authorization Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            System.Diagnostics.Debug.WriteLine($"Authorization error: {ex}");
        }
        catch (InvalidOperationException ex)
        {
            // 11.1.d - Handle deletion failure (courier might be in use)
            MessageBox.Show(
                $"Cannot delete courier:\n{ex.Message}\n\n" +
                $"The courier might be assigned to an active order.",
                "Deletion Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            System.Diagnostics.Debug.WriteLine($"Invalid operation: {ex}");
        }
        catch (Exception ex)
        {
            // 11.1.d - Handle other deletion failures
            MessageBox.Show(
                $"Error deleting courier:\n{ex.Message}",
                "Deletion Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            System.Diagnostics.Debug.WriteLine($"Unexpected error deleting courier: {ex}");
        }
    }
}
