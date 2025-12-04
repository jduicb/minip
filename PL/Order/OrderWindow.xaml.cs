using System.Windows;

namespace PL.Order;

/// <summary>
/// Interaction logic for OrderWindow.xaml
/// Window for adding, editing, or viewing a single order.
/// Supports three modes: Add (new order), Edit (modify existing), View (read-only).
/// Implements INotifyPropertyChanged for data binding (Stage 5).
/// </summary>
public partial class OrderWindow : Window
{
    public OrderWindow()
    {
        InitializeComponent();
    }
}
