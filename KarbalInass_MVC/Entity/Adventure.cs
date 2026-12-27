using System.ComponentModel.DataAnnotations;

namespace KarbalInass_MVC.Entity;

public enum AdventureType { Story, Route }
public enum AdventureStatus { Draft, Published }

public class Adventure
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(5000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(500)]
    public string? CoverImage { get; set; }

    public AdventureType AdventureType { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    [Required, StringLength(150)]
    public string Destination { get; set; } = string.Empty;

    // Durée en minutes
    [Range(1, int.MaxValue)]
    public int? Duration { get; set; }

    [StringLength(50)]
    public string? Difficulty { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public AdventureStatus Status { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public ICollection<AdventureStop> AdventureStops { get; set; } = new List<AdventureStop>();

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public ICollection<Like> Likes { get; set; } = new List<Like>();

    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public ICollection<AdventureRemix> Remixes { get; set; } = new List<AdventureRemix>();

    public AdventureRemix? Source { get; set; }
}
