using System.ComponentModel.DataAnnotations;
using KarbalInass_MVC.Entity;

namespace KarbalInass_MVC.ViewModels;

public class CategoryForm
{
    [Required, StringLength(100), Display(Name = "Nom")]
    public string Name { get; set; } = "";

    [StringLength(500), Display(Name = "Description")]
    public string? Description { get; set; }
}
