using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Globalization;
using System.Windows.Data;

namespace PL.Courier;

/// <summary>
/// Interaction logic for CourierListWindow.xaml
/// Window for displaying a list of all couriers with filtering capabilities.
/// Uses Data Binding and INotifyPropertyChanged (Stage 5 requirements).
/// </summary>
public partial class CourierListWindow : Window, INotifyPropertyChanged
{
    private readonly BlApi.IBl bl = BlApi.Factory.Get;

    public event PropertyChangedEventHandler? PropertyChanged;

    #region Properties for Data Binding

    private ObservableCollection<BO.CourierInList>? _courierList;
    public ObservableCollection<BO.CourierInList>? CourierList
    {
        get => _courierList;
        set
        {
            _courierList = value;
            OnPropertyChanged(nameof(CourierList));
        }
    }

    private BO.CourierInList? _selectedCourier;
    public BO.CourierInList? SelectedCourier
    {
        get => _selectedCourier;
        set
        {
            _selectedCourier = value;
            OnPropertyChanged(nameof(SelectedCourier));
        }
    }

    private int _filterIndex;
    public int FilterIndex
    {
        get => _filterIndex;
        set
        {
            _filterIndex = value;
            OnPropertyChanged(nameof(FilterIndex));
            LoadCouriers(); // Reload when filter changes
        }
    }

    public ObservableCollection<string> FilterOptions { get; } = new()
    {
        "הכל",
        "פעילים בלבד",
        "לא פעילים בלבד"
    };

    #endregion

    #region Commands

    public ICommand AddCourierCommand { get; }
    public ICommand OpenCourierCommand { get; }

    #endregion

    public CourierListWindow()
    {
        InitializeComponent();
        DataContext = this;

        // Initialize commands
        AddCourierCommand = new RelayCommand(AddCourier);
        OpenCourierCommand = new RelayCommand(OpenCourier, () => SelectedCourier != null);

        // Load initial data
        LoadCouriers();
    }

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
            
            var couriers = bl.Courier.GetCourierList(adminId, isActiveFilter);
            CourierList = new ObservableCollection<BO.CourierInList>(couriers);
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
        LoadCouriers(); // Refresh list after closing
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
            LoadCouriers(); // Refresh list after closing
        }
    }

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private void ListView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {

    }
}

/// <summary>
/// Simple ICommand implementation for MVVM pattern
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
    public void Execute(object? parameter) => _execute();
}

/// <summary>
/// Converter for displaying boolean as Yes/No in Hebrew
/// </summary>
public class BoolToYesNoConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return boolValue ? "כן" : "לא";
        return "לא";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
