namespace CarRental.Domain;

public class Rental
{
    public int RentalId { get; set; }
    public int ClientId { get; set; }
    public int VehicleId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = "En attente";
    public decimal TotalAmount { get; set; }

    public Client Client { get; set; } = null!;
    public Vehicle Vehicle { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
