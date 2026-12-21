using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Data;

public class RentalDbContext : DbContext
{
    public RentalDbContext(DbContextOptions<RentalDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("rental");
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Ali" },
            new Customer { Id = 2, Name = "Sara" },
            new Customer { Id = 3, Name = "Youssef" });
    }
}