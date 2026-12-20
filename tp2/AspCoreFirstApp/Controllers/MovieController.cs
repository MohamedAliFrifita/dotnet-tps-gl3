using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;

namespace AspCoreFirstApp.Controllers;


public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;
    public MovieController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
        => View(await _db.Movies.AsNoTracking().ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();
        return View(movie);
    }
}