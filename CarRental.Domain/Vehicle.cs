using System.Collections.Generic;

namespace CarRental.Domain
{
    public class Vehicle
    {
        public int VehicleId { get; set; }

        public int VehicleTypeId { get; set; }
        public VehicleType VehicleType { get; set; } = null!;

        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";

        
        public int Year { get; set; }

        public string RegistrationNumber { get; set; } = "";
        public decimal DailyPrice { get; set; }

        public string Status { get; set; } = "Disponible";

        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();

        
        public string? ImagePath { get; set; }
    }
}
