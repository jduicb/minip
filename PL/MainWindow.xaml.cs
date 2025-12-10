using System;
using System.Windows;
using System.Windows.Input;

namespace PL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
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
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow));

        public BO.Config Configuration
        {
            get { return (BO.Config)GetValue(ConfigurationProperty); }
            set { SetValue(ConfigurationProperty, value); }
        }

        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(MainWindow));

        #endregion

        public MainWindow()
        {
            InitializeComponent();

            LoadConfiguration();

            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            RegisterObservers();
        }

        private void MainWindow_Closed(object? sender, System.EventArgs e)
        {
            UnregisterObservers();
        }

        #region Observer Management

        private void RegisterObservers()
        {
            try
            {
                s_bl.Admin.AddClockObserver(UpdateCurrentTime);
                s_bl.Admin.AddConfigObserver(LoadConfiguration);
            }
            catch
            {
                // Suppress errors during registration
            }
        }

        private void UnregisterObservers()
        {
            try
            {
                s_bl.Admin.RemoveClockObserver(UpdateCurrentTime);
                s_bl.Admin.RemoveConfigObserver(LoadConfiguration);
            }
            catch
            {
                // Suppress errors during cleanup
            }
        }

        #endregion

        #region Data Loading

        private void LoadConfiguration()
        {
            try
            {
                var config = s_bl.Admin.GetConfig(AppConstants.TEMP_ADMIN_ID);
                
                if (Dispatcher.CheckAccess())
                {
                    Configuration = config;
                    CurrentTime = config.Clock;
                }
                else
                {
                    Dispatcher.Invoke(() =>
                    {
                        Configuration = config;
                        CurrentTime = config.Clock;
                    });
                }
            }
            catch (BO.BlException ex)
            {
                MessageBox.Show($"Failed to load configuration:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void UpdateCurrentTime()
        {
            try
            {
                var clock = s_bl.Admin.GetClock(AppConstants.TEMP_ADMIN_ID);
                
                if (Dispatcher.CheckAccess())
                {
                    CurrentTime = clock;
                }
                else
                {
                    Dispatcher.Invoke(() => CurrentTime = clock);
                }
            }
            catch
            {
                // Suppress errors during update
            }
        }

        #endregion

        #region Click Event Handlers

        private void AdvanceMinute_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Minute);
        }

        private void AdvanceHour_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Hour);
        }

        private void AdvanceDay_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Day);
        }

        private void AdvanceWeek_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Week);
        }

        private void AdvanceClock(BO.TimeUnit timeUnit)
        {
            try
            {
                s_bl.Admin.AdvanceClock(AppConstants.TEMP_ADMIN_ID, timeUnit);
                // Observers will update CurrentTime/Configuration, no manual reload here
            }
            catch (BO.BlException ex)
            {
                MessageBox.Show($"Failed to advance clock:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void UpdateConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.SetConfig(AppConstants.TEMP_ADMIN_ID, Configuration);
                MessageBox.Show("Configuration updated successfully!",
                              "Success",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
            }
            catch (BO.BlInvalidArgumentException ex)
            {
                MessageBox.Show($"Invalid configuration values:\n{ex.Message}",
                              "Validation Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
            catch (BO.BlException ex)
            {
                MessageBox.Show($"Failed to update configuration:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void OpenCourierList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var courierListWindow = new Courier.CourierListWindow();
                courierListWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open courier management screen:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void OpenOrderList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var orderListWindow = new Order.OrderListWindow();
                orderListWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open order management screen:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void InitializeDatabase_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to initialize the system with sample data?\n\nThis will delete all existing data.",
                                         "Confirm Initialization",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                
                s_bl.Admin.InitializeDB(AppConstants.TEMP_ADMIN_ID);
                
                MessageBox.Show("System initialized successfully with sample data!",
                              "Success",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
                // Observers will update configuration; no manual LoadConfiguration here
            }
            catch (BO.BlException ex)
            {
                MessageBox.Show($"Failed to initialize system:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        private void ResetDatabase_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete all data in the system?\n\nThis action cannot be undone!",
                                         "Confirm Deletion",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                
                s_bl.Admin.ResetDB(AppConstants.TEMP_ADMIN_ID);
                
                MessageBox.Show("All data deleted successfully.",
                              "Success",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
                // Observers will update configuration; no manual LoadConfiguration here
            }
            catch (BO.BlException ex)
            {
                MessageBox.Show($"Failed to reset system:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        #endregion
    }
}
