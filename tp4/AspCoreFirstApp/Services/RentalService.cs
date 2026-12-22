using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.ViewModels;
namespace AspCoreFirstApp.Services;

public class RentalService : IRentalService
{
    private readonly IMovieRepository _movies;                  // CinemaDb4
    private readonly IGenericRepository<Rental> _rentals;       // RentalDb4
    private readonly IGenericRepository<Customer> _customers;   // RentalDb4

    public RentalService(IMovieRepository movies, IGenericRepository<Rental> rentals, IGenericRepository<Customer> customers)
        => (_movies, _rentals, _customers) = (movies, rentals, customers);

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
}