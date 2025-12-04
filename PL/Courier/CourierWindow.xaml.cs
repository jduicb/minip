using System.Windows;
using System.Windows.Controls;

namespace PL.Courier;

/// <summary>
/// Interaction logic for CourierWindow.xaml
/// Window for adding, editing, or viewing a single courier.
/// Supports three modes: Add (new courier), Edit (modify existing), View (read-only).
/// Implements INotifyPropertyChanged for data binding (Stage 5).
/// </summary>
public partial class CourierWindow : Window
{
    private readonly BlApi.IBl bl = BlApi.Factory.Get;
    private int? courierId = null; // Null for Add mode, has value for Edit mode
    private BO.Courier? currentCourier = null;

    /// <summary>
    /// Constructor for Add mode
    /// </summary>
    public CourierWindow()
    {
        InitializeComponent();
        txtTitle.Text = "????? ???? ???";
        cmbDeliveryType.SelectedIndex = 0; // Default to Car
    }

    /// <summary>
    /// Constructor for Edit/View mode
    /// </summary>
    public CourierWindow(int id)
    {
        InitializeComponent();
        courierId = id;
        txtTitle.Text = "????? ???? ????";
        txtId.IsEnabled = false; // Can't change ID in edit mode
    }

    /// <summary>
    /// Loads courier data when window is loaded
    /// </summary>
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (courierId.HasValue)
        {
            LoadCourier(courierId.Value);
        }
    }

    /// <summary>
    /// Loads courier data from BL
    /// </summary>
    private void LoadCourier(int id)
    {
        try
        {
            // Hardcoded admin ID for Stage 5 (no login yet)
            int adminId = 123456789;
            currentCourier = bl.Courier.GetCourierDetails(adminId, id);

            // Populate form fields
            txtId.Text = currentCourier.Id.ToString();
            txtFullName.Text = currentCourier.FullName;
            txtPhone.Text = currentCourier.PhoneNumber;
            txtEmail.Text = currentCourier.Email;
            chkIsActive.IsChecked = currentCourier.IsActive;
            txtMaxDistance.Text = currentCourier.MaxDistance?.ToString() ?? "";

            // Set delivery type
            cmbDeliveryType.SelectedIndex = (int)currentCourier.DeliveryType;

            // Show statistics
            pnlStatistics.Visibility = Visibility.Visible;
            txtStartDate.Text = currentCourier.StartDate.ToString("dd/MM/yyyy");
            txtOnTimeDeliveries.Text = currentCourier.OnTimeDeliveries.ToString();
            txtLateDeliveries.Text = currentCourier.LateDeliveries.ToString();
            txtCurrentOrder.Text = currentCourier.CurrentOrder?.OrderId.ToString() ?? "???";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"????? ?????? ???? ?????:\n{ex.Message}", 
                          "?????", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Error);
            Close();
        }
    }

    /// <summary>
    /// Saves courier data
    /// </summary>
    private void btnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Validate inputs
            if (!ValidateInputs())
                return;

            // Build courier object
            var courier = new BO.Courier
            {
                Id = int.Parse(txtId.Text),
                FullName = txtFullName.Text,
                PhoneNumber = txtPhone.Text,
                Email = txtEmail.Text,
                Password = txtPassword.Password,
                IsActive = chkIsActive.IsChecked ?? true,
                DeliveryType = (BO.DeliveryType)(cmbDeliveryType.SelectedIndex),
                MaxDistance = string.IsNullOrWhiteSpace(txtMaxDistance.Text) 
                    ? null 
                    : double.Parse(txtMaxDistance.Text)
            };

            // Hardcoded admin ID for Stage 5
            int adminId = 123456789;

            if (courierId.HasValue)
            {
                // Update existing courier
                bl.Courier.UpdateCourier(adminId, courier);
                MessageBox.Show("???? ????? ?????? ??????!", 
                              "?????", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }
            else
            {
                // Add new courier
                bl.Courier.AddCourier(adminId, courier);
                MessageBox.Show("????? ???? ??????!", 
                              "?????", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Information);
            }

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"????? ?????? ???? ?????:\n{ex.Message}", 
                          "?????", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Validates user inputs
    /// </summary>
    private bool ValidateInputs()
    {
        if (string.IsNullOrWhiteSpace(txtId.Text) || !int.TryParse(txtId.Text, out int id))
        {
            MessageBox.Show("?? ????? ???? ???? (???? ???)", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            MessageBox.Show("?? ????? ?? ???", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtPhone.Text))
        {
            MessageBox.Show("?? ????? ???? ?????", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            MessageBox.Show("?? ????? ????? ??????", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (cmbDeliveryType.SelectedIndex < 0)
        {
            MessageBox.Show("?? ????? ??? ?????", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!string.IsNullOrWhiteSpace(txtMaxDistance.Text) && !double.TryParse(txtMaxDistance.Text, out _))
        {
            MessageBox.Show("???? ??????? ???? ????? ????", "?????", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Closes window without saving
    /// </summary>
    private void btnCancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
