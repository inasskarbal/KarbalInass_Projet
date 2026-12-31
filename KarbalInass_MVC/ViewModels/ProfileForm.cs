using System.ComponentModel.DataAnnotations;
using KarbalInass_MVC.Entity;

namespace KarbalInass_MVC.ViewModels;

public class ProfileForm
{
    [Required, StringLength(80), Display(Name = "Prénom")]
    public string FirstName { get; set; } = "";

    [Required, StringLength(80), Display(Name = "Nom")]
    public string LastName { get; set; } = "";

    [StringLength(1000), Display(Name = "Biographie")]
    public string? Biography { get; set; }

    [Display(Name = "Photo")]
    public IFormFile? Photo { get; set; }
}
