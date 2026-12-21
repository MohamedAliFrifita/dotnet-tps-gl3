using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;

namespace AspCoreFirstApp.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly RentalDbContext _rentalDb;
    private readonly ReviewService _reviews;
    private readonly RentalService _rentalService;

    public MovieController(ApplicationDbContext db, RentalDbContext rentalDb,
                        ReviewService reviews, RentalService rentalService)
        => (_db, _rentalDb, _reviews, _rentalService) = (db, rentalDb, reviews, rentalService);

    // READ (version simple, remplacée en Q3)
    public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _db.Movies.AsNoTracking().Include(m => m.Genre).AsQueryable();

        query = sortOrder switch
        {
            "name_desc"  => query.OrderByDescending(m => m.Name),
            "genre_asc"  => query.OrderBy(m => m.Genre!.Name).ThenBy(m => m.Name),
            "genre_desc" => query.OrderByDescending(m => m.Genre!.Name).ThenBy(m => m.Name),
            _            => query.OrderBy(m => m.Name)
        };

        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var movies = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewData["CurrentSort"] = sortOrder;
        ViewData["NameSort"]  = sortOrder == "name_desc" ? "name_asc" : "name_desc";
        ViewData["GenreSort"] = sortOrder == "genre_asc" ? "genre_desc" : "genre_asc";
        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;
        ViewData["PageSize"] = pageSize;

        return View(movies);
    }

    public async Task<IActionResult> Details(int id)
    {
        var movie = await _db.Movies.AsNoTracking().Include(m => m.Genre)
                                    .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        var vm = new MovieDetailsViewModel
        {
            Movie = movie,
            Customers = await _rentalDb.Customers.AsNoTracking().OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
                .ToListAsync(),
            Reviews = await _reviews.GetByMovieAsync(id),
            AverageRating = await _reviews.GetAverageRatingAsync(id)
        };
        return View(vm);
    }

    // CREATE
    public IActionResult Create()
    {
        PopulateGenres();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
    {
        ModelState.Remove(nameof(Movie.Genre));
        if (!await _db.Genres.AnyAsync(g => g.Id == movie.GenreId))
            ModelState.AddModelError(nameof(Movie.GenreId), "Genre invalide.");

        if (!ModelState.IsValid) { PopulateGenres(movie.GenreId); return View(movie); }

        movie.IsAvailable = true;   // jamais saisi par l'utilisateur
        _db.Movies.Add(movie);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        PopulateGenres(movie.GenreId);
        return View(movie);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
    {
        if (id != movie.Id) return NotFound();
        ModelState.Remove(nameof(Movie.Genre));
        if (!ModelState.IsValid) { PopulateGenres(movie.GenreId); return View(movie); }

        var existing = await _db.Movies.FindAsync(id);
        if (existing == null) return NotFound();
        existing.Name = movie.Name;
        existing.GenreId = movie.GenreId;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _db.Movies.AsNoTracking().Include(m => m.Genre)
                                    .FirstOrDefaultAsync(m => m.Id == id);
        return movie == null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie != null)
        {
            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateGenres(object? selected = null)
        => ViewBag.GenreId = new SelectList(_db.Genres.AsNoTracking(), "Id", "Name", selected);
        
    
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int id, int rating, string? comment, string? tags)
    {
        if (!await _db.Movies.AnyAsync(m => m.Id == id)) return NotFound();

        await _reviews.CreateAsync(new Review
        {
            MovieId = id,
            Rating = Math.Clamp(rating, 1, 5),
            Comment = comment,
            Tags = (tags ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
        });
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int id, int customerId)
    {
        var result = await _rentalService.RentAsync(id, customerId);
        if (result.Success) TempData["Success"] = "Location enregistrée.";
        else TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Details), new { id });
    }
}