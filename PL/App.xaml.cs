using System.Configuration;
using System.Data;
using System.Windows;

namespace PL
{
    /// <summary>
    /// Interaction logic for the application.
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            DispatcherUnhandledException += App_DispatcherUnhandledException;
        }

        public static int CurrentUserId { get; private set; }
        public static BO.UserRole CurrentUserRole { get; private set; }

        public static void SetCurrentUser(int userId, BO.UserRole role)
        {
            CurrentUserId = userId;
            CurrentUserRole = role;
        }

        /// <summary>
        /// Handles unhandled exceptions at the application level.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Exception event data.</param>
        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            string errorMessage;
            string errorTitle;
            MessageBoxImage icon;

            // Handle different exception types with user-friendly messages
            if (e.Exception is BO.BlException blEx)
            {
                errorMessage = $"An error occurred:\n\n{blEx.Message}";
                errorTitle = "Application Error";
                icon = MessageBoxImage.Error;
            }
            else
            {
                errorMessage = $"An unexpected error occurred:\n\n{e.Exception.Message}\n\n" +
                               $"The application may need to be restarted.";
                errorTitle = "System Error";
                icon = MessageBoxImage.Error;
            }

            MessageBox.Show(errorMessage,
                            errorTitle,
                            MessageBoxButton.OK,
                            icon);

            e.Handled = true;
        }
    }
}
