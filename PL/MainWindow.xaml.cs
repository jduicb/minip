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
                int adminId = 123456789;

                CurrentTime = s_bl.Admin.GetClock(adminId);
                Configuration = s_bl.Admin.GetConfig(adminId);

                s_bl.Admin.AddClockObserver(ClockObserver);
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
                int adminId = 123456789;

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

        private void ConfigObserver()
        {
            try
            {
                int adminId = 123456789;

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
                int adminId = 123456789;
                
                s_bl.Admin.AdvanceClock(adminId, unit);
                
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

        #endregion

        #region Configuration

        private void btnUpdateConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int adminId = 123456789;
                
                s_bl.Admin.SetConfig(adminId, Configuration);
                
                MessageBox.Show("משתני התצורה עודכנו בהצלחה!", 
                              "עדכון תצורה", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בעדכון התצורה:\n{ex.Message}", 
                              "שגיאה", 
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
            var result = MessageBox.Show(
                "האם אתה בטוח שברצונך לאתחל את בסיס הנתונים?\nפעולה זו תיצור נתונים התחלתיים.",
                "אישור אתחול",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    
                    CloseAllWindowsExceptMain();
                    
                    int adminId = 123456789;
                    
                    s_bl.Admin.InitializeDB(adminId);
                    
                    MessageBox.Show("בסיס הנתונים אותחל בהצלחה!", 
                                  "אתחול בסיס נתונים", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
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
                    Mouse.OverrideCursor = null;
                }
            }
        }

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
                    Mouse.OverrideCursor = Cursors.Wait;
                    
                    CloseAllWindowsExceptMain();
                    
                    int adminId = 123456789;
                    
                    s_bl.Admin.ResetDB(adminId);
                    
                    MessageBox.Show("בסיס הנתונים אופס בהצלחה!", 
                                  "איפוס בסיס נתונים", 
                                  MessageBoxButton.OK, 
                                  MessageBoxImage.Information);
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
                    Mouse.OverrideCursor = null;
                }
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

        #endregion
    }
}