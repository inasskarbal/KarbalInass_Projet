namespace KarbalInass_MVC.Services;

public class AdventureRemixService(ApplicationDbContext db)
{
    public async Task<Adventure?> CopyAsync(int id, string userId)
    {
        var original = await db.Adventures.AsNoTracking().Include(a => a.AdventureStops)
            .SingleOrDefaultAsync(a => a.Id == id && a.Status == AdventureStatus.Published);
        if (original == null) return null;

        var copy = new Adventure
        {
            UserId = userId,
            Status = AdventureStatus.Draft,
            Title = original.Title,
            Description = original.Description,
            AdventureType = original.AdventureType,
            CoverImage = original.CoverImage,
            Destination = original.Destination,
            CategoryId = original.CategoryId,
            Duration = original.Duration,
            Difficulty = original.Difficulty,
            Source = new AdventureRemix { OriginalAdventureId = id }
        };
        foreach (var step in original.AdventureStops)
        {
            copy.AdventureStops.Add(new AdventureStop
            {
                PlaceId = step.PlaceId, StopOrder = step.StopOrder,
                Duration = step.Duration, Description = step.Description
            });
        }
        // Une seule transaction implicite pour la copie, les étapes et la provenance.
        db.Adventures.Add(copy);
        await db.SaveChangesAsync();
        return copy;
    }
}
