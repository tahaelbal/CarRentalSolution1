using CarRental.Data;
using CarRental.Domain;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarRental.BackOffice
{
    public partial class VehicleTypesPage : Page
    {
        public VehicleTypesPage()
        {
            InitializeComponent();
            LoadVehicleTypes();
        }

        private void LoadVehicleTypes()
        {
            using var context = new CarRentalContext();
            VehicleTypesDataGrid.ItemsSource = context.VehicleTypes.ToList();
        }

        private VehicleType? GetSelectedType()
        {
            if (VehicleTypesDataGrid.SelectedItem is VehicleType vt)
                return vt;

            if (VehicleTypesDataGrid.CurrentItem is VehicleType current)
                return current;

            return null;
        }

        private void AddType_Click(object sender, RoutedEventArgs e)
        {
            var window = new VehicleTypeFormWindow();
            var result = window.ShowDialog();

            if (result == true)
                LoadVehicleTypes();
        }

        private void EditType_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedType();
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner un type à modifier.");
                return;
            }

            var window = new VehicleTypeFormWindow(selected);
            var result = window.ShowDialog();

            if (result == true)
                LoadVehicleTypes();
        }

        private void DeleteType_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedType();
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner un type à supprimer.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Supprimer le type : {selected.Name} ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            using var context = new CarRentalContext();
            var type = context.VehicleTypes.Find(selected.VehicleTypeId);
            if (type == null)
            {
                MessageBox.Show("Type introuvable.");
                return;
            }

            context.VehicleTypes.Remove(type);
            context.SaveChanges();

            LoadVehicleTypes();
        }
    }
}
