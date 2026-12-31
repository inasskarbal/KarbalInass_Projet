using KarbalInass_MVC.Services;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KarbalInass_MVC.Controllers;

[Authorize]
public class AdventuresController(ApplicationDbContext db, PhotoUpload photos) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Remix(int id, [FromServices] AdventureRemixService service)
    {
        var copy = await service.CopyAsync(id, UserId);
        if (copy == null) return NotFound();
        TempData["Message"] = "Votre copie est en brouillon. Personnalisez-la avant publication.";
        return RedirectToAction(nameof(Edit), new { copy.Id });
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool CanEdit(Adventure a) => a.UserId == UserId || User.IsInRole("Admin");

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? q, int? category, string? destination, AdventureType? type, string? sort)
    {
        var query = db.Adventures.Include(a => a.User).Include(a => a.Category)
            .Where(a => a.Status == AdventureStatus.Published);
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(a => a.Title.Contains(q) || a.Description.Contains(q) || a.Destination.Contains(q));
        if (category.HasValue) query = query.Where(a => a.CategoryId == category);
        if (!string.IsNullOrWhiteSpace(destination))
            query = query.Where(a => a.Destination.Contains(destination));
        if (type.HasValue) query = query.Where(a => a.AdventureType == type);
        query = sort switch
        {
            "popular" => query.OrderByDescending(a => a.Likes.Count).ThenByDescending(a => a.CreatedAt),
            "old" => query.OrderBy(a => a.CreatedAt),
            _ => query.OrderByDescending(a => a.CreatedAt)
        };
        ViewBag.CategoryList = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
        return View(await query.ToListAsync());
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var a = await db.Adventures.Include(a => a.AdventureStops).ThenInclude(s => s.Place)
            .Include(a => a.Comments).ThenInclude(c => c.User)
            .Include(a => a.Source!).ThenInclude(r => r.OriginalAdventure).ThenInclude(o => o.User)
            .AsSplitQuery()
            .Include(a => a.User).Include(a => a.Category)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (a == null || (a.Status == AdventureStatus.Draft && a.UserId != UserId)) return NotFound();
        ViewBag.LikeCount = await db.Likes.CountAsync(l => l.AdventureId == id);
        ViewBag.Liked = await db.Likes.AnyAsync(l => l.AdventureId == id && l.UserId == UserId);
        ViewBag.Saved = await db.Favorites.AnyAsync(f => f.AdventureId == id && f.UserId == UserId);
        ViewBag.Owner = CanEdit(a);
        return View(a);
    }

    private async Task<IActionResult> Editor(AdventureForm form)
    {
        ViewBag.Categories = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
        return View(form);
    }

    public Task<IActionResult> Create() => Editor(new AdventureForm());

    [HttpPost]
    public Task<IActionResult> Create(AdventureForm form) =>
        Save(new Adventure { UserId = UserId }, form);

    public async Task<IActionResult> Edit(int id)
    {
        var a = await db.Adventures.FindAsync(id);
        if (a == null) return NotFound();
        if (!CanEdit(a) || (a.Status == AdventureStatus.Draft && a.UserId != UserId)) return Forbid();
        return await Editor(new AdventureForm
        {
            Title = a.Title, Description = a.Description, Destination = a.Destination,
            CategoryId = a.CategoryId, Duration = a.Duration, Difficulty = a.Difficulty,
            AdventureType = a.AdventureType, Status = a.Status
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, AdventureForm form)
    {
        var a = await db.Adventures.FindAsync(id);
        if (a == null) return NotFound();
        if (!CanEdit(a) || (a.Status == AdventureStatus.Draft && a.UserId != UserId)) return Forbid();
        return await Save(a, form);
    }

    private async Task<IActionResult> Save(Adventure a, AdventureForm form)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == form.CategoryId))
            ModelState.AddModelError("CategoryId", "Catégorie inconnue.");
        if (form.AdventureType == AdventureType.Story && await db.AdventureStops.AnyAsync(s => s.AdventureId == a.Id))
            ModelState.AddModelError("AdventureType", "Retirez les étapes avant de passer au récit.");
        if (!ModelState.IsValid) return await Editor(form);
        if (form.Cover != null)
        {
            var path = await photos.SaveAsync(form.Cover);
            if (path == null)
            {
                ModelState.AddModelError("Cover", "Image PNG ou JPEG de 5 Mo maximum.");
                return await Editor(form);
            }
            a.CoverImage = path;
        }
        a.Title = form.Title;
        a.Description = form.Description;
        a.Destination = form.Destination;
        a.CategoryId = form.CategoryId;
        a.AdventureType = form.AdventureType;
        a.Difficulty = form.Difficulty;
        a.Duration = form.Duration;
        a.Status = form.Status;
        if (a.Id == 0) db.Adventures.Add(a);
        else a.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { a.Id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var a = await db.Adventures.FindAsync(id);
        if (a == null) return NotFound();
        if (!CanEdit(a) || (a.Status == AdventureStatus.Draft && a.UserId != UserId)) return Forbid();
        return View(a);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var a = await db.Adventures.FindAsync(id);
        if (a == null) return NotFound();
        if (!CanEdit(a) || (a.Status == AdventureStatus.Draft && a.UserId != UserId)) return Forbid();
        // Conserver les copies indépendantes si la source est supprimée.
        db.AdventureRemixes.RemoveRange(await db.AdventureRemixes.Where(r => r.OriginalAdventureId == id).ToListAsync());
        db.Adventures.Remove(a);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
