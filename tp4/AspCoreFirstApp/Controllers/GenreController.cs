using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;

namespace AspCoreFirstApp.Controllers;

[Authorize(Roles = "Admin")]
public class GenreController : Controller
{
    private readonly IGenreService _service;
    public GenreController(IGenreService service) => _service = service;

    [AllowAnonymous]
    public async Task<IActionResult> Index() => View(await _service.GetAllAsync());

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        ModelState.Remove(nameof(Genre.Movies));
        if (!ModelState.IsValid) return View(genre);
        await _service.CreateAsync(genre);
        return RedirectToAction(nameof(Index));
    }
}