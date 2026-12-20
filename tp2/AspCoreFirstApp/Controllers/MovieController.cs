using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;
    public MovieController(ApplicationDbContext db) => _db = db;

    // READ (version simple, remplacée en Q3)
    public async Task<IActionResult> Index()
        => View(await _db.Movies.AsNoTracking().Include(m => m.Genre).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var movie = await _db.Movies.AsNoTracking().Include(m => m.Genre)
                                    .FirstOrDefaultAsync(m => m.Id == id);
        return movie == null ? NotFound() : View(movie);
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
        if (!ModelState.IsValid) { PopulateGenres(movie.GenreId); return View(movie); }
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
}