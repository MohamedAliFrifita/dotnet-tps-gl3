using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.ViewModels;
namespace AspCoreFirstApp.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Genre> _genres;
    private readonly IReviewRepository _reviews;
    private readonly IUnitOfWork<ApplicationDbContext> _uow;
    private readonly ILogger<MovieService> _logger;

    public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres, IReviewRepository reviews,
                        IUnitOfWork<ApplicationDbContext> uow, ILogger<MovieService> logger)
        => (_movies, _genres, _reviews, _uow, _logger) = (movies, genres, reviews, uow, logger);

    // ---------- CRUD ----------
    public Task<Movie?> GetWithGenreAsync(int id) =>
        _movies.Query().AsNoTracking().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);

    public async Task CreateAsync(Movie movie)
    {
        movie.IsAvailable = true;
        await _movies.AddAsync(movie);
        await _uow.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(int id, string name, Guid genreId)
    {
        var m = await _movies.GetByIdAsync(id);
        if (m is null) return false;
        m.Name = name; m.GenreId = genreId;
        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task DeleteAsync(int id)
    {
        var m = await _movies.GetByIdAsync(id);
        if (m is null) return;
        _movies.Remove(m);
        await _uow.SaveChangesAsync();
    }

    public async Task<List<SelectListItem>> GetGenreItemsAsync(Guid? selected = null) =>
        (await _genres.GetAllAsync()).OrderBy(g => g.Name)
            .Select(g => new SelectListItem(g.Name, g.Id.ToString(), g.Id == selected)).ToList();

    public Task<bool> GenreExistsAsync(Guid id) => _genres.Query().AnyAsync(g => g.Id == id);

    public async Task<MovieDetailsViewModel?> GetDetailsAsync(int id)
    {
        var movie = await GetWithGenreAsync(id);
        if (movie is null) return null;
        return new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = await _reviews.GetByMovieAsync(id),
            AverageRating = await _reviews.GetAverageRatingAsync(id)
        };
    }

    public Task AddReviewAsync(int movieId, int rating, string? comment, string? tags) =>
        _reviews.AddAsync(new Review
        {
            MovieId = movieId, Rating = Math.Clamp(rating, 1, 5), Comment = comment,
            Tags = (tags ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
        });

    public async Task<PagedResult<Movie>> GetPageAsync(string? sortOrder, int page, int pageSize)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);
        var q = _movies.Query().AsNoTracking().Include(m => m.Genre).AsQueryable();
        q = sortOrder switch
        {
            "name_desc"  => q.OrderByDescending(m => m.Name),
            "genre_asc"  => q.OrderBy(m => m.Genre!.Name).ThenBy(m => m.Name),
            "genre_desc" => q.OrderByDescending(m => m.Genre!.Name).ThenBy(m => m.Name),
            _            => q.OrderBy(m => m.Name)
        };
        var total = await q.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, pages);
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<Movie>(items, page, pageSize, total);
    }

    // ---------- I.4 ----------
    public Task<List<Movie>> GetByGenreChosenAsync(Guid genreId) =>                       // 1
        _movies.Query().AsNoTracking().Include(m => m.Genre).Where(m => m.GenreId == genreId).ToListAsync();

    public Task<List<Movie>> GetAllOrderedAsync() =>                                       // 2
        _movies.Query().AsNoTracking().Include(m => m.Genre)
               .OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name).ToListAsync();

    public Task<List<Movie>> GetByGenreIdAsync(Guid genreId) => _movies.GetByGenreAsync(genreId);   // 3

    public async Task<PagedResult<Movie>> GetAvailableByGenrePagedAsync(                   // 4
        Guid genreId, string? sortOrder, int page, int pageSize)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);
        page = Math.Max(page, 1);
        var q = _movies.Query().AsNoTracking().Include(m => m.Genre)
                       .Where(m => m.IsAvailable && m.GenreId == genreId);
        q = sortOrder == "name_desc" ? q.OrderByDescending(m => m.Name) : q.OrderBy(m => m.Name);

        var total = await q.CountAsync();
        var paged = q.Skip((page - 1) * pageSize).Take(pageSize);
        _logger.LogWarning("SQL film dispo (bon):\n{Sql}", paged.ToQueryString());       // à joindre au rapport
        return new PagedResult<Movie>(await paged.ToListAsync(), page, pageSize, total);
    }

    // Version volontairement MAUVAISE : ToList() trop tôt
    public async Task<PagedResult<Movie>> GetAvailableByGenrePagedBadAsync(Guid genreId, int page, int pageSize)
    {
        var all = await _movies.Query().AsNoTracking().Include(m => m.Genre).ToListAsync();   // SELECT de TOUS les films
        var filtered = all.Where(m => m.IsAvailable && m.GenreId == genreId)                  // en mémoire (LINQ to Objects)
                          .OrderBy(m => m.Name).ToList();
        var items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return new PagedResult<Movie>(items, page, pageSize, filtered.Count);
    }

    // ---------- I.5 ----------
    public Task<List<MovieListItemVm>> GetMovieListAsync() =>                              // 5 Select
        _movies.Query().AsNoTracking()
               .Select(m => new MovieListItemVm { Name = m.Name, GenreName = m.Genre!.Name, IsAvailable = m.IsAvailable })
               .ToListAsync();

    public async Task<List<GenreCountVm>> GetMovieCountByGenreAsync()                      // 6 GroupBy
    {
        var counts = await _movies.Query().GroupBy(m => m.GenreId)
                                  .Select(g => new { GenreId = g.Key, Count = g.Count() })
                                  .ToDictionaryAsync(x => x.GenreId, x => x.Count);
        var genres = await _genres.GetAllAsync();       // on part des genres pour garder ceux sans film
        return genres.Select(g => new GenreCountVm(g.Name, counts.GetValueOrDefault(g.Id)))
                     .OrderByDescending(x => x.Count).ThenBy(x => x.GenreName).ToList();
    }

    public async Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)   // 7
    {
        var q = _movies.Query().AsNoTracking().Include(m => m.Genre).AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim().ToLower();
            q = q.Where(m => m.Name.ToLower().Contains(k));                // insensible à la casse
        }
        if (genreId.HasValue) q = q.Where(m => m.GenreId == genreId.Value);
        if (onlyAvailable)    q = q.Where(m => m.IsAvailable);
        return await q.OrderBy(m => m.Name).ToListAsync();                 // exécution ici seulement
    }

    public async Task<bool> CanDeleteGenreAsync(Guid genreId) =>                           // 8 Any / All
        !await _movies.Query().AnyAsync(m => m.GenreId == genreId);
        // équivalent : await _movies.Query().AllAsync(m => m.GenreId != genreId);

    public Task<bool> MovieExistsAsync(int id) => _movies.Query().AnyAsync(m => m.Id == id);
}