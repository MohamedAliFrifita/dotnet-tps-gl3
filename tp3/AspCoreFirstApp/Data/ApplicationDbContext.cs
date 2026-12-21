using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder mb)
    {
      mb.Entity<Movie>()
        .HasOne(m => m.Genre)
        .WithMany(g => g.Movies)
        .HasForeignKey(m => m.GenreId)
        .OnDelete(DeleteBehavior.Restrict);

        
    }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
}