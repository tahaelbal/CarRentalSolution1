using CarRental.Data;
using CarRental.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;

namespace CarRental.BackOffice
{
    public partial class RentalFormWindow : Window
    {
        private int? _rentalId;
        private decimal _dailyPrice = 0m;

        public RentalFormWindow()
        {
            InitializeComponent();
            Title = "Ajouter une location";

            LoadClients();
            LoadVehicles(disponiblesSeulement: true);
            StartDatePicker.SelectedDate = DateTime.Today;
            EndDatePicker.SelectedDate = DateTime.Today.AddDays(1);
        }

        public RentalFormWindow(Rental rental) : this()
        {
            Title = "Modifier une location";
            _rentalId = rental.RentalId;

            ClientComboBox.SelectedValue = rental.ClientId;
            VehicleComboBox.SelectedValue = rental.VehicleId;
            StartDatePicker.SelectedDate = rental.StartDate;
            EndDatePicker.SelectedDate = rental.EndDate;
            TotalAmountTextBox.Text = rental.TotalAmount.ToString("0.##");

            // Charger le prix journalier du véhicule
            using var context = new CarRentalContext();
            var vehicle = context.Vehicles.FirstOrDefault(v => v.VehicleId == rental.VehicleId);
            _dailyPrice = vehicle?.DailyPrice ?? 0m;
        }

        private void LoadClients()
        {
            using var context = new CarRentalContext();
            ClientComboBox.ItemsSource = context.Clients
                .OrderBy(c => c.FullName)
                .ToList();
        }

        private void LoadVehicles(bool disponiblesSeulement)
        {
            using var context = new CarRentalContext();
            var query = context.Vehicles.AsQueryable();

            if (disponiblesSeulement)
                query = query.Where(v => v.Status == "Disponible");

            VehicleComboBox.ItemsSource = query
                .OrderBy(v => v.RegistrationNumber)
                .ToList();

            VehicleComboBox.SelectionChanged += (s, e) =>
            {
                if (VehicleComboBox.SelectedItem is Vehicle v)
                    _dailyPrice = v.DailyPrice;
            };
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!StartDatePicker.SelectedDate.HasValue || !EndDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Veuillez sélectionner les dates.");
                return;
            }

            var start = StartDatePicker.SelectedDate.Value.Date;
            var end = EndDatePicker.SelectedDate.Value.Date;

            if (end <= start)
            {
                MessageBox.Show("La date de fin doit être après la date de début.");
                return;
            }

            var days = (end - start).TotalDays;
            var total = (decimal)days * _dailyPrice;

            TotalAmountTextBox.Text = total.ToString("0.##");
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedValue == null ||
                VehicleComboBox.SelectedValue == null ||
                !StartDatePicker.SelectedDate.HasValue ||
                !EndDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Client, véhicule et dates sont obligatoires.");
                return;
            }

            if (!decimal.TryParse(TotalAmountTextBox.Text, out decimal totalAmount))
            {
                MessageBox.Show("Montant total invalide, cliquez sur 'Calculer'.");
                return;
            }

            var start = StartDatePicker.SelectedDate.Value.Date;
            var end = EndDatePicker.SelectedDate.Value.Date;

            using var context = new CarRentalContext();

            Rental rental;

            if (_rentalId == null)
            {
                rental = new Rental();
                context.Rentals.Add(rental);

                // Nouveau : marquer le véhicule loué
                var vehicle = context.Vehicles.Find((int)VehicleComboBox.SelectedValue);
                if (vehicle != null)
                    vehicle.Status = "Louée";
            }
            else
            {
                rental = context.Rentals.Find(_rentalId);
                if (rental == null)
                {
                    MessageBox.Show("Location introuvable.");
                    return;
                }
            }

            rental.ClientId = (int)ClientComboBox.SelectedValue;
            rental.VehicleId = (int)VehicleComboBox.SelectedValue;
            rental.StartDate = start;
            rental.EndDate = end;
            rental.TotalAmount = totalAmount;

            context.SaveChanges();

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
