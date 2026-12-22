using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.ViewModels;
namespace AspCoreFirstApp.Services;

using Microsoft.AspNetCore.Identity;
using AspCoreFirstApp.Data;

public class RentalService : IRentalService
{
    private readonly IMovieRepository _movies;                    // CinemaDb4
    private readonly IGenericRepository<Rental> _rentals;         // RentalDb4
    private readonly IGenericRepository<Customer> _customers;     // RentalDb4
    private readonly IUnitOfWork<ApplicationDbContext> _catalogUow;
    private readonly IUnitOfWork<RentalDbContext> _rentalUow;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICustomerLinkService _customerLink;
    private readonly ILogger<RentalService> _logger;

    public RentalService(IMovieRepository movies, IGenericRepository<Rental> rentals,
        IGenericRepository<Customer> customers,
        IUnitOfWork<ApplicationDbContext> catalogUow, IUnitOfWork<RentalDbContext> rentalUow,
        UserManager<ApplicationUser> userManager, ICustomerLinkService customerLink,
        ILogger<RentalService> logger)
    {
        _movies = movies; _rentals = rentals; _customers = customers;
        _catalogUow = catalogUow; _rentalUow = rentalUow;
        _userManager = userManager; _customerLink = customerLink; _logger = logger;
    }

    // Requête 2 : UNE seule requête IN (...) sur le catalogue (pas de N+1)
    private async Task<Dictionary<int, string>> TitlesAsync(IEnumerable<int> movieIds)
    {
        var ids = movieIds.Distinct().ToList();
        return await _movies.Query().AsNoTracking()
                            .Where(m => ids.Contains(m.Id))
                            .ToDictionaryAsync(m => m.Id, m => m.Name);
    }

    private async Task<List<RentalHistoryItemVm>> ToHistoryAsync(List<Rental> rentals)
    {
        var titles = await TitlesAsync(rentals.Select(r => r.MovieId));
        return rentals.Select(r => new RentalHistoryItemVm
        {
            Id = r.Id, RentedAt = r.RentedAt,
            MovieTitle = titles.GetValueOrDefault(r.MovieId, "(film supprimé)")
        }).ToList();
    }

    public async Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId)
    {
        var rentals = await _rentals.Query().AsNoTracking()                  // requête 1 (RentalDb)
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt).ToListAsync();
        return await ToHistoryAsync(rentals);                                // requête 2 (CinemaDb)
    }

    public async Task<List<RentalHistoryItemVm>> GetLastRentalsAsync(int customerId, int n) =>
        await ToHistoryAsync(await _rentals.Query().AsNoTracking()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt).Take(n).ToListAsync());

    public async Task<List<MovieRentCountVm>> GetMostRentedMoviesAsync(int n)
    {
        var top = await _rentals.Query().GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).Take(n).ToListAsync();
        var titles = await TitlesAsync(top.Select(x => x.MovieId));
        return top.Select(x => new MovieRentCountVm(titles.GetValueOrDefault(x.MovieId, "?"), x.Count)).ToList();
    }

    public async Task<List<string>> GetNeverRentedMoviesAsync()
    {
        var rentedIds = await _rentals.Query().Select(r => r.MovieId).Distinct().ToListAsync();
        return await _movies.Query().AsNoTracking()
            .Where(m => !rentedIds.Contains(m.Id))
            .OrderBy(m => m.Name).Select(m => m.Name).ToListAsync();
    }

    public async Task<double> GetAverageRentalsPerCustomerAsync() =>
        await _customers.Query().AverageAsync(c => (double?)c.Rentals.Count) ?? 0;

    public async Task<RentResult> RentAsync(int movieId, string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return new(false, "Utilisateur introuvable.");

        var customerId = await _customerLink.EnsureCustomerAsync(user);   // création paresseuse (Q8)

        var movie = await _movies.GetByIdAsync(movieId);                  // suivi par EF : RowVersion mémorisé
        if (movie is null) return new(false, "Film introuvable.");
        if (!movie.IsAvailable) return new(false, "Ce film est déjà loué.");

        // Étape 1 : réserver le film (protégé par RowVersion)
        movie.IsAvailable = false;
        try { await _catalogUow.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            return new(false, "Ce film vient d'être loué par un autre client.");   // Q10
        }   

        // Étape 2 : enregistrer la location dans l'autre base
        try
        {
            await _rentals.AddAsync(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.UtcNow });
            await _rentalUow.SaveChangesAsync();
            return new(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Échec de la location du film {MovieId}", movieId);
            try { movie.IsAvailable = true; await _catalogUow.SaveChangesAsync(); }   // compensation
            catch (Exception ex2) { _logger.LogCritical(ex2, "Compensation impossible : film {MovieId} bloqué", movieId); }
            return new(false, "La location a échoué. Le film a été remis à disposition.");
        }
    }

    // Q11 : VULNÉRABLE (aucun contrôle du propriétaire), uniquement pour la démonstration
    public async Task<RentalDetailsVm?> GetRentalDetailsInsecureAsync(int rentalId)
    {
        var r = await _rentals.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == rentalId);
        if (r is null) return null;
        var title = (await TitlesAsync(new[] { r.MovieId })).GetValueOrDefault(r.MovieId, "(film supprimé)");
        return new RentalDetailsVm { Id = r.Id, MovieTitle = title, RentedAt = r.RentedAt };
    }

    // Q11 : CORRIGÉE (contrôle de propriété dans le service)
    public async Task<RentalDetailsVm?> GetRentalDetailsAsync(int rentalId, string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user?.CustomerId is null) return null;
        var r = await _rentals.Query().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == rentalId && x.CustomerId == user.CustomerId);
        if (r is null) return null;                          // inexistante OU appartenant à un autre
        var title = (await TitlesAsync(new[] { r.MovieId })).GetValueOrDefault(r.MovieId, "(film supprimé)");
        return new RentalDetailsVm { Id = r.Id, MovieTitle = title, RentedAt = r.RentedAt };
    }
}