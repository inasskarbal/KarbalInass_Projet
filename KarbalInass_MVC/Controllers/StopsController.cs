using Microsoft.AspNetCore.Mvc.Rendering;

namespace KarbalInass_MVC.Controllers;

[Authorize]
public class StopsController(ApplicationDbContext db) : Controller
{
    private Task<Adventure?> MyRoute(int id)
    {
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return db.Adventures.Include(a => a.AdventureStops)
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == uid && a.AdventureType == AdventureType.Route);
    }

    private static int NextOrder(Adventure route)
    {
        int last = route.AdventureStops.Select(s => s.StopOrder).DefaultIfEmpty().Max();
        return last == int.MaxValue ? 1 : last + 1;
    }

    private async Task<IActionResult> Editor(StopForm form)
    {
        ViewBag.Places = new SelectList(await db.Places.OrderBy(p => p.Name).ToListAsync(), "Id", "Name");
        return View(form);
    }

    public async Task<IActionResult> Edit(int id, int? stopId)
    {
        var route = await MyRoute(id);
        if (route == null) return NotFound();
        if (stopId == null)
            return await Editor(new StopForm { StopOrder = NextOrder(route) });
        var stop = route.AdventureStops.FirstOrDefault(s => s.Id == stopId);
        if (stop == null) return NotFound();
        return await Editor(new StopForm
        {
            PlaceId = stop.PlaceId, StopOrder = stop.StopOrder,
            Description = stop.Description, Duration = stop.Duration
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, int? stopId, StopForm form)
    {
        var route = await MyRoute(id);
        if (route == null) return NotFound();
        var stop = stopId == null ? new AdventureStop() : route.AdventureStops.FirstOrDefault(s => s.Id == stopId);
        if (stop == null) return NotFound();
        if (route.AdventureStops.Any(s => s.StopOrder == form.StopOrder && s.Id != stop.Id))
            ModelState.AddModelError("StopOrder", "Ce numéro est déjà utilisé. Choisissez un numéro libre.");
        if (!await db.Places.AnyAsync(p => p.Id == form.PlaceId))
            ModelState.AddModelError("PlaceId", "Lieu inconnu.");
        if (!ModelState.IsValid) return await Editor(form);
        stop.PlaceId = form.PlaceId;
        stop.StopOrder = form.StopOrder;
        stop.Description = form.Description;
        stop.Duration = form.Duration;
        if (stopId == null) route.AdventureStops.Add(stop);
        route.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction("Details", "Adventures", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, int stopId)
    {
        var route = await MyRoute(id);
        var stop = route?.AdventureStops.FirstOrDefault(s => s.Id == stopId);
        if (stop == null) return NotFound();
        db.AdventureStops.Remove(stop);
        await db.SaveChangesAsync();
        return RedirectToAction("Details", "Adventures", new { id });
    }
}
