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
    /// DependencyProperty for CourierList - רשימת השליחים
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
    /// DependencyProperty for SelectedCourier - השליח הנבחר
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
    /// DependencyProperty for FilterIndex - אינדקס הסינון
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

    #endregion

    public CourierListWindow()
    {
        InitializeComponent();
        
        // 7ב.2 - DataContext מוגדר ב-XAML
        // DataContext = this;

        // Initialize commands
        AddCourierCommand = new RelayCommand(AddCourier);
        OpenCourierCommand = new RelayCommand(OpenCourier, () => SelectedCourier != null);

        // Load initial data
        LoadCouriers();

        Loaded += CourierListWindow_Loaded;
        Closed += CourierListWindow_Closed;
    }

    #region Observer Pattern (Stage 5 - פרק 8)

    /// <summary>
    /// Observer method for courier list changes
    /// Called by BL.ObserverManager whenever the courier list is updated
    /// Stage 5 requirement - פרק 8.ו
    /// </summary>
    private void CourierListObserver()
    {
        try
        {
            // Must use Dispatcher because this might be called from a different thread
            Dispatcher.Invoke(() =>
            {
                LoadCouriers();
            });
        }
        catch (Exception ex)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show($"שגיאה בעדכון רשימת השליחים:\n{ex.Message}",
                              "שגיאה",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            });
        }
    }

    /// <summary>
    /// Loaded event handler - register observer
    /// Stage 5 requirement - פרק 8.ז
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
            MessageBox.Show($"שגיאה ברישום משקיף:\n{ex.Message}",
                          "שגיאה",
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
            // Remove observer to prevent memory leaks
            s_bl.Courier.RemoveObserver(CourierListObserver);
        }
        catch (Exception ex)
        {
            // Log error but don't show MessageBox as window is closing
            System.Diagnostics.Debug.WriteLine($"Error removing observer: {ex.Message}");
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
                1 => true,   // פעילים בלבד
                2 => false,  // לא פעילים בלבד
                _ => null    // הכל
            };

            // Hardcoded admin ID for Stage 5 (no login yet)
            int adminId = 123456789;
            
            var couriers = s_bl.Courier.GetCourierList(adminId, isActiveFilter);
            CourierList = couriers;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"שגיאה בטעינת רשימת השליחים:\n{ex.Message}", 
                          "שגיאה", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Opens window to add a new courier
    /// </summary>
    private void AddCourier()
    {
        var courierWindow = new CourierWindow();
        courierWindow.ShowDialog();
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
            courierWindow.ShowDialog();
           
        }
    }
}
