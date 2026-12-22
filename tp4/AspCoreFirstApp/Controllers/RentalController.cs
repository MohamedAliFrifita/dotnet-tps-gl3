using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using AspCoreFirstApp.ViewModels;
namespace AspCoreFirstApp.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly IRentalService _rentals;
    private readonly UserManager<ApplicationUser> _userManager;
    public RentalController(IRentalService rentals, UserManager<ApplicationUser> userManager)
        => (_rentals, _userManager) = (rentals, userManager);

    // Route par attribut : le paramètre s'appelle movieId (la route conventionnelle attend {id})
    [HttpPost("Rental/Louer/{movieId:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var result = await _rentals.RentAsync(movieId, _userManager.GetUserId(User)!);
        if (result.Success) TempData["Success"] = "Location enregistrée.";
        else TempData["Error"] = result.Error;
        return RedirectToAction(nameof(MesLocations));
    }

    public async Task<IActionResult> MesLocations()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user?.CustomerId is null) return View(new List<RentalHistoryItemVm>());
        return View(await _rentals.GetRentalHistoryAsync(user.CustomerId.Value));   // uniquement SES locations
    }

    public async Task<IActionResult> Details(int id)
    {
        //var vm = await _rentals.GetRentalDetailsInsecureAsync(id);
        var vm = await _rentals.GetRentalDetailsAsync(id, _userManager.GetUserId(User)!);   // version corrigée
        return vm is null ? NotFound() : View(vm);
    }
}