using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace PL.Courier;

/// <summary>
/// Interaction logic for CourierWindow.xaml
/// Window for adding, editing, or viewing a single courier.
/// Supports two modes: Add (new courier), Edit (modify existing).
/// Uses Data Binding and INotifyPropertyChanged (Stage 5 requirements).
/// </summary>
public partial class CourierWindow : Window, INotifyPropertyChanged
{
    private readonly BlApi.IBl bl = BlApi.Factory.Get;
    private readonly int? _editingCourierId; // Null for Add mode, has value for Edit mode

    public event PropertyChangedEventHandler? PropertyChanged;

    #region Properties for Data Binding

    private string _windowTitle = "????? ???? ???";
    public string WindowTitle
    {
        get => _windowTitle;
        set
        {
            _windowTitle = value;
            OnPropertyChanged(nameof(WindowTitle));
        }
    }

    private string _courierId = string.Empty;
    public string CourierId
    {
        get => _courierId;
        set
        {
            _courierId = value;
            OnPropertyChanged(nameof(CourierId));
        }
    }

    private string _fullName = string.Empty;
    public string FullName
    {
        get => _fullName;
        set
        {
            _fullName = value;
            OnPropertyChanged(nameof(FullName));
        }
    }

    private string _phoneNumber = string.Empty;
    public string PhoneNumber
    {
        get => _phoneNumber;
        set
        {
            _phoneNumber = value;
            OnPropertyChanged(nameof(PhoneNumber));
        }
    }

    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged(nameof(Email));
        }
    }

    private string _password = string.Empty;
    public string Password
    {
        get => _password;
        set
        {
            _password = value;
            OnPropertyChanged(nameof(Password));
        }
    }

    private int _deliveryTypeIndex = 0;
    public int DeliveryTypeIndex
    {
        get => _deliveryTypeIndex;
        set
        {
            _deliveryTypeIndex = value;
            OnPropertyChanged(nameof(DeliveryTypeIndex));
        }
    }

    private string _maxDistance = string.Empty;
    public string MaxDistance
    {
        get => _maxDistance;
        set
        {
            _maxDistance = value;
            OnPropertyChanged(nameof(MaxDistance));
        }
    }

    private bool _courierIsActive = true;
    public bool CourierIsActive
    {
        get => _courierIsActive;
        set
        {
            _courierIsActive = value;
            OnPropertyChanged(nameof(CourierIsActive));
        }
    }

    private bool _isAddMode = true;
    public bool IsAddMode
    {
        get => _isAddMode;
        set
        {
            _isAddMode = value;
            OnPropertyChanged(nameof(IsAddMode));
        }
    }

    private Visibility _statisticsVisibility = Visibility.Collapsed;
    public Visibility StatisticsVisibility
    {
        get => _statisticsVisibility;
        set
        {
            _statisticsVisibility = value;
            OnPropertyChanged(nameof(StatisticsVisibility));
        }
    }

    private DateTime? _startDate;
    public DateTime? StartDate
    {
        get => _startDate;
        set
        {
            _startDate = value;
            OnPropertyChanged(nameof(StartDate));
        }
    }

    private int _onTimeDeliveries;
    public int OnTimeDeliveries
    {
        get => _onTimeDeliveries;
        set
        {
            _onTimeDeliveries = value;
            OnPropertyChanged(nameof(OnTimeDeliveries));
        }
    }

    private int _lateDeliveries;
    public int LateDeliveries
    {
        get => _lateDeliveries;
        set
        {
            _lateDeliveries = value;
            OnPropertyChanged(nameof(LateDeliveries));
        }
    }

    private string _currentOrderDisplay = "???";
    public string CurrentOrderDisplay
    {
        get => _currentOrderDisplay;
        set
        {
            _currentOrderDisplay = value;
            OnPropertyChanged(nameof(CurrentOrderDisplay));
        }
    }

    #endregion

    #region Commands

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    #endregion

    /// <summary>
    /// Constructor for Add mode
    /// </summary>
    public CourierWindow()
    {
        InitializeComponent();
        DataContext = this;

        _editingCourierId = null;
        IsAddMode = true;
        WindowTitle = "????? ???? ???";
        StatisticsVisibility = Visibility.Collapsed;

        // Initialize commands
        SaveCommand = new RelayCommand(SaveCourier);
        CancelCommand = new RelayCommand(() => Close());
    }

    /// <summary>
    /// Constructor for Edit mode
    /// </summary>
    public CourierWindow(int id)
    {
        InitializeComponent();
        DataContext = this;

        _editingCourierId = id;
        IsAddMode = false;
        WindowTitle = "????? ???? ????";
        StatisticsVisibility = Visibility.Visible;

        // Initialize commands
        SaveCommand = new RelayCommand(SaveCourier);
        CancelCommand = new RelayCommand(() => Close());

        // Load courier data
        LoadCourier(id);
    }

    /// <summary>
    /// Loads courier data from BL
    /// </summary>
    private void LoadCourier(int id)
    {
        try
        {
            // Hardcoded admin ID for Stage 5 (no login yet)
            int adminId = 123456789;
            var courier = bl.Courier.GetCourierDetails(adminId, id);

            // Populate properties
            CourierId = courier.Id.ToString();
            FullName = courier.FullName;
            PhoneNumber = courier.PhoneNumber;
            Email = courier.Email;
            CourierIsActive = courier.IsActive;
            MaxDistance = courier.MaxDistance?.ToString() ?? string.Empty;
            DeliveryTypeIndex = (int)courier.DeliveryType;

            // Statistics
            StartDate = courier.StartDate;
            OnTimeDeliveries = courier.OnTimeDeliveries;
            LateDeliveries = courier.LateDeliveries;
            CurrentOrderDisplay = courier.CurrentOrder?.OrderId.ToString() ?? "???";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"????? ?????? ???? ?????:\n{ex.Message}", 
                          "?????", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Error);
            Close();
        }
    }

    /// <summary>
    /// Saves courier data
    /// </summary>
    private void SaveCourier()
    {
        try
        {
            // Validate inputs
            if (!ValidateInputs())
                return;

            // Build courier object
            var courier = new BO.Courier
            {
                Id = int.Parse(CourierId),
                FullName = FullName,
                PhoneNumber = PhoneNumber,
                Email = Email,
                Password = Password,
                IsActive = CourierIsActive,
                DeliveryType = (BO.DeliveryType)DeliveryTypeIndex,
                MaxDistance = string.IsNullOrWhiteSpace(MaxDistance) 
                    ? null 
                    : double.Parse(MaxDistance)
            };

            // Hardcoded admin ID for Stage 5
            int adminId = 123456789;

            if (_editingCourierId.HasValue)
            {
                // Update existing courier
                bl.Courier.UpdateCourier(adminId, courier);
                MessageBox.Show("???? ????? ?????? ??????!", 
                              "?????", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            else
            {
                // Add new courier
                bl.Courier.AddCourier(adminId, courier);
                MessageBox.Show("????? ???? ??????!", 
                              "?????", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"????? ?????? ???? ?????:\n{ex.Message}", 
                          "?????", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Validates user inputs
    /// </summary>
    private bool ValidateInputs()
    {
        if (string.IsNullOrWhiteSpace(CourierId) || !int.TryParse(CourierId, out _))
        {
            MessageBox.Show("?? ????? ???? ???? (???? ???)", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(FullName))
        {
            MessageBox.Show("?? ????? ?? ???", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(PhoneNumber))
        {
            MessageBox.Show("?? ????? ???? ?????", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(Email))
        {
            MessageBox.Show("?? ????? ????? ??????", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        // Password is required only in Add mode
        if (IsAddMode && string.IsNullOrWhiteSpace(Password))
        {
            MessageBox.Show("?? ????? ?????", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!string.IsNullOrWhiteSpace(MaxDistance) && !double.TryParse(MaxDistance, out _))
        {
            MessageBox.Show("???? ??????? ???? ????? ????", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
