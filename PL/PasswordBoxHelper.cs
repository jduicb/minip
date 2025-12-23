using System.Windows;
using System.Windows.Controls;

namespace PL;

/// <summary>
/// Helper class to enable password binding for PasswordBox in MVVM.
/// PasswordBox.Password cannot be bound directly due to security reasons,
/// so this attached property provides a workaround.
/// </summary>
public static class PasswordBoxHelper
{
    /// <summary>
    /// Attached dependency property used to synchronize PasswordBox.Password with bindings.
    /// </summary>
    public static readonly DependencyProperty BoundPasswordProperty =
        DependencyProperty.RegisterAttached(
            "BoundPassword",
            typeof(string),
            typeof(PasswordBoxHelper),
            new PropertyMetadata(string.Empty, OnBoundPasswordChanged));

    public static string GetBoundPassword(DependencyObject d) =>
        (string)d.GetValue(BoundPasswordProperty);

    public static void SetBoundPassword(DependencyObject d, string value) =>
        d.SetValue(BoundPasswordProperty, value);

    private static void OnBoundPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is PasswordBox box)
        {
            // Unsubscribe to prevent infinite loop during two-way binding
            box.PasswordChanged -= PasswordBox_PasswordChanged;

            // Update the PasswordBox only if the value actually changed
            var newPassword = (string)e.NewValue;
            if (box.Password != newPassword)
            {
                box.Password = newPassword;
            }

            // Resubscribe to continue tracking changes
            box.PasswordChanged += PasswordBox_PasswordChanged;
        }
    }

    private static void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (sender is PasswordBox box)
        {
            SetBoundPassword(box, box.Password);
        }
    }
}
