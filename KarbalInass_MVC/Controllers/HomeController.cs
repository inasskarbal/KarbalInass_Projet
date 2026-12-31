using KarbalInass_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace KarbalInass_MVC.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
        var recent = await db.Adventures.Include(a => a.User)
            .Where(a => a.Status == AdventureStatus.Published)
            .OrderByDescending(a => a.CreatedAt).Take(3).ToListAsync();
        return View(recent);
    }

    public IActionResult About()
    {
        ViewBag.Title = "Présentation";
        var model = new AboutViewModel("OUTSIDE", "Une communauté pour découvrir des aventures, partager des récits et adapter des itinéraires.");
        return View(model);
    }
}
