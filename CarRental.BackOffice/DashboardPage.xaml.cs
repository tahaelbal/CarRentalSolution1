using System.Linq;
using System.Windows.Controls;
using CarRental.Data;

namespace CarRental.BackOffice
{
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            LoadStats();
        }

        private void LoadStats()
        {
            using var context = new CarRentalContext();

            
            ClientsCount.Text = context.Clients.Count().ToString();

       
            VehiclesCount.Text = context.Vehicles.Count().ToString();
            AvailableVehiclesCount.Text = context.Vehicles.Count(v => v.Status == "Disponible").ToString();
            RentedVehiclesCount.Text = context.Vehicles.Count(v => v.Status == "Louée").ToString();

 
            PaymentsCount.Text = context.Payments.Count().ToString();

            
            var total = context.Payments.Sum(p => p.Amount);
            TotalRevenue.Text = total.ToString("0.##");
        }
    }
}
