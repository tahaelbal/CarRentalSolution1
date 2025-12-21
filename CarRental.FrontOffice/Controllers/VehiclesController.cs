using System;
using System.Linq;
using CarRental.Data;
using CarRental.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRental.FrontOffice.Controllers
{
    public class VehiclesController : Controller
    {
        private readonly CarRentalContext _context;

        public VehiclesController(CarRentalContext context)
        {
            _context = context;
        }

        // GET: Vehicles
        // GET: Vehicles (avec recherche par dates)
        public IActionResult Index(DateTime? startDate, DateTime? endDate)
        {
            var vehiclesQuery = _context.Vehicles
                .Include(v => v.VehicleType)
                .AsQueryable();

            // 🔍 Recherche par dates si fournies
            if (startDate.HasValue && endDate.HasValue && startDate < endDate)
            {
                var s = startDate.Value.Date;
                var e = endDate.Value.Date;

                // Véhicules déjà loués pendant cette période
                var rentedVehicleIds = _context.Rentals
                    .Where(r =>
                        r.Status != "Annulée" &&
                        r.StartDate < e &&
                        r.EndDate > s)
                    .Select(r => r.VehicleId)
                    .Distinct()
                    .ToList();

                // Garder uniquement les véhicules disponibles
                vehiclesQuery = vehiclesQuery
                    .Where(v => !rentedVehicleIds.Contains(v.VehicleId));

                // Pour garder les dates dans le formulaire
                ViewBag.StartDate = s.ToString("yyyy-MM-dd");
                ViewBag.EndDate = e.ToString("yyyy-MM-dd");
            }
            else
            {
                ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
                ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            }

            var vehicles = vehiclesQuery.ToList();
            return View(vehicles);
        }


        // GET: Vehicles/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = _context.Vehicles
                .Include(v => v.VehicleType)
                .FirstOrDefault(v => v.VehicleId == id);

            if (vehicle == null)
            {
                return NotFound();
            }

            return View(vehicle);
        }

        // ✅ Réservation d'un véhicule (création Client + Rental)
        [HttpPost]
        public IActionResult Reserve(
            int VehicleId,
            string FullName,
            string Email,
            string Phone,
            DateTime StartDate,
            DateTime EndDate)
        {
            // 1) Vérifier le véhicule
            var vehicle = _context.Vehicles
                                  .FirstOrDefault(v => v.VehicleId == VehicleId);

            if (vehicle == null)
            {
                TempData["error"] = "Véhicule introuvable.";
                return RedirectToAction("Index", "Home");
            }

            // 2) Vérifier les dates
            if (StartDate > EndDate)
            {
                TempData["error"] = "La date de début doit être avant la date de fin.";
                return RedirectToAction("Details", new { id = VehicleId });
            }

            if (StartDate < DateTime.Today)
            {
                TempData["error"] = "La date de début doit être à partir d'aujourd'hui.";
                return RedirectToAction("Details", new { id = VehicleId });
            }

            // 3) Chercher ou créer le client par email
            var client = _context.Clients.FirstOrDefault(c => c.Email == Email);

            if (client == null)
            {
                client = new Client
                {
                    FullName = FullName,
                    Email = Email,
                    Phone = Phone,
                    Address = "" // tu peux améliorer plus tard
                };

                _context.Clients.Add(client);
                _context.SaveChanges();
            }
            else
            {
                // on met à jour le nom / téléphone au cas où
                client.FullName = FullName;
                client.Phone = Phone;
                _context.SaveChanges();
            }

            // 4) Calculer le montant total
            var days = (EndDate - StartDate).TotalDays;
            if (days < 1) days = 1;

            var totalAmount = (decimal)days * vehicle.DailyPrice;

            // 5) Créer la location
            var rental = new Rental
            {
                ClientId = client.ClientId,
                VehicleId = vehicle.VehicleId,
                StartDate = StartDate,
                EndDate = EndDate,
                TotalAmount = totalAmount,
                Status = "En attente"
            };

            _context.Rentals.Add(rental);
            _context.SaveChanges();

            // 6) Message + retour accueil
            TempData["success"] = "Votre réservation a été enregistrée. Vous pouvez la voir dans 'Mes locations'.";

            return RedirectToAction("Index", "Home");
        }
    }
}
