using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;

namespace AspCoreFirstApp.Controllers;

public class MovieController : Controller
{
    private readonly IMovieService _service;
    public MovieController(IMovieService service) => _service = service;

    // ---------- Lecture (accès anonyme) ----------
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
    {
        var r = await _service.GetPageAsync(sortOrder, page, pageSize);
        ViewData["CurrentSort"] = sortOrder;
        ViewData["NameSort"]  = sortOrder == "name_desc" ? "name_asc"  : "name_desc";
        ViewData["GenreSort"] = sortOrder == "genre_asc" ? "genre_desc" : "genre_asc";
        ViewData["Page"] = r.Page;
        ViewData["TotalPages"] = r.TotalPages;
        ViewData["PageSize"] = r.PageSize;
        return View(r.Items);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var vm = await _service.GetDetailsAsync(id);
        return vm is null ? NotFound() : View(vm);
    }

    // ---------- Création (Admin) ----------
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.GenreId = await _service.GetGenreItemsAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
    {
        ModelState.Remove(nameof(Movie.Genre));
        if (!await _service.GenreExistsAsync(movie.GenreId))
            ModelState.AddModelError(nameof(Movie.GenreId), "Genre invalide.");

        if (!ModelState.IsValid)
        {
            ViewBag.GenreId = await _service.GetGenreItemsAsync(movie.GenreId);
            return View(movie);
        }
        await _service.CreateAsync(movie);        // IsAvailable = true fixé dans le service
        return RedirectToAction(nameof(Index));
    }

    // ---------- Modification (Admin) ----------
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var m = await _service.GetWithGenreAsync(id);
        if (m is null) return NotFound();
        ViewBag.GenreId = await _service.GetGenreItemsAsync(m.GenreId);
        return View(m);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
    {
        if (id != movie.Id) return NotFound();
        ModelState.Remove(nameof(Movie.Genre));
        if (!ModelState.IsValid)
        {
            ViewBag.GenreId = await _service.GetGenreItemsAsync(movie.GenreId);
            return View(movie);
        }
        return await _service.UpdateAsync(id, movie.Name, movie.GenreId)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    // ---------- Suppression (Admin) ----------
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var m = await _service.GetWithGenreAsync(id);
        return m is null ? NotFound() : View(m);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    // ---------- Avis (utilisateur connecté) ----------
    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> AddReview(int id, int rating, string? comment, string? tags)
    {
        if (!await _service.MovieExistsAsync(id)) return NotFound();
        await _service.AddReviewAsync(id, rating, comment, tags);
        return RedirectToAction(nameof(Details), new { id });
    }
}