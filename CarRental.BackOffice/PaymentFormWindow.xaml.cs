using CarRental.Data;
using CarRental.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarRental.BackOffice
{
    public partial class PaymentFormWindow : Window
    {
        private int? _paymentId;

        public PaymentFormWindow()
        {
            InitializeComponent();
            Title = "Ajouter un paiement";

            LoadRentals();
            PaymentDatePicker.SelectedDate = DateTime.Today;
            MethodComboBox.SelectedIndex = 0;
        }

        public PaymentFormWindow(Payment payment) : this()
        {
            Title = "Modifier un paiement";
            _paymentId = payment.PaymentId;

            RentalComboBox.SelectedValue = payment.RentalId;
            AmountTextBox.Text = payment.Amount.ToString("0.##");
            PaymentDatePicker.SelectedDate = payment.PaymentDate;

            var item = MethodComboBox.Items
                .Cast<ComboBoxItem>()
                .FirstOrDefault(i => (string)i.Content == payment.Method);
            if (item != null)
                MethodComboBox.SelectedItem = item;
        }

        private void LoadRentals()
        {
            using var context = new CarRentalContext();

            // petite projection pour afficher client + véhicule + dates
            var rentals = context.Rentals
                .Include(r => r.Client)
                .Include(r => r.Vehicle)
                .Select(r => new
                {
                    r.RentalId,
                    DisplayText = $"#{r.RentalId} - {r.Client.FullName} - {r.Vehicle.RegistrationNumber}"
                })
                .ToList();

            RentalComboBox.ItemsSource = rentals;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (RentalComboBox.SelectedValue == null)
                {
                    MessageBox.Show("Veuillez choisir une location.");
                    return;
                }

                if (!decimal.TryParse(AmountTextBox.Text, out decimal amount))
                {
                    MessageBox.Show("Montant invalide.");
                    return;
                }

                if (!PaymentDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Veuillez choisir une date.");
                    return;
                }

                var methodItem = MethodComboBox.SelectedItem as ComboBoxItem;
                var method = methodItem?.Content?.ToString() ?? "Cash";

                using var context = new CarRentalContext();

                Payment payment;

                if (_paymentId == null)
                {
                    // Nouveau paiement
                    payment = new Payment();
                    context.Payments.Add(payment);
                }
                else
                {
                    // Modification
                    payment = context.Payments
                        .FirstOrDefault(p => p.PaymentId == _paymentId.Value);

                    if (payment == null)
                    {
                        MessageBox.Show("Paiement introuvable.");
                        return;
                    }
                }

                payment.RentalId = (int)RentalComboBox.SelectedValue;
                payment.Amount = amount;
                payment.PaymentDate = PaymentDatePicker.SelectedDate.Value.Date;
                payment.Method = method;
                payment.Status = "Payé";


                context.SaveChanges();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.ToString(), "Erreur lors de l'enregistrement du paiement");
            }
        }


        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
