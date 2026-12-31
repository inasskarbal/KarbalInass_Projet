# Présenter OUTSIDE en cinq minutes

## Avant de commencer

Lancer la base locale et le profil http comme indiqué dans README. Préparer un compte membre et, pour la modération, un administrateur distinct. Garder un deuxième navigateur en navigation privée pour montrer la différence entre visiteur et membre. Utiliser une petite photo JPEG ou PNG non confidentielle.

## Démonstration orale

**0 à 1 minute — Accueil.** « J’ai choisi de faire découvrir le Maroc à travers des expériences personnelles. Un récit raconte un voyage. Un itinéraire présente les étapes dans un ordre précis. » Montrer les trois cartes, chercher Akchour puis réinitialiser les filtres.

**1 à 2 minutes — MVC.** « Quand je choisis un lieu, la route appelle PlacesController.Details. Le contrôleur interroge SQL Server avec EF Core et transmet les résultats à une vue Razor. Le layout garde la même navigation partout. » Montrer Program.cs puis Views/Places/Details.cshtml.

**2 à 3 minutes — CRUD.** Se connecter et créer une Route en Draft. Laisser d’abord le titre vide pour montrer la validation. Enregistrer, ajouter deux étapes à des rangs différents, modifier une durée. Montrer le profil privé puis passer à Published. Vérifier l’affichage dans l’autre navigateur.

**3 à 4 minutes — Remix.** « Je peux reprendre une idée sans modifier l’original. » Remixer une route de démonstration, changer le titre et une étape puis publier. Ouvrir le lien de provenance, comparer les titres et montrer les deux identifiants dans AdventureRemixes. Montrer les favoris et les commentaires.

**4 à 5 minutes — Sécurité.** « Identity vérifie qui je suis. Authorize et le contrôle de propriété déterminent ce que je peux faire. » Essayer /Admin comme membre puis se connecter comme administrateur. Montrer les statistiques, créer une catégorie temporaire et la supprimer. Conclure avec le service Remix et sa transaction.

## Questions du professeur

- **Pourquoi un ViewModel ?** Je choisis les champs acceptés. Le formulaire ne décide jamais du propriétaire.
- **Comment empêcher deux likes ?** L’action bascule l’état et l’index unique protège le couple utilisateur et aventure.
- **Pourquoi un service dédié ?** La copie implique plusieurs objets liés. La regrouper rend le contrôleur plus court et la règle plus facile à tester.
- **Où sont les images ?** Dans wwwroot/uploads pour les fichiers envoyés. La base stocke le chemin.
- **Que reste-t-il à sécuriser pour un hébergement réel ?** Prévoir stockage privé des médias sensibles, contrôle approfondi des fichiers, sauvegardes et configuration HTTPS adaptée.

## Tests à refaire avant la soutenance

| Manipulation | Résultat attendu |
|---|---|
| Tenter un ordre déjà pris | Message d’erreur et aucune nouvelle étape |
| Ouvrir un brouillon avec un autre compte | 404 |
| Modifier une publication d’un autre membre | 403 |
| Ajouter puis retirer un favori | Liste personnelle mise à jour |
| Remixer puis modifier la copie | Source inchangée, aucun commentaire copié |
| Supprimer un lieu référencé | Refus et conservation des étapes |
| Relancer l’application | Aucun doublon dans la démonstration |

Consulter [les fiches](REVISION_DOTNET.md) pour le vocabulaire et [le guide du code](GUIDE_CODE.md) pour les méthodes.
