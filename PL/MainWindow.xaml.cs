using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using PL.Courier;
using System.Linq; // Add this line

namespace PL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// Main management window for the delivery system (Stage 5)
    /// Uses Data Binding with DependencyProperty (as per course requirements)
    /// Implements Observer pattern for Clock and Configuration updates
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;

        public event PropertyChangedEventHandler? PropertyChanged;

        #region Dependency Properties

        /// <summary>
        /// DependencyProperty for CurrentTime (System Clock Display)
        /// </summary>
        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }

        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow),
                new PropertyMetadata(DateTime.Now));

        /// <summary>
        /// DependencyProperty for Configuration (Configuration Object)
        /// </summary>
        public BO.Config Configuration
        {
            get { return (BO.Config)GetValue(ConfigurationProperty); }
            set { SetValue(ConfigurationProperty, value); }
        }

        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(MainWindow),
                new PropertyMetadata(null));

        #endregion

        #region Commands

        public ICommand OpenCourierListCommand { get; }
        public ICommand InitializeDatabaseCommand { get; }
        public ICommand ResetDatabaseCommand { get; }

        #endregion

        public MainWindow()
        {
            InitializeComponent();
            // DataContext is now set in XAML using RelativeSource binding

            // Initialize commands
            OpenCourierListCommand = new RelayCommand(OpenCourierList);
            InitializeDatabaseCommand = new RelayCommand(InitializeDatabase);
            ResetDatabaseCommand = new RelayCommand(ResetDatabase);

            // Register Loaded event handler (as per course requirements)
            Loaded += MainWindow_Loaded;
            
            // Register Closed event handler (as per course requirements)
            Closed += MainWindow_Closed;
        }

        #region Window Loaded Event (as per course requirements)

        /// <summary>
        /// Handles the window Loaded event
        /// Initializes clock and configuration, and registers observers
        /// </summary>
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Hardcoded admin ID for Stage 5
                int adminId = 123456789;

                // Initialize CurrentTime from BL
                CurrentTime = s_bl.Admin.GetClock(adminId);

                // Initialize Configuration from BL
                Configuration = s_bl.Admin.GetConfig(adminId);

                // Register clock observer
                s_bl.Admin.AddClockObserver(ClockObserver);

                // Register configuration observer
                s_bl.Admin.AddConfigObserver(ConfigObserver);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת המסך:\n{ex.Message}",
                              "שגיאה",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        #endregion

        #region Observers (as per course requirements)

        /// <summary>
        /// Observer method for clock changes
        /// Called by BL.ObserverManager whenever the system clock is updated
        /// </summary>
        private void ClockObserver()
        {
            try
            {
                // Hardcoded admin ID for Stage 5
                int adminId = 123456789;

                // Update CurrentTime DependencyProperty - this will automatically update the UI
                // Must use Dispatcher because this might be called from a different thread
                Dispatcher.Invoke(() =>
                {
                    CurrentTime = s_bl.Admin.GetClock(adminId);
                });
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"שגיאה בעדכון השעון:\n{ex.Message}",
                                  "שגיאה",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                });
            }
        }

        /// <summary>
        /// Observer method for configuration changes
        /// Called by BL.ObserverManager whenever any configuration variable is updated
        /// </summary>
        private void ConfigObserver()
        {
            try
            {
                // Hardcoded admin ID for Stage 5
                int adminId = 123456789;

                // Update Configuration DependencyProperty - this will automatically update the UI
                // Must use Dispatcher because this might be called from a different thread
                Dispatcher.Invoke(() =>
                {
                    Configuration = s_bl.Admin.GetConfig(adminId);
                });
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"שגיאה בעדכון התצורה:\n{ex.Message}",
                                  "שגיאה",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                });
            }
        }

        #endregion

        #region Window Closed Event (as per course requirements)

        /// <summary>
        /// Handles the window Closed event
        /// Unregisters observers to prevent memory leaks
        /// </summary>
        private void MainWindow_Closed(object? sender, EventArgs e)
        {
            try
            {
                // Remove clock observer
                s_bl.Admin.RemoveClockObserver(ClockObserver);

                // Remove configuration observer
                s_bl.Admin.RemoveConfigObserver(ConfigObserver);
            }
            catch (Exception ex)
            {
                // Log error but don't show MessageBox as window is closing
                System.Diagnostics.Debug.WriteLine($"Error removing observers: {ex.Message}");
            }
        }

        #endregion

        /// <summary>
        /// Loads current configuration from BL
        /// </summary>
        private void LoadConfiguration()
        {
            try
            {
                // Hardcoded admin ID for Stage 5
                int adminId = 123456789;
                
                // Load configuration object as DependencyProperty
                Configuration = s_bl.Admin.GetConfig(adminId);
                
                // Update CurrentTime separately
                CurrentTime = Configuration.Clock;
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
                
                // Note: CurrentTime will be updated automatically via ClockObserver
                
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
        /// Click event handler for Update Configuration button (as per course requirements)
        /// </summary>
        private void btnUpdateConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Hardcoded admin ID for Stage 5
                int adminId = 123456789;
                
                // Update configuration in BL using the Configuration DependencyProperty
                s_bl.Admin.SetConfig(adminId, Configuration);
                
                MessageBox.Show("משתני התצורה עודכנו בהצלחה!", 
                              "עדכון תצורה", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
                
                // Note: Configuration will be updated automatically via ConfigObserver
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
            courierListWindow.Show(); // Use Show() instead of ShowDialog() to allow access to main window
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
                    // Change cursor to hourglass during initialization
                    Mouse.OverrideCursor = Cursors.Wait;
                    
                    // Close all windows except main window
                    CloseAllWindowsExceptMain();
                    
                    // Hardcoded admin ID for Stage 5
                    int adminId = 123456789;
                    
                    s_bl.Admin.InitializeDB(adminId);
                    
                    MessageBox.Show("בסיס הנתונים אותחל בהצלחה!", 
                                  "אתחול בסיס נתונים", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
                    
                    // Configuration is automatically updated via ConfigObserver
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"שגיאה באתחול בסיס הנתונים:\n{ex.Message}", 
                                  "שגיאה", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Error);
                }
                finally
                {
                    // Restore cursor
                    Mouse.OverrideCursor = null;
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
                    // Change cursor to hourglass during reset
                    Mouse.OverrideCursor = Cursors.Wait;
                    
                    // Close all windows except main window
                    CloseAllWindowsExceptMain();
                    
                    // Hardcoded admin ID for Stage 5
                    int adminId = 123456789;
                    
                    s_bl.Admin.ResetDB(adminId);
                    
                    MessageBox.Show("בסיס הנתונים אופס בהצלחה!", 
                                  "איפוס בסיס נתונים", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
                    
                    // Configuration is automatically updated via ConfigObserver
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"שגיאה באיפוס בסיס הנתונים:\n{ex.Message}", 
                                  "שגיאה", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Error);
                }
                finally
                {
                    // Restore cursor
                    Mouse.OverrideCursor = null;
                }
            }
        }

        /// <summary>
        /// Closes all windows except the main window
        /// </summary>
        private void CloseAllWindowsExceptMain()
        {
            // Get all windows except main window
            var windowsToClose = Application.Current.Windows
                .Cast<Window>()
                .Where(w => w != this)
                .ToList();
            
            // Close each window
            foreach (var window in windowsToClose)
            {
                window.Close();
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