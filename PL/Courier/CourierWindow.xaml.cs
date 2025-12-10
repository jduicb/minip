using System;
using System.Windows;

namespace PL.Courier
{
    /// <summary>
    /// Interaction logic for CourierWindow.xaml
    /// Window for adding/editing courier details
    /// </summary>
    public partial class CourierWindow : Window
    {
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
        private readonly int _courierId;

        #region Dependency Properties

        public BO.Courier? CurrentCourier
        {
            get { return (BO.Courier?)GetValue(CurrentCourierProperty); }
            set { SetValue(CurrentCourierProperty, value); }
        }

        public static readonly DependencyProperty CurrentCourierProperty =
            DependencyProperty.Register("CurrentCourier", typeof(BO.Courier), typeof(CourierWindow));

        public string WindowTitle
        {
            get { return (string)GetValue(WindowTitleProperty); }
            set { SetValue(WindowTitleProperty, value); }
        }

        public static readonly DependencyProperty WindowTitleProperty =
            DependencyProperty.Register("WindowTitle", typeof(string), typeof(CourierWindow),
                new PropertyMetadata("Add New Courier"));

        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }

        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(CourierWindow),
                new PropertyMetadata("Add"));

        public bool IsEditMode => _courierId != 0;

        #endregion

        public CourierWindow(int id = 0)
        {
            _courierId = id;

            // Set WindowTitle and ButtonText BEFORE InitializeComponent
            if (_courierId == 0)
            {
                WindowTitle = "Add New Courier";
                ButtonText = "Add";
            }
            else
            {
                WindowTitle = "Edit Existing Courier";
                ButtonText = "Update";
            }

            InitializeComponent();

            // Load courier data
            LoadCourier();

            Loaded += CourierWindow_Loaded;
            Closed += CourierWindow_Closed;
        }

        #region Observer Management

        private void CourierWindow_Loaded(object sender, RoutedEventArgs e)
        {
            RegisterObserver();
        }

        private void CourierWindow_Closed(object? sender, EventArgs e)
        {
            UnregisterObserver();
        }

        private void RegisterObserver()
        {
            if (CurrentCourier is not null && CurrentCourier.Id != 0)
            {
                try
                {
                    s_bl.Courier.AddObserver(CurrentCourier.Id, CourierObserver);
                }
                catch
                {
                    // Suppress errors during registration
                }
            }
        }

        private void UnregisterObserver()
        {
            try
            {
                if (CurrentCourier is not null && CurrentCourier.Id != 0)
                    s_bl.Courier.RemoveObserver(CurrentCourier.Id, CourierObserver);
            }
            catch
            {
                // Suppress errors during cleanup
            }
        }

        private void CourierObserver()
        {
            try
            {
                if (CurrentCourier is null) return;
                var updated = s_bl.Courier.GetCourierDetails(AppConstants.TEMP_ADMIN_ID, CurrentCourier.Id);

                if (Dispatcher.CheckAccess())
                {
                    CurrentCourier = updated;
                }
                else
                {
                    Dispatcher.Invoke(() => CurrentCourier = updated);
                }
            }
            catch
            {
                // Suppress errors during update
            }
        }

        #endregion

        #region Data Loading

        private void LoadCourier()
        {
            if (_courierId == 0)
            {
                CurrentCourier = new BO.Courier
                {
                    Id = 0,
                    FullName = string.Empty,
                    PhoneNumber = string.Empty,
                    Email = string.Empty,
                    Password = string.Empty,
                    IsActive = true,
                    DeliveryType = BO.DeliveryType.Foot,
                    MaxDistance = null,
                    StartDate = s_bl.Admin.GetClock(AppConstants.TEMP_ADMIN_ID),
                    OnTimeDeliveries = 0,
                    LateDeliveries = 0,
                    CurrentOrder = null
                };
            }
            else
            {
                try
                {
                    CurrentCourier = s_bl.Courier.GetCourierDetails(AppConstants.TEMP_ADMIN_ID, _courierId);
                }
                catch (BO.BlDoesNotExistException ex)
                {
                    MessageBox.Show($"Courier not found:\n{ex.Message}",
                                  "Courier Not Found",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    CurrentCourier = new BO.Courier { Id = _courierId };
                }
                catch (BO.BlAuthorizationException ex)
                {
                    MessageBox.Show($"Access denied:\n{ex.Message}",
                                  "Access Denied",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    CurrentCourier = new BO.Courier { Id = _courierId };
                }
                catch (BO.BlException ex)
                {
                    MessageBox.Show($"Failed to load courier:\n{ex.Message}",
                                  "Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    CurrentCourier = new BO.Courier { Id = _courierId };
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An unexpected error occurred:\n{ex.Message}",
                                  "System Error",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                    CurrentCourier = new BO.Courier { Id = _courierId };
                }
            }
        }

        #endregion

        #region Click Event Handlers

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentCourier == null)
                return;

            try
            {
                if (_courierId == 0)
                {
                    s_bl.Courier.AddCourier(AppConstants.TEMP_ADMIN_ID, CurrentCourier);
                    MessageBox.Show("Courier added successfully!",
                                  "Success",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                }
                else
                {
                    s_bl.Courier.UpdateCourier(AppConstants.TEMP_ADMIN_ID, CurrentCourier);
                    MessageBox.Show("Courier updated successfully!",
                                  "Success",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                }

                Close();
            }
            catch (BO.BlInvalidArgumentException ex)
            {
                MessageBox.Show($"Invalid input:\n{ex.Message}",
                              "Validation Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
            catch (BO.BlAlreadyExistsException ex)
            {
                MessageBox.Show($"Courier already exists:\n{ex.Message}\n\nPlease use a different ID number.",
                              "Duplicate Courier",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
            catch (BO.BlCourierBusyException ex)
            {
                MessageBox.Show($"Cannot update courier:\n{ex.Message}",
                              "Courier Busy",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
            catch (BO.BlAuthorizationException ex)
            {
                MessageBox.Show($"Access denied:\n{ex.Message}",
                              "Access Denied",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
            catch (BO.BlException ex)
            {
                MessageBox.Show($"Failed to save courier:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred:\n{ex.Message}",
                              "System Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentCourier == null || _courierId == 0)
                return;

            var result = MessageBox.Show($"Are you sure you want to delete courier {CurrentCourier.Id}?\n\nThis action cannot be undone.",
                                         "Confirm Deletion",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                s_bl.Courier.DeleteCourier(AppConstants.TEMP_ADMIN_ID, CurrentCourier.Id);
                MessageBox.Show("Courier deleted successfully.",
                              "Success",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
                Close();
            }
            catch (BO.BlCourierHasHistoryException ex)
            {
                MessageBox.Show($"Cannot delete courier:\n{ex.Message}\n\nCouriers with delivery history cannot be deleted.",
                              "Deletion Not Allowed",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
            catch (BO.BlDoesNotExistException ex)
            {
                MessageBox.Show($"Courier not found:\n{ex.Message}",
                              "Courier Not Found",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
            catch (BO.BlAuthorizationException ex)
            {
                MessageBox.Show($"Access denied:\n{ex.Message}",
                              "Access Denied",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
            catch (BO.BlException ex)
            {
                MessageBox.Show($"Failed to delete courier:\n{ex.Message}",
                              "Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred:\n{ex.Message}",
                              "System Error",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        #endregion
    }
}
