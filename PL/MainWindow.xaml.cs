using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using PL.Courier;

namespace PL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// Main management window for the delivery system (Stage 5)
    /// Uses Data Binding with DependencyProperty for CurrentClock
    /// Uses INotifyPropertyChanged for other properties
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;

        public event PropertyChangedEventHandler? PropertyChanged;

        #region Dependency Properties

        /// <summary>
        /// DependencyProperty for CurrentClock (System Clock Display)
        /// </summary>
        public DateTime CurrentClock
        {
            get { return (DateTime)GetValue(CurrentClockProperty); }
            set { SetValue(CurrentClockProperty, value); }
        }

        public static readonly DependencyProperty CurrentClockProperty =
            DependencyProperty.Register("CurrentClock", typeof(DateTime), typeof(MainWindow),
                new PropertyMetadata(DateTime.Now));

        #endregion

        #region Properties for Data Binding (INotifyPropertyChanged)

        private string _companyAddress = string.Empty;
        public string CompanyAddress
        {
            get => _companyAddress;
            set
            {
                _companyAddress = value;
                OnPropertyChanged(nameof(CompanyAddress));
            }
        }

        private string _maxDeliveryDistance = string.Empty;
        public string MaxDeliveryDistance
        {
            get => _maxDeliveryDistance;
            set
            {
                _maxDeliveryDistance = value;
                OnPropertyChanged(nameof(MaxDeliveryDistance));
            }
        }

        private string _avgSpeedCar = string.Empty;
        public string AvgSpeedCar
        {
            get => _avgSpeedCar;
            set
            {
                _avgSpeedCar = value;
                OnPropertyChanged(nameof(AvgSpeedCar));
            }
        }

        private string _avgSpeedMotorcycle = string.Empty;
        public string AvgSpeedMotorcycle
        {
            get => _avgSpeedMotorcycle;
            set
            {
                _avgSpeedMotorcycle = value;
                OnPropertyChanged(nameof(AvgSpeedMotorcycle));
            }
        }

        private string _avgSpeedBicycle = string.Empty;
        public string AvgSpeedBicycle
        {
            get => _avgSpeedBicycle;
            set
            {
                _avgSpeedBicycle = value;
                OnPropertyChanged(nameof(AvgSpeedBicycle));
            }
        }

        private string _avgSpeedFoot = string.Empty;
        public string AvgSpeedFoot
        {
            get => _avgSpeedFoot;
            set
            {
                _avgSpeedFoot = value;
                OnPropertyChanged(nameof(AvgSpeedFoot));
            }
        }

        private string _orderTakingTimeHours = string.Empty;
        public string OrderTakingTimeHours
        {
            get => _orderTakingTimeHours;
            set
            {
                _orderTakingTimeHours = value;
                OnPropertyChanged(nameof(OrderTakingTimeHours));
            }
        }

        private string _riskRangeHours = string.Empty;
        public string RiskRangeHours
        {
            get => _riskRangeHours;
            set
            {
                _riskRangeHours = value;
                OnPropertyChanged(nameof(RiskRangeHours));
            }
        }

        #endregion

        #region Commands

        // Note: Clock buttons use Click events instead of Commands (as per course requirements)
        // public ICommand AdvanceClockCommand { get; }
        public ICommand UpdateConfigCommand { get; }
        public ICommand OpenCourierListCommand { get; }
        public ICommand InitializeDatabaseCommand { get; }
        public ICommand ResetDatabaseCommand { get; }

        #endregion

        public MainWindow()
        {
            InitializeComponent();
            // DataContext is now set in XAML using RelativeSource binding
            // No need to set it here: DataContext = this;

            // Initialize commands (clock uses Click events instead)
            // AdvanceClockCommand = new RelayCommand<string>(AdvanceClock);
            UpdateConfigCommand = new RelayCommand(UpdateConfiguration);
            OpenCourierListCommand = new RelayCommand(OpenCourierList);
            InitializeDatabaseCommand = new RelayCommand(InitializeDatabase);
            ResetDatabaseCommand = new RelayCommand(ResetDatabase);

            // Load initial data
            LoadConfiguration();
        }

        /// <summary>
        /// Loads current configuration from BL
        /// </summary>
        private void LoadConfiguration()
        {
            try
            {
                // Hardcoded admin ID for Stage 5
                int adminId = 123456789;
                
                var config = s_bl.Admin.GetConfig(adminId);
                
                // Update DependencyProperty for CurrentClock
                CurrentClock = config.Clock;
                
                CompanyAddress = config.CompanyAddress ?? string.Empty;
                MaxDeliveryDistance = config.MaxDeliveryDistance?.ToString() ?? string.Empty;
                AvgSpeedCar = config.AvgSpeedCar.ToString();
                AvgSpeedMotorcycle = config.AvgSpeedBike.ToString();
                AvgSpeedBicycle = config.AvgSpeedBicycle.ToString();
                AvgSpeedFoot = config.AvgSpeedOnFoot.ToString();
                OrderTakingTimeHours = config.OrderTakingTime.TotalHours.ToString("F1");
                RiskRangeHours = config.RiskRange.TotalHours.ToString("F1");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת התצורה:\n{ex.Message}", 
                              "שגיאה", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        #region Clock Advancement Click Event Handlers (as per course requirements)

        /// <summary>
        /// Advances the system clock by one minute
        /// </summary>
        private void btnAdvanceMinute_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Minute);
        }

        /// <summary>
        /// Advances the system clock by one hour
        /// </summary>
        private void btnAdvanceHour_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Hour);
        }

        /// <summary>
        /// Advances the system clock by one day
        /// </summary>
        private void btnAdvanceDay_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Day);
        }

        /// <summary>
        /// Advances the system clock by one week
        /// </summary>
        private void btnAdvanceWeek_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Week);
        }

        #endregion

        /// <summary>
        /// Advances the system clock by the specified time unit
        /// </summary>
        private void AdvanceClock(BO.TimeUnit unit)
        {
            try
            {
                // Hardcoded admin ID for Stage 5
                int adminId = 123456789;
                
                s_bl.Admin.AdvanceClock(adminId, unit);
                
                // Update DependencyProperty - this will automatically update the UI
                CurrentClock = s_bl.Admin.GetClock(adminId);
                
                MessageBox.Show($"השעון קודם ב-{GetTimeUnitHebrew(unit)}", 
                              "עדכון שעון", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בקידום השעון:\n{ex.Message}", 
                              "שגיאה", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Updates configuration in BL
        /// </summary>
        private void UpdateConfiguration()
        {
            try
            {
                // Hardcoded admin ID for Stage 5
                int adminId = 123456789;
                
                var config = s_bl.Admin.GetConfig(adminId);
                
                // Update editable fields
                config.CompanyAddress = CompanyAddress;
                
                if (!string.IsNullOrWhiteSpace(MaxDeliveryDistance) && 
                    double.TryParse(MaxDeliveryDistance, out double maxDist))
                {
                    config.MaxDeliveryDistance = maxDist;
                }
                
                if (double.TryParse(AvgSpeedCar, out double speedCar))
                    config.AvgSpeedCar = speedCar;
                
                if (double.TryParse(AvgSpeedMotorcycle, out double speedBike))
                    config.AvgSpeedBike = speedBike;
                
                if (double.TryParse(AvgSpeedBicycle, out double speedBicycle))
                    config.AvgSpeedBicycle = speedBicycle;
                
                if (double.TryParse(AvgSpeedFoot, out double speedFoot))
                    config.AvgSpeedOnFoot = speedFoot;
                
                if (double.TryParse(OrderTakingTimeHours, out double orderHours))
                    config.OrderTakingTime = TimeSpan.FromHours(orderHours);
                
                if (double.TryParse(RiskRangeHours, out double riskHours))
                    config.RiskRange = TimeSpan.FromHours(riskHours);
                
                s_bl.Admin.SetConfig(adminId, config);
                
                MessageBox.Show("משתני התצורה עודכנו בהצלחה!", 
                              "עדכון תצורה", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
                
                LoadConfiguration(); // Refresh display
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בעדכון התצורה:\n{ex.Message}", 
                              "שגיאה", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Opens Courier List window
        /// </summary>
        private void OpenCourierList()
        {
            var courierListWindow = new CourierListWindow();
            courierListWindow.ShowDialog();
            LoadConfiguration(); // Refresh after returning
        }

        /// <summary>
        /// Initializes database with sample data
        /// </summary>
        private void InitializeDatabase()
        {
            var result = MessageBox.Show(
                "האם אתה בטוח שברצונך לאתחל את בסיס הנתונים?\nפעולה זו תיצור נתונים התחלתיים.",
                "אישור אתחול",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Hardcoded admin ID for Stage 5
                    int adminId = 123456789;
                    
                    s_bl.Admin.InitializeDB(adminId);
                    
                    MessageBox.Show("בסיס הנתונים אותחל בהצלחה!", 
                                  "אתחול בסיס נתונים", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
                    
                    LoadConfiguration(); // Refresh
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"שגיאה באתחול בסיס הנתונים:\n{ex.Message}", 
                                  "שגיאה", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Resets database (clears all data)
        /// </summary>
        private void ResetDatabase()
        {
            var result = MessageBox.Show(
                "⚠️ אזהרה! ⚠️\n\nהאם אתה בטוח שברצונך לאפס את בסיס הנתונים?\nכל הנתונים יימחקו!\n\nפעולה זו בלתי הפיכה!",
                "אישור איפוס",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Hardcoded admin ID for Stage 5
                    int adminId = 123456789;
                    
                    s_bl.Admin.ResetDB(adminId);
                    
                    MessageBox.Show("בסיס הנתונים אופס בהצלחה!", 
                                  "איפוס בסיס נתונים", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
                    
                    LoadConfiguration(); // Refresh
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"שגיאה באיפוס בסיס הנתונים:\n{ex.Message}", 
                                  "שגיאה", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Helper method to get Hebrew name for TimeUnit
        /// </summary>
        private string GetTimeUnitHebrew(BO.TimeUnit unit)
        {
            return unit switch
            {
                BO.TimeUnit.Minute => "דקה",
                BO.TimeUnit.Hour => "שעה",
                BO.TimeUnit.Day => "יום",
                BO.TimeUnit.Week => "שבוע",
                _ => "יחידת זמן"
            };
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}