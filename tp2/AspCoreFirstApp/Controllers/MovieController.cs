using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Controllers;


public class MovieController : Controller
{
    private static readonly List<Movie> _movies = new()
    {
        new Movie { Id = 1, Name = "Inception",        ImageUrl = "/images/inception.jpg" },
        new Movie { Id = 2, Name = "The Matrix",       ImageUrl = "/images/matrix.jpg" },
        new Movie { Id = 3, Name = "Interstellar",     ImageUrl = "/images/interstellar.jpg" },
        new Movie { Id = 4, Name = "Blade Runner 2049",ImageUrl = "/images/bladerunner.jpg" },
    };

    private static readonly List<Customer> _customers = new()
    {
        new Customer { Id = 1, Name = "Ali" },
        new Customer { Id = 2, Name = "Sara" },
        new Customer { Id = 3, Name = "Youssef" },
    };


    [Route("Movie")]
    [Route("Movie/Index")]
    public IActionResult Index()
    {
        var movies = new List<Movie>
        {
            new Movie { Id = 1, Name = "Movie 1" },
            new Movie { Id = 2, Name = "Movie 2" },
            new Movie { Id = 3, Name = "Movie 3" },
        };
        return View(_movies);
    }

    [Route("Movie/Edit/{id:int}")]
    public IActionResult Edit(int id)
    {
        return Content("Test Id " + id);
    }

    [Route("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
    public IActionResult ByRelease(int year, int? month)
    {
    return Content(month.HasValue
        ? $"Films de {month}/{year}"
        : $"Tous les films de {year}");
    }

    public IActionResult Details(int id)
    {
        var movie = _movies.FirstOrDefault(m => m.Id == id);
        if (movie == null) return NotFound();

        var vm = new MovieCustomerViewModel { Movie = movie, Customers = _customers };
        return View(vm);
    }

    public IActionResult CustomerDetails(int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer == null)
            return Content("Client introuvable");
        return Content(customer.Name);
    }



}