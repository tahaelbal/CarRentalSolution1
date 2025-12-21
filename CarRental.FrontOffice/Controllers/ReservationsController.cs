using System.Linq;
using CarRental.Data;
using Microsoft.AspNetCore.Mvc;


using Microsoft.EntityFrameworkCore;

namespace CarRental.FrontOffice.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly CarRentalContext _context;

        public ReservationsController(CarRentalContext context)
        {
            _context = context;
        }

        public IActionResult MesLocations()
        {
            var rentals = _context.Rentals
                                  .Include(r => r.Vehicle)
                                  .Include(r => r.Client)
                                  .Where(r => r.Status != "Annulée")   // ⬅️ on cache les annulées
                                  .OrderByDescending(r => r.StartDate)
                                  .ToList();

            return View(rentals);
        }


        [HttpPost]
        public IActionResult Supprimer(int id)
        {
            var rental = _context.Rentals.FirstOrDefault(r => r.RentalId == id);

            if (rental != null)
            {
                // 🔥 On change le statut dans la BD
                rental.Status = "Annulée";   // orthographe EXACTE, même accent que dans le BackOffice

                _context.SaveChanges();

                TempData["success"] = "Votre location a été annulée avec succès.";
            }

            return RedirectToAction("MesLocations");
        }
        


    }
}
