using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;
namespace AspCoreFirstApp.Repositories;

public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<List<Movie>> GetByGenreAsync(Guid genreId);
    Task<List<Movie>> GetAvailableAsync();
}

public class MovieRepository : GenericRepository<Movie>, IMovieRepository
{
    public MovieRepository(ApplicationDbContext ctx) : base(ctx) { }

    public Task<List<Movie>> GetByGenreAsync(Guid genreId) =>
        _set.AsNoTracking().Include(m => m.Genre).Where(m => m.GenreId == genreId).ToListAsync();

    public Task<List<Movie>> GetAvailableAsync() =>
        _set.AsNoTracking().Include(m => m.Genre).Where(m => m.IsAvailable).ToListAsync();
}