# OUTSIDE

Discover. Share. Remix.

OUTSIDE is an academic community platform for outdoor explorers. Its goals are to help people discover adventures, share stories and itineraries, and adapt routes to their interests.

## Status

The home and presentation pages, nine entities and InitialCreate migration are ready. See [revision notes](REVISION_DOTNET.md) and [scope](PROJECT_SPEC.md). On a new machine open KarbalInass_Solution.sln and run Update-Database in the NuGet console with KarbalInass_MVC selected. The migration seeds three categories and three places.

## Stack and prerequisites

The application uses ASP.NET Core MVC on .NET 8, C#, Razor Views, HTML5, CSS3, JavaScript, EF Core 8 and Microsoft SQL Server. Install Git and the .NET 8 SDK. Package restore needs NuGet access. For database work install SQL Server Express LocalDB on Windows or configure another SQL Server instance.

## Install and run

From the repository root in PowerShell, use the workspace SDK if present.

```powershell
if (Test-Path ..\sdk8\dotnet.exe) { $env:Path = "$(Resolve-Path ..\sdk8);$env:Path" }
dotnet restore
dotnet build --no-restore
dotnet run --project KarbalInass_MVC --no-build --launch-profile http
```

Open http://localhost:5217/ or http://localhost:5217/Home/Index and check the slogan. Press Ctrl+C to stop.

## Configuration

The http profile selects Development. Its default connection uses Windows authentication on (localdb)\MSSQLLocalDB and targets DB_KarbalInass. The local certificate trust setting is for development only. To override the connection use the ConnectionStrings__DefaultConnection environment variable or the ConnectionStrings:DefaultConnection key in .NET User Secrets for KarbalInass_MVC. Keep credentials out of tracked settings files.

