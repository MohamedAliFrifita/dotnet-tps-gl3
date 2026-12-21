using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Data;

public class RentalDbContext : DbContext
{
    public RentalDbContext(DbContextOptions<RentalDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Rental> Rentals => Set<Rental>();

    public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.HasDefaultSchema("rental");

        mb.Entity<Customer>()
        .HasOne(c => c.MembershipType).WithMany()
        .HasForeignKey(c => c.MembershipTypeId)
        .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Rental>()
        .HasOne(r => r.Customer).WithMany(c => c.Rentals)
        .HasForeignKey(r => r.CustomerId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}