using CarRental.Domain;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Data;

public class CarRentalContext : DbContext
{
    public DbSet<Client> Clients { get; set; } = null!;
    public DbSet<VehicleType> VehicleTypes { get; set; } = null!;
    public DbSet<Vehicle> Vehicles { get; set; } = null!;
    public DbSet<Rental> Rentals { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=CarRentalDB;Trusted_Connection=True;");
        }
    }

}
