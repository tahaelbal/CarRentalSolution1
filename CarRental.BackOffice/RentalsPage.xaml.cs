using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CarRental.Data;
using CarRental.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

namespace CarRental.BackOffice
{
    public partial class RentalsPage : Page
    {
        public RentalsPage()
        {
            InitializeComponent();
            LoadRentals();
        }

        private void LoadRentals()
        {
            using var context = new CarRentalContext();

            var rentals = context.Rentals
                .Include(r => r.Client)
                .Include(r => r.Vehicle)
                .ToList();

            RentalsGrid.ItemsSource = rentals;
        }

        private Rental? GetSelectedRental()
        {
            if (RentalsGrid.SelectedItem is Rental r)
                return r;

            if (RentalsGrid.CurrentItem is Rental current)
                return current;

            return null;
        }

        private void AddRental_Click(object sender, RoutedEventArgs e)
        {
            var window = new RentalFormWindow();
            var result = window.ShowDialog();

            if (result == true)
                LoadRentals();
        }

        private void EditRental_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedRental();
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner une location à modifier.");
                return;
            }

            var window = new RentalFormWindow(selected);
            var result = window.ShowDialog();

            if (result == true)
                LoadRentals();
        }

        private void DeleteRental_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedRental();
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner une location à supprimer.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Supprimer la location #{selected.RentalId} ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            using var context = new CarRentalContext();

            var rental = context.Rentals
                .Include(r => r.Vehicle)
                .FirstOrDefault(r => r.RentalId == selected.RentalId);

            if (rental == null)
            {
                MessageBox.Show("Location introuvable.");
                return;
            }

            // Libérer le véhicule
            var vehicle = rental.Vehicle;
            if (vehicle != null)
            {
                vehicle.Status = "Disponible";
            }

            context.Rentals.Remove(rental);
            context.SaveChanges();

            LoadRentals();
        }

        // ===========================
        // ✅ EXPORT PDF (BON LOCATION)
        // ===========================
        // ✅ EVENT EXPORT PDF (DESIGN MODERNE)
        private void ExportPdf_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedRental();
            if (selected == null)
            {
                MessageBox.Show("Veuillez sélectionner une location.", "PDF", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var context = new CarRentalContext();

            // ✅ Load Rental complète (Client + Vehicle + Payments)
            var rental = context.Rentals
                .Include(r => r.Client)
                .Include(r => r.Vehicle)
                .Include(r => r.Payments)
                .FirstOrDefault(r => r.RentalId == selected.RentalId);

            if (rental == null)
            {
                MessageBox.Show("Location introuvable.", "PDF", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // ✅ Last payment (si exist)
            var lastPayment = (rental.Payments != null && rental.Payments.Any())
                ? rental.Payments.OrderByDescending(p => GetPaymentDate(p) ?? DateTime.MinValue).FirstOrDefault()
                : null;

            var sfd = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PDF (*.pdf)|*.pdf",
                FileName = $"Bon_Location_{rental.RentalId}.pdf"
            };

            if (sfd.ShowDialog() != true)
                return;

            try
            {
                var doc = new PdfDocument();
                doc.Info.Title = "Bon de location";

                var page = doc.AddPage();
                page.Size = PdfSharpCore.PageSize.A4;

                using var gfx = XGraphics.FromPdfPage(page);

                // ====== STYLE ======
                double margin = 40;
                double pageW = page.Width;
                double pageH = page.Height;
                double y = 35;

                var titleFont = new XFont("Arial", 18, XFontStyle.Bold);
                var sectionFont = new XFont("Arial", 12, XFontStyle.Bold);
                var font = new XFont("Arial", 11, XFontStyle.Regular);
                var small = new XFont("Arial", 10, XFontStyle.Regular);

                // Background "card"
                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(245, 248, 255)),
                    new XRect(margin, 25, pageW - margin * 2, pageH - 60));
                gfx.DrawRectangle(new XPen(XColor.FromArgb(220, 230, 245), 1),
                    new XRect(margin, 25, pageW - margin * 2, pageH - 60));

                // Header bar
                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(37, 99, 235)),
                    new XRect(margin, 25, pageW - margin * 2, 65));

                // Title
                gfx.DrawString("BON DE LOCATION", titleFont, XBrushes.White,
                    new XRect(margin, 42, pageW - margin * 2, 30), XStringFormats.TopCenter);

                // Sub info
                gfx.DrawString($"N° Location: {rental.RentalId}    |    Généré le: {DateTime.Now:dd/MM/yyyy HH:mm}",
                    small, XBrushes.White,
                    new XRect(margin + 10, 70, pageW - margin * 2 - 20, 20), XStringFormats.TopLeft);

                y = 110;

                // ====== LOCAL HELPERS ======
                void DrawSectionTitle(string text)
                {
                    gfx.DrawString(text, sectionFont, XBrushes.Black, margin + 5, y);
                    y += 8;
                    gfx.DrawLine(new XPen(XColor.FromArgb(210, 220, 240), 1),
                        margin + 5, y, pageW - margin - 5, y);
                    y += 18;
                }

                void DrawTableRow(string label, string value)
                {
                    double x1 = margin + 10;
                    double w1 = 170;
                    double w2 = (pageW - margin * 2 - 30) - w1;
                    double rowH = 24;

                    // Label cell
                    gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(230, 235, 245)),
                        new XRect(x1, y, w1, rowH));
                    gfx.DrawRectangle(new XPen(XColor.FromArgb(200, 210, 230), 1),
                        new XRect(x1, y, w1, rowH));

                    gfx.DrawString(label, font, XBrushes.Black,
                        new XRect(x1 + 8, y + 5, w1 - 10, rowH), XStringFormats.TopLeft);

                    // Value cell
                    double x2 = x1 + w1;
                    gfx.DrawRectangle(XBrushes.White, new XRect(x2, y, w2, rowH));
                    gfx.DrawRectangle(new XPen(XColor.FromArgb(200, 210, 230), 1),
                        new XRect(x2, y, w2, rowH));

                    gfx.DrawString(value ?? "-", font, XBrushes.Black,
                        new XRect(x2 + 8, y + 5, w2 - 10, rowH), XStringFormats.TopLeft);

                    y += rowH;
                }

                // ====== DATA ======
                var c = rental.Client;
                var v = rental.Vehicle;

                // ====== CLIENT ======
                DrawSectionTitle("INFORMATIONS CLIENT");
                DrawTableRow("Nom", c?.FullName ?? "-");
                DrawTableRow("Email", c?.Email ?? "-");
                DrawTableRow("Téléphone", c?.Phone ?? "-");
                DrawTableRow("Adresse", c?.Address ?? "-");
                y += 18;

                // ====== VEHICLE ======
                DrawSectionTitle("INFORMATIONS VÉHICULE");
                DrawTableRow("Véhicule", v != null ? $"{v.Brand} {v.Model}" : "-");
                DrawTableRow("Immatriculation", v?.RegistrationNumber ?? "-");
                DrawTableRow("Prix / jour", v != null ? $"{v.DailyPrice:0.00} DH" : "-");
                y += 18;

                // ====== RENTAL ======
                DrawSectionTitle("INFORMATIONS LOCATION");
                DrawTableRow("Date début", rental.StartDate.ToString("dd/MM/yyyy"));
                DrawTableRow("Date fin", rental.EndDate.ToString("dd/MM/yyyy"));
                DrawTableRow("Montant total", $"{rental.TotalAmount:0.00} DH");
                DrawTableRow("Statut", rental.Status ?? "-");
                y += 18;

                // ====== PAYMENT ======
                DrawSectionTitle("PAIEMENT");

                string method = "Non payé / Non spécifié";
                string paidAmount = "-";
                string paidDate = "-";

                if (lastPayment != null)
                {
                    method = GetPaymentMethod(lastPayment) ?? method;

                    var amt = GetPaymentAmount(lastPayment);
                    if (amt.HasValue) paidAmount = $"{amt.Value:0.00} DH";

                    var dtPay = GetPaymentDate(lastPayment);
                    if (dtPay.HasValue && dtPay.Value != DateTime.MinValue)
                        paidDate = dtPay.Value.ToString("dd/MM/yyyy");
                }

                DrawTableRow("Méthode", method);
                DrawTableRow("Montant payé", paidAmount);
                DrawTableRow("Date paiement", paidDate);

                // Footer
                gfx.DrawLine(new XPen(XColor.FromArgb(210, 220, 240), 1), margin, pageH - 70, pageW - margin, pageH - 70);
                gfx.DrawString("Merci pour votre confiance.", small, XBrushes.Gray,
                    new XRect(margin, pageH - 55, pageW - margin * 2, 20), XStringFormats.TopCenter);

                doc.Save(sfd.FileName);

                MessageBox.Show("PDF généré avec succès ✅", "PDF", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur PDF : " + ex.Message, "PDF", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
       



        // ===========================
        // ✅ Helpers Payment (Safe)
        // ===========================
        private string? GetPaymentMethod(Payment p)
        {
            var prop = p.GetType().GetProperty("Method")
                       ?? p.GetType().GetProperty("PaymentMethod")
                       ?? p.GetType().GetProperty("Mode")
                       ?? p.GetType().GetProperty("ModePaiement");

            return prop?.GetValue(p)?.ToString();
        }

        private decimal? GetPaymentAmount(Payment p)
        {
            var prop = p.GetType().GetProperty("Amount")
                       ?? p.GetType().GetProperty("PaidAmount")
                       ?? p.GetType().GetProperty("Montant");

            var val = prop?.GetValue(p);
            return val is decimal d ? d : null;
        }

        private DateTime? GetPaymentDate(Payment p)
        {
            var prop = p.GetType().GetProperty("PaymentDate")
                       ?? p.GetType().GetProperty("Date")
                       ?? p.GetType().GetProperty("CreatedAt");

            var val = prop?.GetValue(p);
            return val is DateTime dt ? dt : null;
        }
    }
}
