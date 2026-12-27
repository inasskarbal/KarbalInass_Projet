using System.ComponentModel.DataAnnotations;

namespace KarbalInass_MVC.Entity;

public class Favorite
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public int AdventureId { get; set; }
    public Adventure Adventure { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
