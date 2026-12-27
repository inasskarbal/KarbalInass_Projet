using System.ComponentModel.DataAnnotations;

namespace KarbalInass_MVC.Entity;

public class AdventureRemix
{
    public int Id { get; set; }

    public int OriginalAdventureId { get; set; }
    public Adventure OriginalAdventure { get; set; } = null!;

    public int RemixAdventureId { get; set; }
    public Adventure RemixAdventure { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
