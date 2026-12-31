# OUTSIDE

**Discover. Share. Remix.** Une application académique pour découvrir le Maroc, publier un récit ou un itinéraire et en créer une variante personnelle.

## Lancer dans Visual Studio

1. Installer Visual Studio avec la charge « Développement web et ASP.NET », le SDK .NET 8 et SQL Server Express LocalDB. Vérifier `dotnet --list-sdks` et `sqllocaldb info`.
2. Ouvrir `KarbalInass_Solution.sln` puis choisir `KarbalInass_MVC` comme projet de démarrage.
3. Restaurer les packages NuGet. Dans Outils → Gestionnaire de package NuGet → Console du Gestionnaire de package, sélectionner KarbalInass_MVC et exécuter `Update-Database`. La migration initiale existe déjà.
4. Choisir le profil **http**, cliquer sur le triangle vert puis ouvrir [localhost:5217](http://localhost:5217/). Une seule instance doit occuper ce port.

Dans PowerShell à la racine du dépôt, une fois la migration appliquée :

```powershell
if (Test-Path ..\sdk8\dotnet.exe) { $env:Path = "$(Resolve-Path ..\sdk8);$env:Path" }
dotnet restore
dotnet build --no-restore
dotnet run --project KarbalInass_MVC --launch-profile http
```

Le profil local active Development et utilise l’authentification Windows sur `(localdb)\MSSQLLocalDB`, base `DB_KarbalInass`. Pour un autre serveur, définir `ConnectionStrings__DefaultConnection` dans l’environnement. Réserver la confiance dans le certificat local au développement.

## Premier administrateur

Arrêter le serveur. Dans **PowerShell**, depuis la racine du dépôt, exécuter ce bloc avec une **nouvelle** adresse. Choisir un mot de passe unique de 12 à 128 caractères avec majuscule, minuscule, chiffre et symbole. La saisie est masquée. Les valeurs sont limitées au processus et à ses enfants.

```powershell
$env:Admin__Email = Read-Host "Nouvelle adresse de l'administrateur"
$secret = Read-Host "Mot de passe" -AsSecureString
try {
    $env:Admin__Password = [System.Net.NetworkCredential]::new("", $secret).Password
    dotnet run --project KarbalInass_MVC --launch-profile http
} finally {
    Remove-Item Env:Admin__Password, Env:Admin__Email -ErrorAction SilentlyContinue
    $secret.Dispose()
}
```

Après le démarrage, se connecter sur [/Account/Login](http://localhost:5217/Account/Login) puis ouvrir [/Admin](http://localhost:5217/Admin). Arrêter avec Ctrl+C et relancer normalement. Identity conserve le compte. Un compte déjà inscrit ne sera jamais promu automatiquement. Les administrateurs peuvent ensuite attribuer ou retirer le rôle depuis le tableau de bord. Aucun mot de passe de démonstration.

## Repères

- [Périmètre et cas d’utilisation](PROJECT_SPEC.md)
- [Base et diagramme de classes](DATABASE.md)
- [Guide du code](GUIDE_CODE.md)
- [17 fiches de révision](REVISION_DOTNET.md)
- [Scénario de soutenance et tests](GUIDE_PRESENTATION.md)

ASP.NET Core MVC, C# 12, Razor Views, EF Core et Identity 8.0.34, SQL Server. CSS et JavaScript locaux. Bootstrap Reboot provient du modèle ASP.NET Core du SDK, [licence MIT](KarbalInass_MVC/wwwroot/lib/LICENSE). Les paysages sont des illustrations originales générées pour cette démonstration, sans service de génération dans l’application. Ils ne constituent pas des photographies documentaires.

Le dépôt public OUTSIDE contient les sources et la migration. Les fichiers de base, les secrets et les images utilisateur restent locaux. Les photos enregistrées sous wwwroot/uploads sont accessibles par URL, y compris si la publication est en brouillon. Utiliser des images non confidentielles. Ce projet est destiné à la démonstration locale.
