namespace KarbalInass_MVC.Controllers;

[Authorize]
public class CommunityController(ApplicationDbContext db) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private Task<bool> Published(int id) =>
        db.Adventures.AnyAsync(a => a.Id == id && a.Status == AdventureStatus.Published);

    public async Task<IActionResult> Favorites()
    {
        var items = await db.Adventures.Include(a => a.User)
            .Where(a => a.Status == AdventureStatus.Published && a.Favorites.Any(f => f.UserId == UserId))
            .ToListAsync();
        return View(items);
    }

    [HttpPost]
    public async Task<IActionResult> Like(int id)
    {
        if (!await Published(id)) return NotFound();
        var item = await db.Likes.SingleOrDefaultAsync(x => x.UserId == UserId && x.AdventureId == id);
        if (item == null)
            db.Likes.Add(new Like { UserId = UserId, AdventureId = id });
        else
            db.Likes.Remove(item);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        {
            TempData["Message"] = "Déjà enregistré.";
        }
        return RedirectToAction("Details", "Adventures", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Favorite(int id)
    {
        if (!await Published(id)) return NotFound();
        var item = await db.Favorites.SingleOrDefaultAsync(x => x.UserId == UserId && x.AdventureId == id);
        if (item == null)
            db.Favorites.Add(new Favorite { UserId = UserId, AdventureId = id });
        else
            db.Favorites.Remove(item);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        {
            TempData["Message"] = "Déjà enregistré.";
        }
        return RedirectToAction("Details", "Adventures", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Comment(int id, string? content)
    {
        if (!await Published(id)) return NotFound();
        if (string.IsNullOrWhiteSpace(content) || content.Length > 2000)
            TempData["Message"] = "Saisissez un commentaire de 1 à 2 000 caractères.";
        else
        {
            db.Comments.Add(new Comment { UserId = UserId, AdventureId = id, Content = content.Trim() });
            await db.SaveChangesAsync();
        }
        return RedirectToAction("Details", "Adventures", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteComment(int id, bool dashboard = false)
    {
        var comment = await db.Comments.FindAsync(id);
        if (comment == null) return NotFound();
        if (comment.UserId != UserId && !User.IsInRole("Admin")) return Forbid();
        db.Comments.Remove(comment);
        await db.SaveChangesAsync();
        if (dashboard && User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
        return RedirectToAction("Details", "Adventures", new { id = comment.AdventureId });
    }
}
