# OUTSIDE • Périmètre réalisé

L’application MVC rend ses pages sur le serveur. La découverte est publique. L’inscription donne le rôle User. Un administrateur peut modérer les contenus publics et gérer les référentiels.

## Diagramme des cas d’utilisation

```mermaid
flowchart LR
  V[Visiteur] --> lire([Explorer et filtrer les publications])
  V --> lieux([Voir les lieux et profils publics])
  V --> compte([Créer un compte et se connecter])
  U[Membre] --> lire
  U --> lieux
  U --> publier([Gérer ses récits et itinéraires])
  U --> etapes([Ordonner les étapes])
  U --> partager([Aimer, commenter et enregistrer])
  U --> copier([Remixer en brouillon privé])
  U --> profil([Gérer son profil et ses favoris])
  A[Administrateur] --> moderation([Modérer publications et commentaires])
  A --> catalogue([Gérer lieux et catégories])
  A --> droits([Consulter les statistiques et gérer les rôles])
```

## Règles à démontrer

- Un récit Story décrit un vécu. Une Route accepte des étapes. Un brouillon Draft appartient uniquement à son auteur. Published rend l’aventure consultable.
- La recherche porte sur titre, description et destination. Catégorie, destination, type et tri se combinent. La popularité dépend des likes.
- Un lieu regroupe les aventures publiées qui passent par lui ou dont la destination correspond à son nom ou à sa ville.
- Un membre peut retirer son commentaire ou son like. Ses favoris et son adresse restent absents du profil public.
- Remix produit une copie indépendante. L’attribution pointe vers la source tant que celle-ci demeure publiée. Les interactions ne sont pas copiées.
- L’administration modère les contenus publics. Les statistiques globales incluent les brouillons sans en exposer le contenu.

Le parcours de révision couvre l’initialisation, les données, Identity, les vues, le CRUD, les étapes, LINQ, les interactions, Remix, les profils, l’administration et les tests. Aucune API séparée, cartographie, messagerie ou réservation.
