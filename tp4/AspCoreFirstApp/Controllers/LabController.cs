using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Services;
namespace AspCoreFirstApp.Controllers;
[AllowAnonymous]
public class LabController : Controller
{
    private readonly IMovieService _s;
    private readonly IRentalService _r;
    public LabController(IMovieService s, IRentalService r) { _s = s; _r = r; }
    private static object V(IEnumerable<AspCoreFirstApp.Models.Movie> l) =>
        l.Select(m => new { m.Id, m.Name, Genre = m.Genre?.Name, m.IsAvailable });

    public async Task<IActionResult> Q1(Guid genreId) => Json(V(await _s.GetByGenreChosenAsync(genreId)));
    public async Task<IActionResult> Q2() => Json(V(await _s.GetAllOrderedAsync()));
    public async Task<IActionResult> Q3(Guid genreId) => Json(V(await _s.GetByGenreIdAsync(genreId)));
    public async Task<IActionResult> Q4(Guid genreId, int page = 1) => Json(V((await _s.GetAvailableByGenrePagedAsync(genreId, null, page, 2)).Items));
    public async Task<IActionResult> Q4Bad(Guid genreId, int page = 1) => Json(V((await _s.GetAvailableByGenrePagedBadAsync(genreId, page, 2)).Items));
    public async Task<IActionResult> Q5() => Json(await _s.GetMovieListAsync());
    public async Task<IActionResult> Q6() => Json(await _s.GetMovieCountByGenreAsync());
    public async Task<IActionResult> Q7(string? k, Guid? genreId, bool dispo) => Json(V(await _s.SearchAsync(k, genreId, dispo)));
    public async Task<IActionResult> Q8(Guid genreId) => Json(await _s.CanDeleteGenreAsync(genreId));
    public async Task<IActionResult> R1(int customerId) => Json(await _r.GetRentalHistoryAsync(customerId));
    public async Task<IActionResult> R9(int customerId) => Json(await _r.GetLastRentalsAsync(customerId, 2));
    public async Task<IActionResult> R10() => Json(await _r.GetMostRentedMoviesAsync(3));
    public async Task<IActionResult> R11() => Json(await _r.GetNeverRentedMoviesAsync());
    public async Task<IActionResult> R12() => Json(await _r.GetAverageRentalsPerCustomerAsync());
}