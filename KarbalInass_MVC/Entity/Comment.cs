using System.ComponentModel.DataAnnotations;

namespace KarbalInass_MVC.Entity;

public class Comment
{
    public int Id { get; set; }

    [Required, StringLength(2000)]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public int AdventureId { get; set; }
    public Adventure Adventure { get; set; } = null!;
}
