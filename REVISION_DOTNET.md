# OUTSIDE • Révision .NET

## 1. .NET et ASP.NET Core
.NET exécute le code C# et fournit des bibliothèques. ASP.NET Core fournit les outils web.
Le projet cible `<TargetFramework>net8.0</TargetFramework>`. Dans Program.cs, `WebApplication.CreateBuilder(args)` prépare la configuration et les services.

**Que fait app.Run() ?** Il démarre le serveur qui attend les requêtes HTTP.

## 2. Architecture MVC
Le modèle représente les données, la vue produit le HTML et le contrôleur traite la requête.
Dans HomeController, `return View(model);` transmet AboutViewModel à About.cshtml.

**Où écrire le HTML ?** Dans une vue pour séparer affichage et traitement.

## 3. Controllers, actions et routage
HomeController hérite de Controller. Une action est une méthode publique accessible par routage.
`public IActionResult Index() => View();` renvoie la vue du même nom. IActionResult représente un résultat, par exemple une vue ou une redirection.
Avec `{controller=Home}/{action=Index}/{id?}`, / appelle Index et id est facultatif.

**Qui traite /Home/About ?** La méthode About de HomeController.

## 4. Razor, vues et layout
Razor mélange HTML et C# grâce à @. Dans About.cshtml, `@Model.Name` affiche OUTSIDE.
Le layout commun insère la vue avec `@RenderBody()`. Index utilise `ViewData["Title"]` et About utilise `ViewBag.Title`. Les deux accèdent au même dictionnaire pendant la requête.

**Où choisit-on le layout ?** Dans Views/_ViewStart.cshtml.

## 5. Models, Entities et ViewModels
Un modèle représente des données. Une entité a une identité persistante. Un ViewModel regroupe les données utiles à une vue.
Adventure possède une clé Id. `public record AboutViewModel(string Name, string Description);` ne transporte que deux valeurs.

**AboutViewModel crée-t-il une table ?** Non, il ne fait pas partie du modèle EF.

## 6. EF Core, DbContext, DbSet et injection
EF Core associe objets et tables. DbContext suit les entités et coordonne les échanges avec la base.
`public DbSet<Adventure> Adventures => Set<Adventure>();` expose les aventures.
`builder.Services.AddDbContext<ApplicationDbContext>(...)` enregistre le contexte. Le conteneur fournit ses options au constructeur.

**Pourquoi appeler base.OnModelCreating(builder) ?** Pour conserver la configuration des tables Identity.

## 7. Code First, migrations et SQL Server
Code First décrit le schéma en C#. Une migration traduit ses changements en opérations sur la base.
Dans la console NuGet, projet KarbalInass_MVC, `Add-Migration InitialCreate` génère la migration et `Update-Database` applique les migrations en attente.
Ces étapes sont déjà réalisées sur DB_KarbalInass. Ne pas régénérer InitialCreate.

**Comment vérifier la migration ?** Exécuter `SELECT * FROM __EFMigrationsHistory` dans SQL Server.

## 8. Relations
Une clé étrangère référence une clé de la table liée.

- 1 à 1 facultative. `WithOne(a => a.Source)` limite une aventure dérivée à une seule fiche de provenance.
- 1 à N. `WithMany(c => c.Adventures)` permet plusieurs aventures dans une catégorie.
- N à N. AdventureStop relie AdventureId à PlaceId et ajoute StopOrder. Un lieu peut figurer dans plusieurs aventures.

**Pourquoi Restrict sur la catégorie ?** Pour empêcher la suppression d'une catégorie encore utilisée.

## 9. Data Annotations et Fluent API
Les annotations placent des règles sur les propriétés. La Fluent API configure le modèle dans OnModelCreating.
`[Required, StringLength(160)]` impose un titre de 160 caractères maximum.
`builder.Entity<Like>().HasIndex(l => new { l.UserId, l.AdventureId }).IsUnique();` protège le couple en base.

**Peut-on aimer deux aventures ?** Oui. Seul le doublon du même couple utilisateur et aventure est interdit.
