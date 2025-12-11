using System.Windows;
using System.Windows.Controls;

namespace PL;

/// <summary>
/// Provides attached properties that allow binding to <see cref="PasswordBox"/>.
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
            new FrameworkPropertyMetadata(string.Empty, OnBoundPasswordChanged));

    public static string GetBoundPassword(DependencyObject d) => (string)d.GetValue(BoundPasswordProperty);

    public static void SetBoundPassword(DependencyObject d, string value) => d.SetValue(BoundPasswordProperty, value);

    private static void OnBoundPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is PasswordBox box)
        {
            box.PasswordChanged -= PasswordBox_PasswordChanged;

            var newPassword = (string)e.NewValue;
            if (box.Password != newPassword)
            {
                box.Password = newPassword;
            }

            box.PasswordChanged += PasswordBox_PasswordChanged;
        }
    }

    /// <summary>
    /// Enables binding behavior on a <see cref="PasswordBox"/>.
    /// </summary>
    public static readonly DependencyProperty BindPasswordProperty =
        DependencyProperty.RegisterAttached(
            "BindPassword",
            typeof(bool),
            typeof(PasswordBoxHelper),
            new PropertyMetadata(false, OnBindPasswordChanged));

    public static bool GetBindPassword(DependencyObject d) => (bool)d.GetValue(BindPasswordProperty);

    public static void SetBindPassword(DependencyObject d, bool value) => d.SetValue(BindPasswordProperty, value);

    private static void OnBindPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is PasswordBox box)
        {
            if ((bool)e.NewValue)
            {
                box.PasswordChanged += PasswordBox_PasswordChanged;
            }
            else
            {
                box.PasswordChanged -= PasswordBox_PasswordChanged;
            }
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
