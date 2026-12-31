namespace KarbalInass_MVC.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.UserCount = await db.Users.CountAsync();
        ViewBag.Total = await db.Adventures.CountAsync();
        ViewBag.CommentCount = await db.Comments.CountAsync();
        ViewBag.RemixCount = await db.AdventureRemixes.CountAsync();
        ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.Places = await db.Places.OrderBy(p => p.Name).ToListAsync();
        ViewBag.Adventures = await db.Adventures.Where(a => a.Status == AdventureStatus.Published).ToListAsync();
        ViewBag.Comments = await db.Comments.Where(c => c.Adventure.Status == AdventureStatus.Published).ToListAsync();
        ViewBag.Admins = (await users.GetUsersInRoleAsync("Admin")).Select(u => u.Id).ToList();
        return View(await db.Users.OrderBy(u => u.FirstName).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Role(string id, bool grant)
    {
        if (id == users.GetUserId(User)) return Forbid();
        var target = await users.FindByIdAsync(id);
        if (target == null || target.PasswordHash == null) return NotFound();
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        if (!await users.IsInRoleAsync(target, "Admin") && grant)
        {
            if (!(await users.AddToRoleAsync(target, "Admin")).Succeeded) return Conflict();
        }
        else if (!grant && await users.IsInRoleAsync(target, "Admin"))
        {
            if ((await users.GetUsersInRoleAsync("Admin")).Count <= 1) return Forbid();
            if (!(await users.RemoveFromRoleAsync(target, "Admin")).Succeeded) return Conflict();
        }
        if (!(await users.UpdateSecurityStampAsync(target)).Succeeded) return Conflict();
        await transaction.CommitAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Category(int? id)
    {
        if (id == null) return View(new CategoryForm());
        var item = await db.Categories.FindAsync(id);
        if (item == null) return NotFound();
        return View(new CategoryForm { Name = item.Name, Description = item.Description });
    }

    [HttpPost]
    public async Task<IActionResult> Category(int? id, CategoryForm form)
    {
        if (await db.Categories.AnyAsync(x => x.Name == form.Name && x.Id != id))
            ModelState.AddModelError("Name", "Nom déjà utilisé.");
        if (!ModelState.IsValid) return View(form);
        var item = id == null ? new Category() : await db.Categories.FindAsync(id);
        if (item == null) return NotFound();
        item.Name = form.Name;
        item.Description = form.Description;
        if (id == null) db.Categories.Add(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var item = await db.Categories.FindAsync(id);
        if (item == null) return NotFound();
        if (await db.Adventures.AnyAsync(x => x.CategoryId == id))
            TempData["Message"] = "Suppression impossible, une aventure utilise cet élément.";
        else
        {
            db.Categories.Remove(item);
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Place(int? id)
    {
        if (id == null) return View(new PlaceForm());
        var item = await db.Places.FindAsync(id);
        if (item == null) return NotFound();
        return View(new PlaceForm { Name = item.Name, City = item.City, Country = item.Country, Description = item.Description });
    }

    [HttpPost]
    public async Task<IActionResult> Place(int? id, PlaceForm form)
    {
        if (await db.Places.AnyAsync(x => x.Name == form.Name && x.Id != id))
            ModelState.AddModelError("Name", "Nom déjà utilisé.");
        if (!ModelState.IsValid) return View(form);
        var item = id == null ? new Place() : await db.Places.FindAsync(id);
        if (item == null) return NotFound();
        item.Name = form.Name;
        item.City = form.City;
        item.Country = form.Country;
        item.Description = form.Description;
        if (id == null) db.Places.Add(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeletePlace(int id)
    {
        var item = await db.Places.FindAsync(id);
        if (item == null) return NotFound();
        if (await db.AdventureStops.AnyAsync(x => x.PlaceId == id))
            TempData["Message"] = "Suppression impossible, une aventure utilise cet élément.";
        else
        {
            db.Places.Remove(item);
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
