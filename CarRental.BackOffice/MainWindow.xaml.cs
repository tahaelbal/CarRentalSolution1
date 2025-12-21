using System.Windows;
using System.Windows.Controls;

namespace CarRental.BackOffice
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

          
            MainFrame.Content = new DashboardPage();
            
            
            this.Closing += MainWindow_Closing;
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            
            MainFrame.Content = null;
            
           
            System.GC.Collect();
            System.GC.WaitForPendingFinalizers();
        }

        private void ClientsButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new ClientsPage();
        }

        private void VehicleTypesButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new VehicleTypesPage();
        }

        private void VehiclesButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new VehiclesPage();
        }

        private void RentalsButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new RentalsPage();
        }

        private void PaymentsButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new PaymentsPage();
        }

        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new DashboardPage();
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            
            LoginWindow login = new LoginWindow();
            login.Show();

           
            this.Close();
        }

    }
}
