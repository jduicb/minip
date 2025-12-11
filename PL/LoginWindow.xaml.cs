using System;
using System.ComponentModel;
using System.Windows;

namespace PL;

/// <summary>
/// Login window for administrator and courier users.
/// Stays open at all times to allow multiple concurrent logins.
/// </summary>
public partial class LoginWindow : Window, INotifyPropertyChanged
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get;

    private string _userId = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    /// <summary>
    /// Text entered as user ID.
    /// </summary>
    public string UserId
    {
        get => _userId;
        set
        {
            if (_userId != value)
            {
                _userId = value;
                OnPropertyChanged(nameof(UserId));
            }
        }
    }

    /// <summary>
    /// Password entered by the user (optional).
    /// </summary>
    public string Password
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }
    }

    /// <summary>
    /// Error message displayed to the user.
    /// </summary>
    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage != value)
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /// <summary>
    /// Initializes a new instance of the login window.
    /// </summary>
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        UserId = string.Empty;
        Password = string.Empty;
        ErrorMessage = string.Empty;
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        // We cannot bind PasswordBox.Password directly, so we mirror it here.
        if (sender is System.Windows.Controls.PasswordBox pb)
        {
            Password = pb.Password;
        }
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        ErrorMessage = string.Empty;

        if (!int.TryParse(UserId, out int id))
        {
            ErrorMessage = "Please enter a valid numeric ID.";
            return;
        }

        try
        {
            var (role, userId) = s_bl.Courier.Login(id, string.IsNullOrWhiteSpace(Password) ? null : Password);

            switch (role)
            {
                case BO.UserRole.Admin:
                    HandleAdminLogin(userId);
                    break;
                case BO.UserRole.Courier:
                    HandleCourierLogin(userId);
                    break;
            }
        }
        catch (BO.BlInvalidCredentialsException)
        {
            ErrorMessage = "The ID or password you entered is incorrect.";
        }
        catch (BO.BlUserInactiveException)
        {
            ErrorMessage = "Your account is inactive. Please contact the system administrator.";
        }
        catch (BO.BlException)
        {
            ErrorMessage = "A technical error occurred during login. Please try again.";
        }
        catch (Exception)
        {
            ErrorMessage = "An unexpected system error occurred during login.";
        }
    }

    /// <summary>
    /// Handles login for admin users.
    /// Admin can choose to open Admin screen or Courier screen.
    /// </summary>
    private void HandleAdminLogin(int adminId)
    {
        var result = MessageBox.Show(
            "Login successful as administrator.\n\n" +
            "Click 'Yes' to open the Admin Management screen,\n" +
            "or 'No' to open the Courier screen.",
            "Choose Mode",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            // Open Admin main window (singleton)
            Admin.AdminMainWindow.ShowInstance();
        }
        else
        {
            // Open courier main window for this admin as a courier (if such a screen exists)
            // TODO: Replace with real courier main screen when available
            MessageBox.Show(
                "Courier main screen for admin is not implemented yet.",
                "Not Implemented",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    /// <summary>
    /// Handles login for courier users.
    /// </summary>
    private void HandleCourierLogin(int courierId)
    {
        // TODO: Replace with real courier main screen when available
        MessageBox.Show(
            $"Login successful as courier {courierId}. Courier main screen is not implemented yet.",
            "Login Successful",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
