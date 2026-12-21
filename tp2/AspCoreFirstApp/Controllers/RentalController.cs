using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers;

public class RentalController : Controller
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rental;
    public RentalController(ApplicationDbContext catalog, RentalDbContext rental)
        => (_catalog, _rental) = (catalog, rental);

    public async Task<IActionResult> Rent(int movieId)
    {
        ViewBag.MovieId = movieId;
        ViewBag.Customers = new SelectList(await _rental.Customers.AsNoTracking().ToListAsync(), "Id", "Name");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int movieId, int customerId)
    {
        var movie = await _catalog.Movies.FindAsync(movieId);
        if (movie is null || !movie.IsAvailable) return Content("Film indisponible");
        if (await _rental.Customers.FindAsync(customerId) is null) return Content("Client introuvable");

        _rental.Rentals.Add(new Rental { MovieId = movieId, CustomerId = customerId });
        await _rental.SaveChangesAsync();          // transaction 1 -> RentalDb

        // throw new Exception("panne simulée");   // à décommenter pour l'expérience

        movie.IsAvailable = false;
        await _catalog.SaveChangesAsync();         // transaction 2 -> CinemaDb
        return RedirectToAction("Index", "Movie");
    }
}