namespace CarRental.Domain;

public class Vehicle
{
    public int VehicleId { get; set; }
    public string RegistrationNumber { get; set; } = null!;
    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
    public int Year { get; set; }
    public int VehicleTypeId { get; set; }
    public decimal DailyPrice { get; set; }
    public string? ImagePath { get; set; }
    public string Status { get; set; } = "Disponible";

    public VehicleType VehicleType { get; set; } = null!;
    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
