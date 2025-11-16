using System.Windows;
using CarRental.Data;
using CarRental.Domain;
using System.Windows.Controls;
using CarRental.BackOffice;




namespace CarRental.BackOffice
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Afficher la page des clients au démarrage
            MainFrame.Content = new ClientsPage();
        }
    }

}
