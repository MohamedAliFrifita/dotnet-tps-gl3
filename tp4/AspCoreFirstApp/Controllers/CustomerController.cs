using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;

namespace AspCoreFirstApp.Controllers;

[Authorize(Roles = "Admin")]
public class CustomerController : Controller
{
    private readonly ICustomerService _service;
    public CustomerController(ICustomerService service) => _service = service;

    // Méthode 1 : Include
    public async Task<IActionResult> Index() => View(await _service.GetWithIncludeAsync());

    // Méthode 2 : Select vers un ViewModel
    public async Task<IActionResult> IndexLight() => View("Index", await _service.GetLightAsync());

    public async Task<IActionResult> Create()
    {
        ViewBag.Memberships = await _service.GetMembershipItemsAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Email,MembershipTypeId")] Customer c)
    {
        ModelState.Remove(nameof(Customer.MembershipType));
        ModelState.Remove(nameof(Customer.Rentals));
        if (!ModelState.IsValid)
        {
            ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            ViewBag.Memberships = await _service.GetMembershipItemsAsync();
            return View(c);
        }
        await _service.CreateAsync(c);
        return RedirectToAction(nameof(Index));
    }
}