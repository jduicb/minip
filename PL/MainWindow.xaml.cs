using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using PL.Courier;
using System.Linq;

namespace PL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// Main management window for the delivery system
    /// Uses Data Binding with DependencyProperty
    /// Implements Observer pattern for Clock and Configuration updates
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;

        #region Dependency Properties

        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }

        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow),
                new PropertyMetadata(DateTime.Now));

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

            OpenCourierListCommand = new RelayCommand(OpenCourierList);
            InitializeDatabaseCommand = new RelayCommand(InitializeDatabase);
            ResetDatabaseCommand = new RelayCommand(ResetDatabase);

            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
        }

        #region Window Events

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                CurrentTime = s_bl.Admin.GetClock(AppConstants.TEMP_ADMIN_ID);
                Configuration = s_bl.Admin.GetConfig(AppConstants.TEMP_ADMIN_ID);

                s_bl.Admin.AddClockObserver(ClockObserver);
                s_bl.Admin.AddConfigObserver(ConfigObserver);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading main screen:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void MainWindow_Closed(object? sender, EventArgs e)
        {
            try
            {
                s_bl.Admin.RemoveClockObserver(ClockObserver);
                s_bl.Admin.RemoveConfigObserver(ConfigObserver);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error removing observers: {ex.Message}");
            }
        }

        #endregion

        #region Observers

        private async void ClockObserver()
        {
            try
            {
                await Dispatcher.InvokeAsync(() =>
                {
                    CurrentTime = s_bl.Admin.GetClock(AppConstants.TEMP_ADMIN_ID);
                }, System.Windows.Threading.DispatcherPriority.Background);
            }
            catch (Exception ex)
            {
                await Dispatcher.InvokeAsync(() =>
                {
                    MessageBox.Show($"Error updating clock:\n{ex.Message}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                });
            }
        }

        private async void ConfigObserver()
        {
            try
            {
                await Dispatcher.InvokeAsync(() =>
                {
                    Configuration = s_bl.Admin.GetConfig(AppConstants.TEMP_ADMIN_ID);
                }, System.Windows.Threading.DispatcherPriority.Background);
            }
            catch (Exception ex)
            {
                await Dispatcher.InvokeAsync(() =>
                {
                    MessageBox.Show($"Error updating configuration:\n{ex.Message}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                });
            }
        }

        #endregion

        #region Clock Advancement

        private void btnAdvanceMinute_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Minute);
        }

        private void btnAdvanceHour_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Hour);
        }

        private void btnAdvanceDay_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Day);
        }

        private void btnAdvanceWeek_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Week);
        }

        private void AdvanceClock(BO.TimeUnit unit)
        {
            try
            {
                s_bl.Admin.AdvanceClock(AppConstants.TEMP_ADMIN_ID, unit);
                
                MessageBox.Show($"Clock advanced by {GetTimeUnitEnglish(unit)}", 
                              "Clock Update", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error advancing clock:\n{ex.Message}", 
                              "Error", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        #endregion

        #region Configuration

        private void btnUpdateConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.SetConfig(AppConstants.TEMP_ADMIN_ID, Configuration);
                
                MessageBox.Show("Configuration settings updated successfully!", 
                              "Update Configuration", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating configuration:\n{ex.Message}", 
                              "Error", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Error);
            }
        }

        #endregion

        #region Navigation

        private void OpenCourierList()
        {
            var courierListWindow = new CourierListWindow();
            courierListWindow.Show();
        }

        #endregion

        #region Database Operations

        private void InitializeDatabase()
        {
            System.Diagnostics.Debug.WriteLine("InitializeDatabase called");
            
            var result = MessageBox.Show(
                "Are you sure you want to initialize the database?\nThis will create initial data.",
                "Confirm Initialization",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            
            System.Diagnostics.Debug.WriteLine($"User response: {result}");
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("Starting initialization...");
                    Mouse.OverrideCursor = Cursors.Wait;
                    
                    CloseAllWindowsExceptMain();
                    
                    System.Diagnostics.Debug.WriteLine("Calling s_bl.Admin.InitializeDB...");
                    s_bl.Admin.InitializeDB(AppConstants.TEMP_ADMIN_ID);
                    System.Diagnostics.Debug.WriteLine("InitializeDB completed successfully");
                    
                    MessageBox.Show("Database initialized successfully!", 
                                  "Database Initialization", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR in InitializeDatabase: {ex}");
                    MessageBox.Show($"Error initializing database:\n\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}", 
                                  "Error", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Error);
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                    System.Diagnostics.Debug.WriteLine("InitializeDatabase finished");
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("User cancelled initialization");
            }
        }

        private void ResetDatabase()
        {
            System.Diagnostics.Debug.WriteLine("ResetDatabase called");
            
            var result = MessageBox.Show(
                "⚠️ WARNING! ⚠️\n\nAre you sure you want to reset the database?\nAll data will be deleted!\n\nThis action is irreversible!",
                "Confirm Reset",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            
            System.Diagnostics.Debug.WriteLine($"User response: {result}");
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine("Starting reset...");
                    Mouse.OverrideCursor = Cursors.Wait;
                    
                    CloseAllWindowsExceptMain();
                    
                    System.Diagnostics.Debug.WriteLine("Calling s_bl.Admin.ResetDB...");
                    s_bl.Admin.ResetDB(AppConstants.TEMP_ADMIN_ID);
                    System.Diagnostics.Debug.WriteLine("ResetDB completed successfully");
                    
                    MessageBox.Show("Database reset successfully!", 
                                  "Database Reset", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR in ResetDatabase: {ex}");
                    MessageBox.Show($"Error resetting database:\n\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}", 
                                  "Error", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Error);
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                    System.Diagnostics.Debug.WriteLine("ResetDatabase finished");
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("User cancelled reset");
            }
        }

        private void CloseAllWindowsExceptMain()
        {
            var windowsToClose = Application.Current.Windows
                .Cast<Window>()
                .Where(w => w != this)
                .ToList();
            
            foreach (var window in windowsToClose)
            {
                try
                {
                    window.Close();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error closing window: {ex.Message}");
                }
            }
        }

        #endregion

        #region Helpers

        private string GetTimeUnitEnglish(BO.TimeUnit unit)
        {
            return unit switch
            {
                BO.TimeUnit.Minute => "1 minute",
                BO.TimeUnit.Hour => "1 hour",
                BO.TimeUnit.Day => "1 day",
                BO.TimeUnit.Week => "1 week",
                _ => "time unit"
            };
        }

        #endregion
    }
}