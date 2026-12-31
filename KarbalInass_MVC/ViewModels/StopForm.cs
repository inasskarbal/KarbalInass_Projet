using System.ComponentModel.DataAnnotations;
using KarbalInass_MVC.Entity;

namespace KarbalInass_MVC.ViewModels;

public class StopForm
{
    [Range(1,int.MaxValue), Display(Name = "Lieu")]
    public int PlaceId { get; set; }

    [Range(1,int.MaxValue), Display(Name = "Ordre")]
    public int StopOrder { get; set; }

    [Range(1,int.MaxValue), Display(Name = "Durée (minutes)")]
    public int? Duration { get; set; }

    [StringLength(1000), Display(Name = "Description")]
    public string? Description { get; set; }
}
