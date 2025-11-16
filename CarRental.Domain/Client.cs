namespace CarRental.Domain;

public class Client
{
    public int ClientId { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? CinOrPassport { get; set; }
    public string? DrivingLicenseNumber { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}
