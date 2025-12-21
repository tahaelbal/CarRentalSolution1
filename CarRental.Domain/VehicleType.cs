namespace CarRental.Domain;

public class VehicleType
{
    public int VehicleTypeId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int Seats { get; set; }
    public string Gearbox { get; set; } = null!; 
    public string Fuel { get; set; } = null!;    

    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
