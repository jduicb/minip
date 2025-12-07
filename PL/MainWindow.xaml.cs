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

        public MainWindow()
        {
            InitializeComponent();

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

        private void ClockObserver()
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    CurrentTime = s_bl.Admin.GetClock(AppConstants.TEMP_ADMIN_ID);
                });
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Error updating clock:\n{ex.Message}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                });
            }
        }

        private void ConfigObserver()
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    Configuration = s_bl.Admin.GetConfig(AppConstants.TEMP_ADMIN_ID);
                });
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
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
                if (Configuration == null)
                {
                    MessageBox.Show("Configuration is not loaded. Please restart the application.",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    return;
                }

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

        private void btnOpenCourierList_Click(object sender, RoutedEventArgs e)
        {
            var courierListWindow = new CourierListWindow();
            courierListWindow.Show();
        }

        private void btnOpenOrderList_Click(object sender, RoutedEventArgs e)
        {
            var orderListWindow = new Order.OrderListWindow();
            orderListWindow.Show();
        }

        #endregion

        #region Database Operations

        private void InitializeDatabase_Click(object sender, RoutedEventArgs e)
        {
            // Check if there are open windows
            var openWindows = Application.Current.Windows.Cast<Window>().Where(w => w != this).ToList();
            if (openWindows.Any())
            {
                var windowWarning = MessageBox.Show(
                    $"There are {openWindows.Count} open window(s). They will be closed.\n\n" +
                    "Do you want to continue?",
                    "Warning - Open Windows",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (windowWarning != MessageBoxResult.Yes)
                    return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to initialize the database?\nThis will recreate initial sample data.",
                "Initialize Database",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                foreach (Window win in openWindows)
                {
                    win.Close();
                }

                Mouse.OverrideCursor = Cursors.Wait;

                s_bl.Admin.InitializeDB(AppConstants.TEMP_ADMIN_ID);

                MessageBox.Show(
                    "Database was initialized successfully.",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error while initializing database",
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
            // Check if there are open windows
            var openWindows = Application.Current.Windows.Cast<Window>().Where(w => w != this).ToList();
            if (openWindows.Any())
            {
                var windowWarning = MessageBox.Show(
                    $"There are {openWindows.Count} open window(s). They will be closed.\n\n" +
                    "Do you want to continue?",
                    "Warning - Open Windows",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (windowWarning != MessageBoxResult.Yes)
                    return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to reset the database?\nAll data will be deleted.",
                "Reset Database",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                foreach (Window win in openWindows)
                {
                    win.Close();
                }

                Mouse.OverrideCursor = Cursors.Wait;

                s_bl.Admin.ResetDB(AppConstants.TEMP_ADMIN_ID);

                MessageBox.Show(
                    "Database was reset successfully.",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error while resetting database",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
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