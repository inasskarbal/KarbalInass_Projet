# Réviser .NET avec OUTSIDE

Les chemins partent de KarbalInass_MVC. Les exemples suivent les thèmes du cours fourni, notamment MVC, formulaires, EF Code First, LINQ, injection et sécurité. Les fichiers .cshtml sont des vues MVC.

## 1. ASP.NET Core et MVC

ASP.NET Core traite des requêtes web. MVC sépare données, rendu HTML et décisions du contrôleur.

**Exemple** dans [Program.cs](KarbalInass_MVC/Program.cs)

`builder.Services.AddControllersWithViews`

Cette inscription active les contrôleurs et les vues Razor.

**Examen — Qui répond à une requête ?** Une action du contrôleur renvoie un résultat, par exemple une vue.

## 2. Controllers, actions et routage

Le routage associe une URL à une méthode publique du contrôleur.

**Exemple** dans [Program.cs](KarbalInass_MVC/Program.cs)

`pattern: "{controller=Home}/{action=Index}/{id?}"`

Sans segments, le serveur appelle HomeController.Index. Le point d’interrogation rend id facultatif.

**Examen — Que signifie /Places/Details/3 ?** PlacesController, action Details, identifiant 3. View affiche, RedirectToAction redirige et NotFound renvoie 404.

## 3. Razor et vues

Razor mélange HTML et expressions C# précédées de @.

**Exemple** dans [Views/Shared/_Layout.cshtml](KarbalInass_MVC/Views/Shared/_Layout.cshtml)

`@RenderBody()`

Le layout place la vue ici. ViewData["Title"] et ViewBag.Title partagent les données de la requête.

**Examen — Comment transmettre un message après redirection ?** TempData["Message"] reste disponible jusqu’à sa lecture. Peek lit sans consommer, Keep prolonge la conservation.

## 4. Models, entités et ViewModels

Une entité représente une donnée persistante. Un ViewModel contient les données utiles à une vue ou à un formulaire.

**Exemple** dans [ViewModels/AdventureForm.cs](KarbalInass_MVC/ViewModels/AdventureForm.cs)

`public IFormFile? Cover { get; set; }`

Le formulaire reçoit un fichier. Adventure.CoverImage garde uniquement un chemin.

**Examen — Pourquoi exclure UserId du formulaire ?** Le serveur détermine l’auteur grâce à la session authentifiée.

## 5. Entity Framework Core

Un ORM traduit les requêtes sur les objets en commandes SQL.

**Exemple** dans [Controllers/AdventuresController.cs](KarbalInass_MVC/Controllers/AdventuresController.cs)

`db.Adventures.Include(a => a.User)`

Include charge l’auteur avec l’aventure. ThenInclude continue sur une relation liée.

**Examen — Quand une modification est-elle écrite ?** Lors de SaveChangesAsync pour les entités suivies.

## 6. DbContext et DbSet

Le contexte suit les modifications. Un DbSet donne accès aux entités d’un type.

**Exemple** dans [Data/ApplicationDbContext.cs](KarbalInass_MVC/Data/ApplicationDbContext.cs)

`public DbSet<Place> Places => Set<Place>();`

ApplicationDbContext hérite de IdentityDbContext<ApplicationUser> qui expose déjà Users.

**Examen — Pourquoi base.OnModelCreating(builder) ?** Pour conserver les relations et clés Identity.

## 7. Code First et migrations

Le modèle C# définit le schéma. Une migration décrit ses changements.

**Exemple** dans [Migrations/20261227155138_InitialCreate.cs](KarbalInass_MVC/Migrations/20261227155138_InitialCreate.cs)

`migrationBuilder.CreateTable(`

Add-Migration InitialCreate a généré le code. Update-Database applique seulement les migrations en attente.

**Examen — Où voir les migrations appliquées ?** Dans __EFMigrationsHistory. Database First partirait d’une base existante.

## 8. LINQ et expressions lambda

LINQ compose des requêtes. Une lambda représente ici une condition de sélection.

**Exemple** dans [Controllers/AdventuresController.cs](KarbalInass_MVC/Controllers/AdventuresController.cs)

`.Where(a => a.Status == AdventureStatus.Published)`

a représente une aventure. OrderByDescending trie et ToListAsync exécute la requête.

**Examen — Différence entre Where et Select ?** Where filtre des lignes. Select choisit les valeurs à retourner. Count compte les éléments.

## 9. CRUD

Create, Read, Update et Delete désignent les quatre opérations de gestion des données.

