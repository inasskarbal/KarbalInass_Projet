namespace KarbalInass_MVC.Controllers;

public class PlacesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Places.OrderBy(p => p.Name).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var place = await db.Places.FindAsync(id);
        if (place == null) return NotFound();
        ViewBag.Items = await db.Adventures.Include(a => a.User)
            .Where(a => a.Status == AdventureStatus.Published &&
                (a.AdventureStops.Any(s => s.PlaceId == id) ||
                 a.Destination == place.Name || a.Destination == place.City))
            .ToListAsync();
        return View(place);
    }
}
