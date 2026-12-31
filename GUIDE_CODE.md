# GUIDE_CODE • Suivre une requête OUTSIDE

Les chemins partent de KarbalInass_MVC. Commencer par Program.cs. Le serveur associe l’URL à une action, identifie la personne, vérifie les autorisations puis exécute l’action. MVC associe les champs du formulaire aux paramètres. La vue Razor produit le HTML avec le layout partagé.

## Contrôleurs

| Fichier dans Controllers | Responsabilité |
|---|---|
| HomeController.cs | Afficher les trois publications récentes, les catégories et la présentation. |
| AccountController.cs | Créer un compte et son rôle dans une transaction, ouvrir ou fermer la session. |
| AdventuresController.cs | Filtrer les publications, contrôler les droits, gérer le CRUD et appeler Remix. |
| PlacesController.cs | Afficher les lieux et les aventures publiques associées. |
| StopsController.cs | Charger une Route appartenant au membre et gérer uniquement les étapes de cette route. |
| CommunityController.cs | Ajouter ou retirer likes et favoris, gérer les commentaires et la liste privée. |
| ProfileController.cs | Distinguer le profil public des données personnelles et modifier son propre profil. |
| AdminController.cs | Compter les lignes, gérer les rôles et le catalogue, fournir les liens de modération. |

## Entités et formulaires

Dans Entity, ApplicationUser représente le membre, Adventure la publication, Category son classement et Place une destination réutilisable. AdventureStop précise lieu, ordre et durée. Comment stocke un message public, Like une appréciation et Favorite un signet privé. AdventureRemix associe les identifiants de la source et de la copie.

Dans ViewModels, AccountForms.cs contient LoginForm et RegisterForm. RegisterForm ajoute nom, prénom et confirmation. AdventureForm exclut l’auteur et reçoit la couverture. StopForm contient le lieu, l’ordre, la durée et la description. ProfileForm exclut les rôles et l’adresse. CategoryForm et PlaceForm limitent les propriétés administrables. AboutViewModel fournit le nom et le texte de présentation.

Data/ApplicationDbContext.cs configure les relations. IdentitySetup.cs initialise les rôles et éventuellement un nouvel administrateur. DemoData.cs insère les exemples locaux. Services/PhotoUpload.cs contrôle extension, MIME, taille, début et fin du fichier puis crée un nom aléatoire. Ces contrôles ne constituent pas une analyse antivirus. Une couverture partagée avec un remix reste sur disque si l’original change.

## Dérouler le CRUD

1. **Create** en GET construit AdventureForm. Editor charge une SelectList. Views/Adventures/Create.cshtml réutilise _Fields.cshtml. Le formulaire multipart transporte le fichier et le jeton anti-CSRF.
2. **Create** en POST détermine UserId à partir du compte connecté. Save contrôle la catégorie et ModelState. Une erreur réaffiche les champs et les messages. Sinon Add marque la nouvelle aventure pour insertion et SaveChangesAsync récupère son identifiant.
3. **Read** passe par Index et Details. Index compose des filtres LINQ avant ToListAsync. Details charge les données liées avec Include et masque les brouillons des autres utilisateurs.
4. **Update** passe par Edit. Le GET remplit le formulaire. Le POST recharge la ligne et contrôle à nouveau les droits. Seuls les champs autorisés sont recopiés. EF suit les changements et émet UPDATE. La redirection évite un second envoi au rafraîchissement.
5. **Delete** en GET demande confirmation. DeleteConfirmed en POST recontrôle les droits, détache les remixes puis appelle Remove et SaveChangesAsync. L’URL de l’action reste Delete grâce à ActionName.

## Dérouler Adventure Remix

1. Views/Adventures/_Community.cshtml envoie un POST protégé. Le navigateur fournit uniquement l’identifiant de l’aventure.
2. AdventuresController.Remix reçoit AdventureRemixService par injection et transmet l’identité de la session.
3. Dans Services/AdventureRemixService.cs, CopyAsync recherche une source publiée avec ses étapes. AsNoTracking évite de suivre cette lecture comme une modification. Une source absente ou privée donne 404.
4. La méthode construit une nouvelle Adventure en Draft, attribuée au membre connecté. Elle copie le texte, la catégorie, le type, la destination, les durées et le chemin de l’image. Chaque étape devient un nouvel objet. Les lieux restent partagés.
5. Source contient un nouvel AdventureRemix avec OriginalAdventureId. EF remplit la clé de la copie. Une seule opération SaveChangesAsync englobe les insertions dans sa transaction implicite. En cas d’échec, aucune copie partielle ne demeure.
6. TempData explique la redirection vers Edit. Le membre modifie puis publie sa version. Les likes, commentaires et favoris commencent vides. Details affiche la provenance si l’original est encore public.

## Trois vérifications utiles

Un visiteur anonyme est redirigé vers la connexion pour créer. Un membre ordinaire obtient 403 sur /Admin. Un brouillon consulté par un tiers donne 404. Le filtre global AutoValidateAntiforgeryTokenAttribute vérifie les requêtes de modification même si un utilisateur contourne l’interface.
