using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CarRental.Data;
using CarRental.Domain;
using Microsoft.EntityFrameworkCore;

namespace CarRental.BackOffice
{
    public partial class VehiclesPage : Page
    {
        public VehiclesPage()
        {
            InitializeComponent();
            LoadVehicles();
        }

        private void LoadVehicles()
        {
            using var context = new CarRentalContext();

            // on charge aussi le VehicleType (Include)
            var vehicles = context.Vehicles
                                  .Include(v => v.VehicleType)
                                  .ToList();

            VehiclesDataGrid.ItemsSource = vehicles;
        }

        // ---------- CRUD ----------

        private void AddVehicle_Click(object sender, RoutedEventArgs e)
        {
            var form = new VehicleFormWindow();
            form.Owner = Window.GetWindow(this);

            if (form.ShowDialog() == true)
            {
                LoadVehicles();
            }
        }

        private void EditVehicle_Click(object sender, RoutedEventArgs e)
        {
            if (VehiclesDataGrid.SelectedItem is not Vehicle selected)
            {
                MessageBox.Show("Veuillez sélectionner un véhicule à modifier.");
                return;
            }

            
            using var context = new CarRentalContext();
            var vehicle = context.Vehicles
                                 .Include(v => v.VehicleType)
                                 .FirstOrDefault(v => v.VehicleId == selected.VehicleId);

            if (vehicle == null)
            {
                MessageBox.Show("Véhicule introuvable.");
                return;
            }

            var form = new VehicleFormWindow(vehicle);
            form.Owner = Window.GetWindow(this);

            if (form.ShowDialog() == true)
            {
                LoadVehicles();
            }
        }

        private void DeleteVehicle_Click(object sender, RoutedEventArgs e)
        {
            if (VehiclesDataGrid.SelectedItem is not Vehicle selected)
            {
                MessageBox.Show("Veuillez sélectionner un véhicule à supprimer.");
                return;
            }

            if (MessageBox.Show("Confirmer la suppression du véhicule ?",
                                "Confirmation",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            using var context = new CarRentalContext();
            var vehicle = context.Vehicles.FirstOrDefault(v => v.VehicleId == selected.VehicleId);

            if (vehicle == null)
            {
                MessageBox.Show("Véhicule introuvable.");
                return;
            }

            context.Vehicles.Remove(vehicle);
            context.SaveChanges();

            LoadVehicles();
        }



        private void VehiclesDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (VehiclesDataGrid.SelectedItem is Vehicle selected)
            {
                var window = new VehicleImageWindow(selected)
                {
                    Owner = Window.GetWindow(this)
                };
                window.ShowDialog();
            }
        }
    }
}
