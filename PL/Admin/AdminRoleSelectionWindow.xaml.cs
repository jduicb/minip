using System;
using System.Windows;

namespace PL.Admin;

/// <summary>
/// Role selection window for admin users.
/// Allows admin to choose between admin panel or courier view.
/// </summary>
public partial class AdminRoleSelectionWindow : Window
{
    private readonly int _adminId;

    /// <summary>
    /// Initializes a new instance of the role selection window.
    /// </summary>
    /// <param name="adminId">ID of the admin user.</param>
    public AdminRoleSelectionWindow(int adminId)
    {
        _adminId = adminId;
        InitializeComponent();
    }

    /// <summary>
    /// Opens the admin management panel.
    /// </summary>
    private void AdminPanel_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            AdminMainWindow.ShowInstance();
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to open admin panel:\n{ex.Message}",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Opens the courier view for this admin.
    /// </summary>
    private void CourierView_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var courierMainWindow = new Courier.CourierMainWindow(_adminId);
            courierMainWindow.Show();
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to open courier view:\n{ex.Message}",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
