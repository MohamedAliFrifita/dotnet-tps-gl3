using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers;

public class CustomerController : Controller
{
    private readonly RentalDbContext _db;
    public CustomerController(RentalDbContext db) => _db = db;

    // Méthode 1 : Include (charge toutes les colonnes des deux tables)
    public async Task<IActionResult> Index()
    {
        var query = _db.Customers.AsNoTracking()
                       .Include(c => c.MembershipType)
                       .OrderBy(c => c.Name);
        Console.WriteLine("=== INCLUDE ===\n" + query.ToQueryString());

        var customers = await query.ToListAsync();
        var vm = customers.Select(c => new CustomerListItemViewModel
        {
            Name = c.Name, Email = c.Email,
            MembershipName = c.MembershipType?.Name ?? "-",
            DiscountPercent = c.MembershipType?.DiscountPercent ?? 0
        }).ToList();
        return View(vm);
    }

    // Méthode 2 : Select vers un ViewModel (seulement les colonnes utiles)
    public async Task<IActionResult> IndexLight()
    {
        var query = _db.Customers.AsNoTracking()
                       .OrderBy(c => c.Name)
                       .Select(c => new CustomerListItemViewModel
                       {
                           Name = c.Name, Email = c.Email,
                           MembershipName = c.MembershipType!.Name,
                           DiscountPercent = c.MembershipType!.DiscountPercent
                       });
        Console.WriteLine("=== SELECT ===\n" + query.ToQueryString());
        return View("Index", await query.ToListAsync());
    }

    public IActionResult Create()
    {
        LoadMemberships();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,Email,MembershipTypeId")] Customer c)
    {
        if (!ModelState.IsValid)
        {
            LoadMemberships();
            ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                    
            return View(c);
        }
        _db.Customers.Add(c);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    private void LoadMemberships()
    {
        ViewBag.Memberships = _db.MembershipTypes.AsNoTracking()
            .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
            .ToList();
    }
}