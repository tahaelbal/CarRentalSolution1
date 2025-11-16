using CarRental.Data;
using CarRental.Domain;
using System.Windows;

namespace CarRental.BackOffice
{
    public partial class ClientFormWindow : Window
    {
        private int? _clientId; // null = nouveau client

        // Constructeur pour "Ajouter"
        public ClientFormWindow()
        {
            InitializeComponent();
            Title = "Ajouter un client";
        }

        // Constructeur pour "Modifier"
        public ClientFormWindow(Client client) : this()
        {
            Title = "Modifier un client";
            _clientId = client.ClientId;

            FullNameTextBox.Text = client.FullName;
            EmailTextBox.Text = client.Email;
            PhoneTextBox.Text = client.Phone;
            AddressTextBox.Text = client.Address;
            CinTextBox.Text = client.CinOrPassport;
            LicenseTextBox.Text = client.DrivingLicenseNumber;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Nom complet et Email sont obligatoires.");
                return;
            }

            using var context = new CarRentalContext();

            Client client;

            if (_clientId == null)
            {
                // Nouveau client
                client = new Client();
                context.Clients.Add(client);
            }
            else
            {
                // Edition
                client = context.Clients.Find(_clientId);
                if (client == null)
                {
                    MessageBox.Show("Client introuvable.");
                    return;
                }
            }

            client.FullName = FullNameTextBox.Text.Trim();
            client.Email = EmailTextBox.Text.Trim();
            client.Phone = PhoneTextBox.Text.Trim();
            client.Address = AddressTextBox.Text.Trim();
            client.CinOrPassport = CinTextBox.Text.Trim();
            client.DrivingLicenseNumber = LicenseTextBox.Text.Trim();

            context.SaveChanges();

            DialogResult = true; // signaler que tout s'est bien passé
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
