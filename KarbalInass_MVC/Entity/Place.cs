using System.ComponentModel.DataAnnotations;

namespace KarbalInass_MVC.Entity;

public class Place
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Country { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(500)]
    public string? Image { get; set; }

    public ICollection<AdventureStop> AdventureStops { get; set; } = new List<AdventureStop>();
}
