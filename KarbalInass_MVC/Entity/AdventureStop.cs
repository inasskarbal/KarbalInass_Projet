using System.ComponentModel.DataAnnotations;

namespace KarbalInass_MVC.Entity;

public class AdventureStop
{
    public int Id { get; set; }

    public int AdventureId { get; set; }
    public Adventure Adventure { get; set; } = null!;

    public int PlaceId { get; set; }
    public Place Place { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int StopOrder { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    // Durée en minutes
    [Range(1, int.MaxValue)]
    public int? Duration { get; set; }
}
