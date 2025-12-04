using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// Main navigation window for the delivery management system (Stage 5)
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Opens the Courier List Window for managing couriers
        /// </summary>
        private void btnCouriers_Click(object sender, RoutedEventArgs e)
        {
            var courierListWindow = new Courier.CourierListWindow();
            courierListWindow.Show();
        }
    }
}