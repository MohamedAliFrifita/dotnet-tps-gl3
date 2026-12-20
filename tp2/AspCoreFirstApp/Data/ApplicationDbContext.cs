using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Action" },
            new Genre { Id = 2, Name = "Drame" },
            new Genre { Id = 3, Name = "Comédie" });

        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1,  Name = "Inception",                GenreId = 1 },
            new Movie { Id = 2,  Name = "The Matrix",               GenreId = 1 },
            new Movie { Id = 3,  Name = "Interstellar",             GenreId = 2 },
            new Movie { Id = 4,  Name = "Blade Runner 2049",        GenreId = 1 },
            new Movie { Id = 5,  Name = "Gladiator",                GenreId = 1 },
            new Movie { Id = 6,  Name = "The Pursuit of Happyness", GenreId = 2 },
            new Movie { Id = 7,  Name = "Forrest Gump",             GenreId = 2 },
            new Movie { Id = 8,  Name = "Intouchables",             GenreId = 3 },
            new Movie { Id = 9,  Name = "Superbad",                 GenreId = 3 },
            new Movie { Id = 10, Name = "The Grand Budapest Hotel", GenreId = 3 },
            new Movie { Id = 11, Name = "Mad Max: Fury Road",       GenreId = 1 },
            new Movie { Id = 12, Name = "Parasite",                 GenreId = 2 });
    }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
}