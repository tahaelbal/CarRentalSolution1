namespace CarRental.Domain;

public class Payment
{
    public int PaymentId { get; set; }

    public int RentalId { get; set; }
    public Rental Rental { get; set; } = null!;

    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }

    public string Method { get; set; } = "Cash";

    
    public string Status { get; set; } = "Payé";   
}
