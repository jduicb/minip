using System;
using System.Windows;
using System.Windows.Input;

namespace PL
{
    /// <summary>
    /// Main application window.
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;

        // Stage 7 - ObserverMutex for each observer
        private readonly Helpers.ObserverMutex _clockMutex = new();
        private readonly Helpers.ObserverMutex _configMutex = new();

        #region Dependency Properties

        /// <summary>
        /// Current application time.
        /// </summary>
        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }

        /// <summary>
        /// Dependency property for <see cref="CurrentTime"/>.
        /// </summary>
        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow));

        /// <summary>
        /// Current configuration values.
        /// </summary>
        public BO.Config Configuration
        {
            get { return (BO.Config)GetValue(ConfigurationProperty); }
            set { SetValue(ConfigurationProperty, value); }
        }

        /// <summary>
        /// Dependency property for <see cref="Configuration"/>.
        /// </summary>
        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(MainWindow));

        #endregion

        /// <summary>
        /// Initializes a new instance of the main window.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            LoadConfiguration();

            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
        }

        /// <summary>
        /// Registers observers when the window is loaded.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event args.</param>
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            RegisterObservers();
        }

        /// <summary>
        /// Unregisters observers when the window is closed.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event args.</param>
        private void MainWindow_Closed(object? sender, EventArgs e)
        {
            UnregisterObservers();
        }

        #region Observer Management

        /// <summary>
        /// Registers observers for configuration and clock updates.
        /// </summary>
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

        /// <summary>
        /// Unregisters observers from configuration and clock updates.
        /// </summary>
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

        /// <summary>
        /// Loads configuration from the business layer.
        /// </summary>
        private void LoadConfiguration()
        {
            if (_configMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    var config = s_bl.Admin.GetConfig(AppConstants.TEMP_ADMIN_ID);
                    Configuration = config;
                    CurrentTime = config.Clock;
                }
                catch (BO.BlException)
                {
                    MessageBox.Show(
                        "An error occurred while loading configuration data. Please try again.",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
                catch (Exception)
                {
                    MessageBox.Show(
                        "An unexpected system error occurred while loading configuration data.",
                        "System Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }

                if (await _configMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    LoadConfiguration();
            });
        }

        /// <summary>
        /// Updates the current time from the business layer clock.
        /// </summary>
        private void UpdateCurrentTime()
        {
            if (_clockMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    var clock = s_bl.Admin.GetClock(AppConstants.TEMP_ADMIN_ID);
                    CurrentTime = clock;
                }
                catch
                {
                    // Suppress errors during update
                }

                if (await _clockMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    UpdateCurrentTime();
            });
        }

        #endregion

        #region Click Event Handlers

        /// <summary>
        /// Advances the clock by one minute.
        /// </summary>
        private void AdvanceMinute_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Minute);
        }

        /// <summary>
        /// Advances the clock by one hour.
        /// </summary>
        private void AdvanceHour_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Hour);
        }

        /// <summary>
        /// Advances the clock by one day.
        /// </summary>
        private void AdvanceDay_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Day);
        }

        /// <summary>
        /// Advances the clock by one week.
        /// </summary>
        private void AdvanceWeek_Click(object sender, RoutedEventArgs e)
        {
            AdvanceClock(BO.TimeUnit.Week);
        }

        /// <summary>
        /// Advances the clock by the given unit.
        /// </summary>
        /// <param name="timeUnit">Time unit to advance.</param>
        private void AdvanceClock(BO.TimeUnit timeUnit)
        {
            try
            {
                s_bl.Admin.AdvanceClock(AppConstants.TEMP_ADMIN_ID, timeUnit);
            }
            catch (BO.BlException)
            {
                MessageBox.Show(
                    "An error occurred while advancing the clock. Please check configuration and try again.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected system error occurred while advancing the clock.",
                    "System Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Saves configuration changes.
        /// </summary>
        private void UpdateConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.SetConfig(AppConstants.TEMP_ADMIN_ID, Configuration);
                MessageBox.Show(
                    "Configuration updated successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (BO.BlInvalidArgumentException ex)
            {
                MessageBox.Show(
                    $"Invalid configuration values:\n{ex.Message}",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (BO.BlException)
            {
                MessageBox.Show(
                    "An error occurred while updating the configuration. Please try again.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected system error occurred while updating the configuration.",
                    "System Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Opens the courier list window.
        /// </summary>
        private void OpenCourierList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Courier.CourierListWindow.ShowInstance();
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected system error occurred while opening the courier management screen.",
                    "System Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Opens the order list window.
        /// </summary>
        private void OpenOrderList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Order.OrderListWindow.ShowInstance();
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected system error occurred while opening the order management screen.",
                    "System Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Initializes the database with sample data.
        /// </summary>
        private void InitializeDatabase_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to initialize the system with sample data?\n\nThis will delete all existing data.",
                "Confirm Initialization",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                Mouse.OverrideCursor = Cursors.Wait;

                s_bl.Admin.InitializeDB(AppConstants.TEMP_ADMIN_ID);

                MessageBox.Show(
                    "System initialized successfully with sample data!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (BO.BlException)
            {
                MessageBox.Show(
                    "An error occurred while initializing the system. Please try again.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected system error occurred while initializing the system.",
                    "System Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        /// <summary>
        /// Resets the database by deleting all data.
        /// </summary>
        private void ResetDatabase_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to delete all data in the system?\n\nThis action cannot be undone!",
                "Confirm Deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                Mouse.OverrideCursor = Cursors.Wait;

                s_bl.Admin.ResetDB(AppConstants.TEMP_ADMIN_ID);

                MessageBox.Show(
                    "All data deleted successfully.",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (BO.BlException)
            {
                MessageBox.Show(
                    "An error occurred while resetting the system. Please try again.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected system error occurred while resetting the system.",
                    "System Error",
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
