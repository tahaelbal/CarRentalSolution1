using System;
using System.Linq;
using CarRental.Data;
using CarRental.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRental.FrontOffice.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly CarRentalContext _context;

        public PaymentsController(CarRentalContext context)
        {
            _context = context;
        }

        // GET: /Payments/Payer/5
        public IActionResult Payer(int id)
        {
            var rental = _context.Rentals
                                 .Include(r => r.Vehicle)
                                 .Include(r => r.Client)
                                 .FirstOrDefault(r => r.RentalId == id);

            if (rental == null)
            {
                TempData["error"] = "Location introuvable.";
                return RedirectToAction("MesLocations", "Reservations");
            }

            // Vérifier si déjà payé
            bool dejaPaye = _context.Payments.Any(p => p.RentalId == id);
            if (dejaPaye)
            {
                TempData["error"] = "Cette location est déjà payée.";
                return RedirectToAction("MesLocations", "Reservations");
            }

            return View(rental);
        }

        // POST: /Payments/Payer
        [HttpPost]
        public IActionResult Payer(int RentalId, string Method)
        {
            var rental = _context.Rentals
                                 .Include(r => r.Vehicle)
                                 .FirstOrDefault(r => r.RentalId == RentalId);

            if (rental == null)
            {
                TempData["error"] = "Location introuvable.";
                return RedirectToAction("MesLocations", "Reservations");
            }

            // Vérifier si déjà payé
            bool dejaPaye = _context.Payments.Any(p => p.RentalId == RentalId);
            if (dejaPaye)
            {
                TempData["error"] = "Cette location est déjà payée.";
                return RedirectToAction("MesLocations", "Reservations");
            }

            // Créer le paiement
            var payment = new Payment
            {
                RentalId = rental.RentalId,
                Amount = rental.TotalAmount,
                PaymentDate = DateTime.Now,
                Method = Method
            };

            _context.Payments.Add(payment);

            // Mettre à jour le statut de la location
            rental.Status = "Payée";

            _context.SaveChanges();

            TempData["success"] = "Le paiement a été enregistré avec succès.";

            return RedirectToAction("MesLocations", "Reservations");
        }
    }
}
