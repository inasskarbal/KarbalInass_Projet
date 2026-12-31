# DB_KarbalInass

SQL Server LocalDB, EF Core Code First. La migration `20261227155138_InitialCreate` suffit. Le schéma des neuf entités n’a pas changé. Les données de démonstration sont des lignes ajoutées au démarrage en Development.

## Diagramme de classes simplifié

```mermaid
classDiagram
    IdentityUser <|-- ApplicationUser
    ApplicationUser "1" --> "*" Adventure : écrit
    Category "1" --> "*" Adventure : classe
    Adventure "1" --> "*" AdventureStop : ordonne
    Place "1" --> "*" AdventureStop : localise
    ApplicationUser "1" --> "*" Comment
    Adventure "1" --> "*" Comment
    ApplicationUser "1" --> "*" Like
    Adventure "1" --> "*" Like
    ApplicationUser "1" --> "*" Favorite
    Adventure "1" --> "*" Favorite
    Adventure "1" --> "*" AdventureRemix : originale
    Adventure "1" --> "0..1" AdventureRemix : copie
    class Adventure {
        int Id
        string Title
        string UserId
        int CategoryId
        AdventureType AdventureType
        AdventureStatus Status
    }
    class AdventureStop {
        int AdventureId
        int PlaceId
        int StopOrder
    }
    class AdventureRemix {
        int OriginalAdventureId
        int RemixAdventureId
    }
```

## Lecture du schéma

- ApplicationUser étend AspNetUsers avec prénom, nom, photo et biographie. Identity ajoute AspNetRoles, AspNetUserRoles, AspNetRoleClaims, AspNetUserClaims, AspNetUserTokens et AspNetUserLogins. Les identifiants utilisateur sont des chaînes.
- Adventures, Categories, Places, AdventureStops, Likes, Comments, Favorites et AdventureRemixes ont des clés entières. Avec les sept tables Identity et __EFMigrationsHistory, cela fait seize tables.
- Les couples utilisateur/aventure sont uniques pour Likes et Favorites. Le couple aventure/ordre est unique pour les étapes. Un remix a une seule source et ne peut pas être sa propre source.
- Une catégorie ou un lieu référencé reste protégé. La suppression d’une aventure retire les étapes et interactions associées. Le contrôleur enlève les liens de provenance sortants afin de préserver les copies. Les restrictions évitent les chemins de suppression multiples.
- Durées en minutes et dates en UTC. La colonne CoverImage contient une URL locale. Le fichier ne fait pas partie de SQL Server.

## Vérification dans l’Explorateur d’objets SQL Server

```sql
USE DB_KarbalInass;
SELECT MigrationId, ProductVersion FROM __EFMigrationsHistory;
SELECT Name FROM AspNetRoles;
SELECT a.Title, a.Status, c.Name, u.FirstName
FROM Adventures a JOIN Categories c ON c.Id=a.CategoryId
JOIN AspNetUsers u ON u.Id=a.UserId;
SELECT AdventureId, StopOrder, PlaceId FROM AdventureStops ORDER BY AdventureId, StopOrder;
SELECT OriginalAdventureId, RemixAdventureId FROM AdventureRemixes;
SELECT name, delete_referential_action_desc FROM sys.foreign_keys;
```

Au premier lancement local, DemoData complète les catégories et lieux existants, crée deux auteurs sans mot de passe, sept aventures dont deux remixes et huit étapes. Le marqueur demo-salma évite de recréer les exemples au redémarrage. Les comptes et contenus réels s’ajoutent à ces totaux. Sauvegarder séparément la base et wwwroot/uploads avant un changement de machine.
