using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;
namespace AspCoreFirstApp.Controllers;

[Authorize(Roles = "Admin")]
public class UserManagementController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    public UserManagementController(UserManager<ApplicationUser> users) => _users = users;

    public async Task<IActionResult> Index() =>
        View(await _users.Users.AsNoTracking().OrderBy(u => u.Email)
                         .Select(u => new UserListItemVm { Email = u.Email ?? "", City = u.City })
                         .ToListAsync());
}

public class UserListItemVm
{
    public string Email { get; set; } = "";
    public string City { get; set; } = "";
}