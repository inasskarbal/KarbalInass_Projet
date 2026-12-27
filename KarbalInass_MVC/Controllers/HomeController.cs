using Microsoft.AspNetCore.Mvc;

namespace KarbalInass_MVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
