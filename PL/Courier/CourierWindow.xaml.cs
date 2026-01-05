using System;
using System.Windows;

namespace PL.Courier
{
    /// <summary>
    /// Window for adding or editing courier details.
    /// </summary>
    public partial class CourierWindow : Window
    {
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
        private readonly int _courierId;

        // Stage 7 - ObserverMutex for courier observer
        private readonly Helpers.ObserverMutex _courierMutex = new();

        #region Dependency Properties

        /// <summary>
        /// The courier currently edited or displayed.
        /// </summary>
        public BO.Courier? CurrentCourier
        {
            get { return (BO.Courier?)GetValue(CurrentCourierProperty); }
            set { SetValue(CurrentCourierProperty, value); }
        }

        /// <summary>
        /// Dependency property for <see cref="CurrentCourier"/>.
        /// </summary>
        public static readonly DependencyProperty CurrentCourierProperty =
            DependencyProperty.Register("CurrentCourier", typeof(BO.Courier), typeof(CourierWindow));

        /// <summary>
        /// Window title text.
        /// </summary>
        public string WindowTitle
        {
            get { return (string)GetValue(WindowTitleProperty); }
            set { SetValue(WindowTitleProperty, value); }
        }

        /// <summary>
        /// Dependency property for <see cref="WindowTitle"/>.
        /// </summary>
        public static readonly DependencyProperty WindowTitleProperty =
            DependencyProperty.Register("WindowTitle", typeof(string), typeof(CourierWindow),
                new PropertyMetadata("Add New Courier"));

        /// <summary>
        /// Text for the main action button.
        /// </summary>
        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }

        /// <summary>
        /// Dependency property for <see cref="ButtonText"/>.
        /// </summary>
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(CourierWindow),
                new PropertyMetadata("Add"));

        /// <summary>
        /// Indicates whether the window is in edit mode.
        /// </summary>
        public bool IsEditMode => _courierId != 0;

        #endregion

        /// <summary>
        /// Initializes a new instance of the window.
        /// </summary>
        /// <param name="id">Courier id to edit; zero for a new courier.</param>
        public CourierWindow(int id = 0)
        {
            _courierId = id;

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

        /// <summary>
        /// Registers the window as an observer for courier updates.
        /// </summary>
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

        /// <summary>
        /// Unregisters the window from courier update notifications.
        /// </summary>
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

        /// <summary>
        /// Observer callback to refresh the current courier.
        /// </summary>
        private void CourierObserver()
        {
            if (_courierMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    if (CurrentCourier is null) return;
                    var updated = s_bl.Courier.GetCourierDetails(AppConstants.TEMP_ADMIN_ID, CurrentCourier.Id);
                    CurrentCourier = updated;
                }
                catch
                {
                    // Suppress errors during update
                }

                if (await _courierMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    CourierObserver();
            });
        }

        #endregion

        #region Data Loading

        /// <summary>
        /// Loads courier data from the business layer.
        /// </summary>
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

        /// <summary>
        /// Saves the courier changes.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event data.</param>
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

        /// <summary>
        /// Deletes the current courier.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event data.</param>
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

        /// <summary>
        /// Cancels the edit and closes the window.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event data.</param>
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        #endregion
    }
}
