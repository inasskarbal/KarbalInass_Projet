using KarbalInass_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace KarbalInass_MVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult About()
    {
        ViewBag.Title = "Présentation";
        var model = new AboutViewModel("OUTSIDE", "Une communauté pour découvrir des aventures, partager des récits et adapter des itinéraires.");
        return View(model);
    }
}
