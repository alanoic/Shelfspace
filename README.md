# Shelfspace

A .NET 10 Aspire app with an ASP.NET Core API and a Vite + React frontend.

## Layout

```
src/
  Shelfspace.AppHost/   Aspire orchestrator
  Shelfspace.Server/    ASP.NET Core API
  Shelfspace.Web/       Vite + React frontend (TypeScript)
tests/
  Shelfspace.Server.Tests/  MSTest tests
docs/                   Decisions and design notes
.github/workflows/      CI (not set up yet)
Directory.Build.props   Shared .NET settings
Directory.Packages.props  Central NuGet package versions
```

## Running

```
aspire run
```

or start `Shelfspace.AppHost` from Visual Studio.

## Self-hosted deployment (Docker Compose)

The AppHost declares a Docker Compose environment, used only by publish/deploy. `aspire run` is unaffected.

```
aspire publish -o artifacts/compose   # writes docker-compose.yaml, .env, migration bundle
aspire deploy                         # builds images and runs docker compose up locally
```

The deployment has four services: `postgres`, `server-migrations` (an EF Core migration bundle that runs once), `server` (the API) and `web` (the Vite build served by YARP, which proxies `/api` to `server`). The site is on host port 8080 (`SHELFSPACE_HTTP_PORT`). The API is on 8081 (`SHELFSPACE_API_PORT`), with Scalar at `/scalar`; set `ApiReference__Enabled=false` on `server` to turn it off. To run the published files by hand, fill in `.env` (`POSTGRES_PASSWORD` and the `*_IMAGE` values) and run `docker compose up -d`. pgAdmin, pgweb and the Aspire dashboard are development-only and not deployed.

## Building and testing

```
dotnet build Shelfspace.slnx
dotnet test --solution Shelfspace.slnx
cd src/Shelfspace.Web && npm ci && npm run build
```

## Adding a NuGet package

Versions live in `Directory.Packages.props`. Add a `<PackageVersion>` there and reference the package without a `Version` in the project file.
