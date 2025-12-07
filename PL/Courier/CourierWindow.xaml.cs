using System;
using System.Windows;

namespace PL.Courier
{
    /// <summary>
    /// Interaction logic for CourierWindow.xaml
    /// </summary>
    public partial class CourierWindow : Window
    {
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;
        private readonly int _courierId;

        #region Dependency Properties

        public BO.Courier? CurrentCourier
        {
            get => (BO.Courier?)GetValue(CurrentCourierProperty);
            set => SetValue(CurrentCourierProperty, value);
        }

        public static readonly DependencyProperty CurrentCourierProperty =
            DependencyProperty.Register("CurrentCourier", typeof(BO.Courier), typeof(CourierWindow), new PropertyMetadata(null));

        public string WindowTitle
        {
            get => (string)GetValue(WindowTitleProperty);
            set => SetValue(WindowTitleProperty, value);
        }

        public static readonly DependencyProperty WindowTitleProperty =
            DependencyProperty.Register("WindowTitle", typeof(string), typeof(CourierWindow), new PropertyMetadata("Add New Courier"));

        public string ButtonText
        {
            get => (string)GetValue(ButtonTextProperty);
            set => SetValue(ButtonTextProperty, value);
        }

        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(CourierWindow), new PropertyMetadata("Add"));

        #endregion

        /// <summary>
        /// Constructor for Add/Edit modes.
        /// </summary>
        /// <param name="id">0 for Add mode, courier ID for Edit mode.</param>
        public CourierWindow(int id = 0)
        {
            _courierId = id;

            if (id == 0)
            {
                WindowTitle = "Add New Courier";
                ButtonText = "Add";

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
                WindowTitle = "Edit Existing Courier";
                ButtonText = "Update";

                try
                {
                    CurrentCourier = s_bl.Courier.GetCourierDetails(AppConstants.TEMP_ADMIN_ID, id);
                }
                catch (Exception)
                {
                    MessageBox.Show("Error loading courier.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    CurrentCourier = new BO.Courier { Id = id };
                }
            }

            InitializeComponent();

            Loaded += CourierWindow_Loaded;
            Closed += CourierWindow_Closed;
        }

        #region Observer Events

        private void CourierWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentCourier is not null && CurrentCourier.Id != 0)
            {
                try
                {
                    s_bl.Courier.AddObserver(CurrentCourier.Id, CourierObserver);
                }
                catch
                {
                }
            }
        }

        private void CourierWindow_Closed(object? sender, EventArgs e)
        {
            try
            {
                if (CurrentCourier is not null && CurrentCourier.Id != 0)
                    s_bl.Courier.RemoveObserver(CurrentCourier.Id, CourierObserver);
            }
            catch
            {
            }
        }

        private void CourierObserver()
        {
            try
            {
                if (CurrentCourier is null) return;
                var updated = s_bl.Courier.GetCourierDetails(AppConstants.TEMP_ADMIN_ID, CurrentCourier.Id);
                CurrentCourier = updated;
            }
            catch
            {
            }
        }

        #endregion

        #region Actions

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentCourier == null)
                return;

            try
            {
                if (_courierId == 0)
                {
                    s_bl.Courier.AddCourier(AppConstants.TEMP_ADMIN_ID, CurrentCourier);
                    MessageBox.Show("Courier added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    s_bl.Courier.UpdateCourier(AppConstants.TEMP_ADMIN_ID, CurrentCourier);
                    MessageBox.Show("Courier updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Failed to save courier.", "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentCourier == null || _courierId == 0)
                return;

            var result = MessageBox.Show($"Are you sure you want to delete courier {CurrentCourier.Id}?",
                                         "Confirm Deletion",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                s_bl.Courier.DeleteCourier(AppConstants.TEMP_ADMIN_ID, CurrentCourier.Id);
                MessageBox.Show("Courier deleted.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Failed to delete courier.", "Deletion Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        #endregion
    }
}
