using System.ComponentModel.DataAnnotations;
using KarbalInass_MVC.Entity;

namespace KarbalInass_MVC.ViewModels;

public class AdventureForm
{
    [Required, StringLength(160), Display(Name = "Titre")]
    public string Title { get; set; } = "";

    [Required, StringLength(5000), Display(Name = "Récit")]
    public string Description { get; set; } = "";

    [Required, StringLength(150), Display(Name = "Destination")]
    public string Destination { get; set; } = "";

    [Range(1,int.MaxValue), Display(Name = "Catégorie")]
    public int CategoryId { get; set; }

    [Display(Name = "Format")]
    public AdventureType AdventureType { get; set; }

    [Display(Name = "État")]
    public AdventureStatus Status { get; set; }

    [Range(1,int.MaxValue), Display(Name = "Durée (minutes)")]
    public int? Duration { get; set; }

    [StringLength(50), Display(Name = "Difficulté")]
    public string? Difficulty { get; set; }

    [Display(Name = "Couverture")]
    public IFormFile? Cover { get; set; }
}
