using CarRental.Data;
using CarRental.Domain;
using Microsoft.Win32;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml.Linq;





namespace CarRental.BackOffice
{
    public partial class ClientsPage : Page
    {
        public ClientsPage()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            using var context = new CarRentalContext();
            ClientsDataGrid.ItemsSource = context.Clients.ToList();
        }

        private Client? GetSelectedClient()
        {
            return ClientsDataGrid.SelectedItem as Client;
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var window = new ClientFormWindow();
            var result = window.ShowDialog();

            if (result == true)
            {
                LoadClients();
            }
        }

        private void EditClient_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedClient();
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner un client à modifier.");
                return;
            }

            var window = new ClientFormWindow(selected);
            var result = window.ShowDialog();

            if (result == true)
            {
                LoadClients();
            }
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedClient();
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner un client à supprimer.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Supprimer le client : {selected.FullName} ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            using var context = new CarRentalContext();
            var client = context.Clients.Find(selected.ClientId);
            if (client == null)
            {
                MessageBox.Show("Client introuvable.");
                return;
            }

            context.Clients.Remove(client);
            context.SaveChanges();

            LoadClients();
        }
       
        

    }
}
