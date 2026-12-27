using KarbalInass_MVC.Entity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KarbalInass_MVC.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    // Users est déjà fourni par IdentityDbContext.
    public DbSet<Adventure> Adventures => Set<Adventure>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Place> Places => Set<Place>();
    public DbSet<AdventureStop> AdventureStops => Set<AdventureStop>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Like> Likes => Set<Like>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<AdventureRemix> AdventureRemixes => Set<AdventureRemix>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        var adventure = builder.Entity<Adventure>();
        adventure.Property(a => a.AdventureType).HasConversion<string>().HasMaxLength(10);
        adventure.Property(a => a.Status).HasConversion<string>().HasMaxLength(10);
        adventure.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Adventure_Type", "[AdventureType] IN ('Story', 'Route')");
            t.HasCheckConstraint("CK_Adventure_Status", "[Status] IN ('Draft', 'Published')");
        });

        // Une suppression d'utilisateur ne doit pas effacer toutes ses aventures.
        adventure.HasOne(a => a.User).WithMany(u => u.Adventures)
            .HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
        adventure.HasOne(a => a.Category).WithMany(c => c.Adventures)
            .HasForeignKey(a => a.CategoryId).OnDelete(DeleteBehavior.Restrict);

        var stop = builder.Entity<AdventureStop>();
        stop.HasOne(s => s.Place).WithMany(p => p.AdventureStops)
            .HasForeignKey(s => s.PlaceId).OnDelete(DeleteBehavior.Restrict);
        stop.HasIndex(s => new { s.AdventureId, s.StopOrder }).IsUnique();

        builder.Entity<Like>().HasIndex(l => new { l.UserId, l.AdventureId }).IsUnique();
        builder.Entity<Favorite>().HasIndex(f => new { f.UserId, f.AdventureId }).IsUnique();

        var remix = builder.Entity<AdventureRemix>();
        remix.HasOne(r => r.OriginalAdventure).WithMany(a => a.Remixes)
            .HasForeignKey(r => r.OriginalAdventureId).OnDelete(DeleteBehavior.Restrict);
        remix.HasOne(r => r.RemixAdventure).WithOne(a => a.Source)
            .HasForeignKey<AdventureRemix>(r => r.RemixAdventureId).OnDelete(DeleteBehavior.Cascade);
        remix.ToTable(t => t.HasCheckConstraint("CK_Remix_Different", "[OriginalAdventureId] <> [RemixAdventureId]"));

        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Randonnée" },
            new Category { Id = 2, Name = "Surf" },
            new Category { Id = 3, Name = "Camping" });

        builder.Entity<Place>().HasData(
            new Place { Id = 1, Name = "Mont Toubkal", City = "Imlil", Country = "Maroc" },
            new Place { Id = 2, Name = "Plage de Taghazout", City = "Taghazout", Country = "Maroc" },
            new Place { Id = 3, Name = "Erg Chebbi", City = "Merzouga", Country = "Maroc" });
    }
}
