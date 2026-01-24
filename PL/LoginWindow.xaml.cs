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

    /// <summary>
    /// Invokes the PropertyChanged event.
    /// </summary>
    /// <param name="propertyName">Name of the property that changed.</param>
    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /// <summary>
    /// Initializes a new instance of the login window.
    /// </summary>
    public LoginWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Clears the input fields.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e">Event args.</param>
    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        UserId = string.Empty;
        Password = string.Empty;
        ErrorMessage = string.Empty;
    }

    /// <summary>
    /// Attempts to log in the user with the provided credentials.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e">Event args.</param>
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
                    App.SetCurrentUser(userId, BO.UserRole.Admin);
                    HandleAdminLogin(userId);
                    break;
                case BO.UserRole.Courier:
                    App.SetCurrentUser(userId, BO.UserRole.Courier);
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
    /// Admin goes directly to Admin panel.
    /// </summary>
    private void HandleAdminLogin(int adminId)
    {
        try
        {
            Admin.AdminMainWindow.ShowInstance();
        }
        catch (Exception)
        {
            ErrorMessage = "Unable to open the admin panel. Please contact technical support.";
        }
    }

    /// <summary>
    /// Handles login for courier users.
    /// </summary>
    private void HandleCourierLogin(int courierId)
    {
        try
        {
            var courierMainWindow = new Courier.CourierMainWindow(courierId);
            courierMainWindow.Show();
        }
        catch (Exception)
        {
            ErrorMessage = "Unable to launch the courier dashboard. Please try logging in again.";
        }
    }
}
