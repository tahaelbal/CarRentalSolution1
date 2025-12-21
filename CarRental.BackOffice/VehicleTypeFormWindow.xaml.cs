using CarRental.Data;
using CarRental.Domain;
using System.Windows;

namespace CarRental.BackOffice
{
    public partial class VehicleTypeFormWindow : Window
    {
        private int? _vehicleTypeId;

       
        public VehicleTypeFormWindow()
        {
            InitializeComponent();
            Title = "Ajouter un type de véhicule";
        }

        
        public VehicleTypeFormWindow(VehicleType type) : this()
        {
            Title = "Modifier un type de véhicule";
            _vehicleTypeId = type.VehicleTypeId;

            NameTextBox.Text = type.Name;
            SeatsTextBox.Text = type.Seats.ToString();
            GearboxTextBox.Text = type.Gearbox;
            FuelTextBox.Text = type.Fuel;
            DescriptionTextBox.Text = type.Description;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Le nom est obligatoire.");
                return;
            }

            if (!int.TryParse(SeatsTextBox.Text, out int seats))
            {
                MessageBox.Show("Le nombre de places doit être un entier.");
                return;
            }

            using var context = new CarRentalContext();

            VehicleType type;

            if (_vehicleTypeId == null)
            {
                type = new VehicleType();
                context.VehicleTypes.Add(type);
            }
            else
            {
                type = context.VehicleTypes.Find(_vehicleTypeId);
                if (type == null)
                {
                    MessageBox.Show("Type introuvable.");
                    return;
                }
            }

            type.Name = NameTextBox.Text.Trim();
            type.Seats = seats;
            type.Gearbox = GearboxTextBox.Text.Trim();
            type.Fuel = FuelTextBox.Text.Trim();
            type.Description = DescriptionTextBox.Text?.Trim();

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
