using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Services;

public record RentResult(bool Success, string? Error = null);

public class RentalService
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rental;
    private readonly ILogger<RentalService> _logger;

    public RentalService(ApplicationDbContext catalog, RentalDbContext rental, ILogger<RentalService> logger)
        => (_catalog, _rental, _logger) = (catalog, rental, logger);

    public async Task<RentResult> RentAsync(int movieId, int customerId)
    {
        if (!await _rental.Customers.AnyAsync(c => c.Id == customerId))
            return new(false, "Client introuvable.");

        var movie = await _catalog.Movies.FirstOrDefaultAsync(m => m.Id == movieId);
        if (movie is null) return new(false, "Film introuvable.");
        if (!movie.IsAvailable) return new(false, "Ce film est déjà loué.");

        // Étape 1 : réserver le film (RowVersion détecte une location simultanée)
        movie.IsAvailable = false;
        try { await _catalog.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            return new(false, "Ce film vient d'être loué par un autre utilisateur.");
        }

        // Étape 2 : enregistrer la location dans l'autre base
        try
        {
            _rental.Rentals.Add(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.UtcNow });
            await _rental.SaveChangesAsync();
            return new(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Échec de l'enregistrement de la location du film {MovieId}", movieId);
            // Compensation : on remet le film à disposition
            try
            {
                movie.IsAvailable = true;
                await _catalog.SaveChangesAsync();
            }
            catch (Exception ex2)
            {
                _logger.LogCritical(ex2, "Compensation impossible : film {MovieId} bloqué", movieId);
            }
            return new(false, "La location a échoué. Le film a été remis à disposition.");
        }
    }
}