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

    /// <summary>
    /// Gets the value of the BoundPassword attached property.
    /// </summary>
    /// <param name="d">The dependency object.</param>
    /// <returns>The bound password value.</returns>
    public static string GetBoundPassword(DependencyObject d) =>
        (string)d.GetValue(BoundPasswordProperty);

    /// <summary>
    /// Sets the value of the BoundPassword attached property.
    /// </summary>
    /// <param name="d">The dependency object.</param>
    /// <param name="value">The password value to set.</param>
    public static void SetBoundPassword(DependencyObject d, string value) =>
        d.SetValue(BoundPasswordProperty, value);

    /// <summary>
    /// Handles changes to the BoundPassword property.
    /// Updates the PasswordBox when the bound value changes.
    /// </summary>
    /// <param name="d">The dependency object.</param>
    /// <param name="e">The dependency property changed event args.</param>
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

    /// <summary>
    /// Handles the PasswordChanged event of the PasswordBox.
    /// Updates the attached property when the user types in the PasswordBox.
    /// </summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The routed event args.</param>
    private static void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (sender is PasswordBox box)
        {
            SetBoundPassword(box, box.Password);
        }
    }
}
