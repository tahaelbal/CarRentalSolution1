namespace CarRental.Domain;

public class Payment
{
    public int PaymentId { get; set; }
    public int RentalId { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.Now;
    public decimal Amount { get; set; }
    public string Method { get; set; } = "Cash";
    public string Status { get; set; } = "Payé";

    public Rental Rental { get; set; } = null!;
}
