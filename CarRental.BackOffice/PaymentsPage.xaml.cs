using System;
using CarRental.Data;
using CarRental.Domain;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarRental.BackOffice
{
    public partial class PaymentsPage : Page
    {
        public PaymentsPage()
        {
            InitializeComponent();

            try
            {
                LoadPayments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Erreur Paiements");
            }
        }

        private void LoadPayments()
        {
            using var context = new CarRentalContext();

            var payments = context.Payments
                .Include(p => p.Rental)
                .ThenInclude(r => r.Client)
                .ToList();

            PaymentsDataGrid.ItemsSource = payments;
        }

        private Payment? GetSelectedPayment()
        {
            if (PaymentsDataGrid.SelectedItem is Payment p)
                return p;

            if (PaymentsDataGrid.CurrentItem is Payment current)
                return current;

            return null;
        }

        private void AddPayment_Click(object sender, RoutedEventArgs e)
        {
            var window = new PaymentFormWindow();
            var result = window.ShowDialog();

            if (result == true)
                LoadPayments();
        }

        private void EditPayment_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedPayment();
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner un paiement à modifier.");
                return;
            }

            var window = new PaymentFormWindow(selected);
            var result = window.ShowDialog();

            if (result == true)
                LoadPayments();
        }

        private void DeletePayment_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedPayment();
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner un paiement à supprimer.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Supprimer le paiement #{selected.PaymentId} (montant {selected.Amount}) ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            using var context = new CarRentalContext();
            var payment = context.Payments.Find(selected.PaymentId);
            if (payment == null)
            {
                MessageBox.Show("Paiement introuvable.");
                return;
            }

            context.Payments.Remove(payment);
            context.SaveChanges();

            LoadPayments();
        }
    }
}
