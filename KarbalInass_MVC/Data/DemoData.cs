namespace KarbalInass_MVC.Data;

public static class DemoData
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        // Le compte témoin sert aussi de marqueur pour ne pas recréer les exemples supprimés.
        if (await db.Users.AnyAsync(u => u.Id == "demo-salma")) return;
        await using var transaction = await db.Database.BeginTransactionAsync();
        var categories = await db.Categories.ToListAsync();
        foreach (string name in new[] { "Hiking", "Camping", "Road Trip", "Nature", "Exploration" })
            if (!categories.Any(c => c.Name == name))
                db.Categories.Add(new Category { Name = name });

        var places = await db.Places.ToListAsync();
        string[] destinations = { "Chefchaouen", "Akchour", "Toubkal", "Ifrane", "Merzouga", "Essaouira", "Tanger" };
        for (int i = 0; i < destinations.Length; i++)
        {
            string name = destinations[i];
            var place = places.FirstOrDefault(p => p.Name == name);
            if (place == null)
            {
                place = new Place { Name = name, City = name == "Toubkal" ? "Imlil" : name, Country = "Maroc" };
                db.Places.Add(place);
            }
            place.Image ??= $"/images/place{i}.jpg";
        }
        foreach (var p in places)
            p.Image ??= p.Name switch
            {
                "Mont Toubkal" => "/images/place2.jpg",
                "Plage de Taghazout" => "/images/place7.jpg",
                "Erg Chebbi" => "/images/place4.jpg",
                _ => null
            };

        var salma = new ApplicationUser { Id = "demo-salma", FirstName = "Salma", LastName = "Amrani", Biography = "Profil de démonstration • Carnets du Rif." };
        var sami = new ApplicationUser { Id = "demo-sami", FirstName = "Sami", LastName = "Bennani", Biography = "Profil de démonstration • Montagne et bivouac." };
        db.Users.AddRange(salma, sami);
        await db.SaveChangesAsync();
        categories = await db.Categories.ToListAsync();
        places = await db.Places.ToListAsync();

        Adventure Example(string title, string text, int photo, string category, ApplicationUser author, int days)
        {
            var item = new Adventure
            {
                Title = title, Description = text, Destination = destinations[photo],
                Category = categories.First(c => c.Name == category), User = author,
                Status = AdventureStatus.Published, CreatedAt = DateTime.UtcNow.AddDays(-days),
                CoverImage = $"/images/place{photo}.jpg"
            };
            db.Adventures.Add(item);
            return item;
        }

        void Route(Adventure item, params string[] names)
        {
            item.AdventureType = AdventureType.Route;
            int order = 1;
            foreach (var name in names)
                item.AdventureStops.Add(new AdventureStop { StopOrder = order++, Place = places.First(p => p.Name == name) });
        }

        var rif = Example("Du bleu de la médina aux cascades", "À Chefchaouen, les ruelles se vident au lever du jour. Après le marché, nous avons rejoint Akchour pour marcher au bord de l’eau.", 0, "Exploration", salma, 6);
        Route(rif, "Chefchaouen", "Akchour");
        var north = Example("Le Rif depuis Tanger", "J’ai ajouté une halte à Tanger avant de suivre les pas de Salma. Le détour par la côte mérite une journée entière.", 6, "Road Trip", sami, 5);
        Route(north, "Tanger", "Chefchaouen", "Akchour");
        north.Source = new AdventureRemix { OriginalAdventure = rif };
        Example("Le vent des remparts", "Nous avons suivi les mouettes depuis le vieux port jusqu’aux remparts. Les barques bleues disparaissaient dans la brume.", 5, "Exploration", salma, 4);
        Example("Sous les cèdres d’Ifrane", "Au premier virage, la route disparaît derrière les cèdres. Nous avons passé la matinée à dessiner les silhouettes des arbres.", 3, "Nature", sami, 3);
        Example("Une nuit à Merzouga", "Le sable est passé de l’ocre au violet en quelques minutes. Après le thé, nous avons éteint les lampes pour regarder les étoiles.", 4, "Camping", salma, 2);
        var water = Example("Les eaux claires d’Akchour", "Nous avons quitté la médina tôt pour rejoindre la vallée. Le chemin longe la rivière jusqu’à une petite cascade entourée de lauriers.", 1, "Nature", salma, 1);
        Route(water, "Chefchaouen", "Akchour");
        water.Source = new AdventureRemix { OriginalAdventure = rif };
        var atlas = Example("Sur les hauteurs du Toubkal", "Depuis Imlil, notre guide nous a accompagnés jusqu’au refuge. Le lendemain, la première lumière a révélé les crêtes enneigées du Haut Atlas.", 2, "Hiking", sami, 0);
        Route(atlas, "Toubkal");
        atlas.Difficulty = "Difficile";
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
