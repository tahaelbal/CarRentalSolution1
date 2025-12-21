using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using CarRental.Domain;

namespace CarRental.BackOffice
{
    public partial class VehicleImageWindow : Window
    {
        public VehicleImageWindow(Vehicle vehicle)
        {
            InitializeComponent();

            TitleText.Text = $"{vehicle.Brand} {vehicle.Model}";
            InfoText.Text =
                $"Année : {vehicle.Year} | Prix / jour : {vehicle.DailyPrice:0.##} | Statut : {vehicle.Status}";

            if (!string.IsNullOrWhiteSpace(vehicle.ImagePath))
            {
                var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, vehicle.ImagePath);

                if (File.Exists(fullPath))
                {
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.UriSource = new Uri(fullPath, UriKind.Absolute);
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();

                    VehicleImage.Source = bmp;
                }
                else
                {
                    InfoText.Text += "\n(Image introuvable sur le disque)";
                }
            }
            else
            {
                InfoText.Text += "\n(Aucune image enregistrée pour ce véhicule)";
            }
        }
    }
}
