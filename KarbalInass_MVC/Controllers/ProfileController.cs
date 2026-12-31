using KarbalInass_MVC.Services;

namespace KarbalInass_MVC.Controllers;

[Authorize]
public class ProfileController(ApplicationDbContext db, PhotoUpload photos) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public Task<IActionResult> Index() => Show(UserId, true);

    [AllowAnonymous]
    public Task<IActionResult> Public(string id) => Show(id, false);

    private async Task<IActionResult> Show(string id, bool mine)
    {
        var user = await db.Users.FindAsync(id);
        if (user == null) return NotFound();
        ViewBag.Mine = mine;
        ViewBag.Items = await db.Adventures.Include(a => a.User).Include(a => a.Source)
            .Where(a => a.UserId == id && (mine || a.Status == AdventureStatus.Published))
            .OrderByDescending(a => a.CreatedAt).ToListAsync();
        return View("Index", user);
    }

    public async Task<IActionResult> Edit()
    {
        var user = await db.Users.FindAsync(UserId);
        if (user == null) return NotFound();
        return View(new ProfileForm
        {
            FirstName = user.FirstName, LastName = user.LastName, Biography = user.Biography
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ProfileForm form)
    {
        if (!ModelState.IsValid) return View(form);
        var user = await db.Users.FindAsync(UserId);
        if (user == null) return NotFound();
        if (form.Photo != null)
        {
            var path = await photos.SaveAsync(form.Photo);
            if (path == null)
            {
                ModelState.AddModelError("Photo", "Choisissez un JPEG ou PNG de 5 Mo maximum.");
                return View(form);
            }
            user.ProfilePicture = path;
        }
        user.FirstName = form.FirstName;
        user.LastName = form.LastName;
        user.Biography = form.Biography;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
