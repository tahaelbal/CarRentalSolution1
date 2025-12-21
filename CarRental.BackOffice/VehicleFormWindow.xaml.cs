using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using CarRental.Data;
using CarRental.Domain;

namespace CarRental.BackOffice
{
    public partial class VehicleFormWindow : Window
    {
        // null = ajout, valeur = modification
        private int? _vehicleId;

        // chemin complet vers l'image sélectionnée
        private string? _selectedImagePath;

        // ------- CONSTRUCTEURS -------

        
        public VehicleFormWindow()
        {
            InitializeComponent();
            Title = "Ajouter un véhicule";

           
            StatusComboBox.SelectedIndex = 0; 
        }

        
        public VehicleFormWindow(Vehicle vehicle) : this()
        {
            Title = "Modifier un véhicule";
            _vehicleId = vehicle.VehicleId;

            
            BrandTextBox.Text = vehicle.Brand;
            ModelTextBox.Text = vehicle.Model;
            YearTextBox.Text = vehicle.Year.ToString();
            RegistrationTextBox.Text = vehicle.RegistrationNumber;
            DailyPriceTextBox.Text = vehicle.DailyPrice.ToString("0.##");

      
            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Content?.ToString() == vehicle.Status)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }

    
            if (!string.IsNullOrWhiteSpace(vehicle.ImagePath))
            {
                var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, vehicle.ImagePath);
                if (File.Exists(fullPath))
                {
                    _selectedImagePath = fullPath;
                    ShowPreview(fullPath);
                }
                else
                {
                    var solutionDir = AppDomain.CurrentDomain.BaseDirectory;
                    var parent = Directory.GetParent(solutionDir);
                    while (parent != null && !Directory.GetDirectories(parent.FullName).Any(d => d.EndsWith("CarRental.FrontOffice")))
                    {
                        parent = parent.Parent;
                    }
                    
                    if (parent != null)
                    {
                        var frontOfficeDir = Directory.GetDirectories(parent.FullName, "CarRental.FrontOffice", SearchOption.AllDirectories)
                                                      .FirstOrDefault();
                        if (frontOfficeDir != null)
                        {
                            var frontOfficeImagePath = Path.Combine(frontOfficeDir, "wwwroot", vehicle.ImagePath.Replace("/", "\\"));
                            if (File.Exists(frontOfficeImagePath))
                            {
                                _selectedImagePath = frontOfficeImagePath;
                                ShowPreview(frontOfficeImagePath);
                            }
                        }
                    }
                }
            }
        }



        private void ShowPreview(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                VehicleImage.Source = null;
                return;
            }

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(path, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();

            VehicleImage.Source = bitmap;
        }


        private void ChooseImageButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Choisir une image de véhicule",
                Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog() == true)
            {
                _selectedImagePath = dialog.FileName;
                ShowPreview(_selectedImagePath);
            }
        }

  

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
       
                if (string.IsNullOrWhiteSpace(BrandTextBox.Text))
                {
                    MessageBox.Show("Veuillez saisir la marque.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ModelTextBox.Text))
                {
                    MessageBox.Show("Veuillez saisir le modèle.");
                    return;
                }

                if (!int.TryParse(YearTextBox.Text, out var year))
                {
                    MessageBox.Show("Année invalide.");
                    return;
                }

                if (!decimal.TryParse(DailyPriceTextBox.Text, out var dailyPrice))
                {
                    MessageBox.Show("Prix par jour invalide.");
                    return;
                }

                var statusItem = StatusComboBox.SelectedItem as ComboBoxItem;
                var status = statusItem?.Content?.ToString() ?? "Disponible";

                using var context = new CarRentalContext();

                Vehicle vehicle;

             
                if (_vehicleId == null)
                {
                    vehicle = new Vehicle();
                    context.Vehicles.Add(vehicle);
                }
               
                else
                {
                    vehicle = context.Vehicles.FirstOrDefault(v => v.VehicleId == _vehicleId.Value)
                              ?? throw new Exception("Véhicule introuvable.");
                }

                vehicle.Brand = BrandTextBox.Text.Trim();
                vehicle.Model = ModelTextBox.Text.Trim();
                vehicle.Year = year;
                vehicle.RegistrationNumber = RegistrationTextBox.Text.Trim();
                vehicle.DailyPrice = dailyPrice;
                vehicle.Status = status;

               
                if (!string.IsNullOrWhiteSpace(_selectedImagePath) && File.Exists(_selectedImagePath))
                {
                    bool isNewImage = true;
                    if (_vehicleId != null && !string.IsNullOrWhiteSpace(vehicle.ImagePath))
                    {
                        var existingImagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, vehicle.ImagePath);
                        if (Path.GetFullPath(_selectedImagePath).Equals(Path.GetFullPath(existingImagePath), StringComparison.OrdinalIgnoreCase))
                        {
                            isNewImage = false; 
                        }
                    }

                    if (isNewImage)
                    {
                        try
                        {
                            
                            var backOfficeImagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VehicleImages");
                            Directory.CreateDirectory(backOfficeImagesFolder);

                         
                            var currentDir = AppDomain.CurrentDomain.BaseDirectory;
                            var parent = Directory.GetParent(currentDir);
                            

                            while (parent != null && !Directory.GetDirectories(parent.FullName).Any(d => d.EndsWith("CarRental.FrontOffice")))
                            {
                                parent = parent.Parent;
                            }

                 
                            string? frontOfficeDir = null;
                            if (parent != null)
                            {
                                frontOfficeDir = Directory.GetDirectories(parent.FullName, "CarRental.FrontOffice", SearchOption.AllDirectories)
                                                          .FirstOrDefault();
                            }

                            var extension = Path.GetExtension(_selectedImagePath);
                            var fileName = $"vehicle_{Guid.NewGuid():N}{extension}";
                            
                         
                            var backOfficeDestPath = Path.Combine(backOfficeImagesFolder, fileName);
                            File.Copy(_selectedImagePath, backOfficeDestPath, overwrite: true);

      
                            if (frontOfficeDir != null)
                            {
                                var frontOfficeImagesFolder = Path.Combine(frontOfficeDir, "wwwroot", "VehicleImages");
                                Directory.CreateDirectory(frontOfficeImagesFolder);
                                var frontOfficeDestPath = Path.Combine(frontOfficeImagesFolder, fileName);
                                File.Copy(_selectedImagePath, frontOfficeDestPath, overwrite: true);
                            }

                            
                            vehicle.ImagePath = Path.Combine("VehicleImages", fileName).Replace("\\", "/");
                        }
                        catch (Exception imgEx)
                        {
                            MessageBox.Show($"Erreur lors de la copie de l'image : {imgEx.Message}\n\nLe véhicule sera enregistré sans image.", 
                                          "Avertissement", MessageBoxButton.OK, MessageBoxImage.Warning);
              
                            vehicle.ImagePath = null;
                        }
                    }
                }
                
                if (_vehicleId == null) 
                {
                    var defaultType = context.VehicleTypes.FirstOrDefault();
                    if (defaultType == null)
                    {
                        MessageBox.Show("Aucun type de véhicule n'existe encore. Crée d'abord un type de véhicule.");
                        return;
                    }

                    vehicle.VehicleTypeId = defaultType.VehicleTypeId;
                }
                
                context.SaveChanges();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Erreur lors de l'enregistrement du véhicule");
            }
        }


        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
