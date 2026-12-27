using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace KarbalInass_MVC.Entity;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string LastName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Biography { get; set; }

    [StringLength(500)]
    public string? ProfilePicture { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Adventure> Adventures { get; set; } = new List<Adventure>();

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public ICollection<Like> Likes { get; set; } = new List<Like>();

    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}