**Exemple** dans [Controllers/AdventuresController.cs](KarbalInass_MVC/Controllers/AdventuresController.cs)

`db.Adventures.Add(a);`

Create prépare une nouvelle ligne, Details lit, Edit change les propriétés et DeleteConfirmed appelle Remove.

**Examen — Pourquoi séparer GET et POST ?** GET affiche le formulaire, POST applique la modification après contrôle.

## 10. Relations entre entités

Une clé étrangère lie une ligne à une autre table.

**Exemple** dans [Data/ApplicationDbContext.cs](KarbalInass_MVC/Data/ApplicationDbContext.cs)

`adventure.HasOne(a => a.Category).WithMany(c => c.Adventures)`

Une catégorie regroupe plusieurs aventures. AdventureStop porte la relation N:N entre aventures et lieux avec un ordre.

**Examen — Où trouve-t-on un lien 1:1 facultatif ?** Une aventure dérivée possède au plus une fiche Source. Une originale peut avoir plusieurs remixes.

## 11. Data Annotations

Les attributs décrivent les contraintes des propriétés.

**Exemple** dans [Entity/Adventure.cs](KarbalInass_MVC/Entity/Adventure.cs)

`[Required, StringLength(160)]`

Le titre est obligatoire et limité à 160 caractères. Range borne une valeur, Compare vérifie la confirmation du mot de passe.

**Examen — La validation HTML suffit-elle ?** Non. Le serveur contrôle ModelState.IsValid. Un index unique protège aussi la base contre les doublons.

## 12. Model Binding

MVC associe les valeurs HTTP aux paramètres et propriétés portant le même nom.

**Exemple** dans [Controllers/AccountController.cs](KarbalInass_MVC/Controllers/AccountController.cs)

`Register(RegisterForm form)`

Les champs asp-for produisent les noms attendus. Les erreurs de conversion et de validation alimentent ModelState.

**Examen — Peut-on ajouter un champ Admin pour obtenir un rôle ?** Non. RegisterForm ne reçoit pas de rôle et le serveur impose User.

## 13. Injection de dépendances

Le conteneur crée les objets et les fournit aux classes qui les utilisent.

**Exemple** dans [Program.cs](KarbalInass_MVC/Program.cs)

`builder.Services.AddDbContext<ApplicationDbContext>`

Le contrôleur reçoit le contexte par son constructeur. Le contexte est partagé dans la requête.

**Examen — Quelles durées de vie retenir ?** Transient par résolution, Scoped par requête web et Singleton pour la durée de l’application.

## 14. Services

Un service isole une opération métier qui mérite une méthode distincte.

**Exemple** dans [Controllers/AdventuresController.cs](KarbalInass_MVC/Controllers/AdventuresController.cs)

`[FromServices] AdventureRemixService service`

Le conteneur injecte le service enregistré avec AddScoped dans l’action Remix.

**Examen — Pourquoi ne pas copier les objets suivis ?** La copie reçoit de nouveaux identifiants pour que ses changements restent indépendants.

## 15. Authentification et autorisation

L’authentification identifie la personne. L’autorisation contrôle ses droits.

**Exemple** dans [Controllers/AdminController.cs](KarbalInass_MVC/Controllers/AdminController.cs)

`[Authorize(Roles = "Admin")]`

Le rôle protège le contrôleur entier. Dans Program.cs, UseAuthentication précède UseAuthorization.

**Examen — Masquer le lien Administration suffit-il ?** Non. Il faut aussi protéger les actions côté serveur. Un membre ordinaire reçoit 403.

## 16. ASP.NET Core Identity

Identity gère les comptes, les mots de passe hachés, les cookies et les rôles.

**Exemple** dans [Controllers/AccountController.cs](KarbalInass_MVC/Controllers/AccountController.cs)

`await users.CreateAsync(user, form.Password)`

UserManager crée le compte. SignInManager ouvre ou ferme la session.

**Examen — Le formulaire de connexion compare-t-il lui-même les mots de passe ?** Non, PasswordSignInAsync effectue la vérification via Identity.

## 17. Async et Await

Une méthode async peut suspendre son exécution en attendant une opération sans bloquer le thread.

**Exemple** dans [Controllers/AdminController.cs](KarbalInass_MVC/Controllers/AdminController.cs)

`await db.Users.CountAsync()`

Le serveur attend le résultat SQL puis remplit le tableau de bord.

**Examen — Que représente Task<IActionResult> ?** Une opération qui produira un résultat MVC. Ne pas lancer deux requêtes simultanées sur le même DbContext.
