using System.ComponentModel.DataAnnotations;
using KarbalInass_MVC.Entity;

namespace KarbalInass_MVC.ViewModels;

public class PlaceForm
{
    [Required, StringLength(150), Display(Name = "Nom")]
    public string Name { get; set; } = "";

    [Required, StringLength(100), Display(Name = "Ville")]
    public string City { get; set; } = "";

    [Required, StringLength(100), Display(Name = "Pays")]
    public string Country { get; set; } = "";

    [StringLength(1000), Display(Name = "Description")]
    public string? Description { get; set; }
}
