<p align="center">
	<img src="src/Shelfspace.Web/public/favicon.svg" alt="Shelfspace logo" width="96" height="96">
</p>

<h1 align="center">Shelfspace</h1>

<p align="center">
	A self-hosted inventory for the media you own: books, films, series and, soon, games.
</p>

<p align="center">
	<a href="https://github.com/alanoic/Shelfspace/actions/workflows/ci.yml"><img alt="CI" src="https://github.com/alanoic/Shelfspace/actions/workflows/ci.yml/badge.svg"></a>
	<a href="https://github.com/alanoic/Shelfspace/releases/latest"><img alt="Release" src="https://img.shields.io/github/v/release/alanoic/Shelfspace?sort=semver"></a>
	<a href="LICENSE.txt"><img alt="License: AGPL-3.0" src="https://img.shields.io/badge/license-AGPL--3.0-blue.svg"></a>
	<img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white">
	<img alt="Aspire 17" src="https://img.shields.io/badge/Aspire-17-512BD4?logo=dotnet&logoColor=white">
	<img alt="PostgreSQL" src="https://img.shields.io/badge/PostgreSQL-4169E1?logo=postgresql&logoColor=white">
	<img alt="React 19" src="https://img.shields.io/badge/React-19-61DAFB?logo=react&logoColor=black">
	<img alt="TypeScript" src="https://img.shields.io/badge/TypeScript-5.9-3178C6?logo=typescript&logoColor=white">
	<img alt="Vite 8" src="https://img.shields.io/badge/Vite-8-646CFF?logo=vite&logoColor=white">
	<img alt="Mantine" src="https://img.shields.io/badge/Mantine-9-339AF0?logo=mantine&logoColor=white">
	<img alt="Docker Compose" src="https://img.shields.io/badge/deploy-Docker%20Compose-2496ED?logo=docker&logoColor=white">
</p>

<p align="center">
	<a href="#features">Features</a> ·
	<a href="#getting-started">Getting started</a> ·
	<a href="#self-hosted-deployment">Deployment</a> ·
	<a href="#development">Development</a> ·
	<a href="#releasing">Releasing</a> ·
	<a href="#contributing">Contributing</a>
</p>

---

## Features

- **Your shelf, in one place.** Add books, films and series to your shelf, with a status (not started, in progress, finished, on hold, abandoned), format, rating and private notes.
- **Look things up instead of typing them in.** Books come from Google Books or Open Library, films and series from OMDb. An offline fake source is built in for development and tests.
- **Public profiles.** Pick a username, add a display name, avatar and links, and share your shelf. Private notes are never shown to others.
- **Find people.** Search for other users and open their profiles.
- **Runs on your own hardware.** One `aspire deploy` gives you a Docker Compose stack with PostgreSQL, the API and the web app.

Games are next on the list. See [Releases](https://github.com/alanoic/Shelfspace/releases) for what has changed.

## Tech stack

| Part | Built with |
|---|---|
| API (`Shelfspace.Server`) | ASP.NET Core on .NET 10, ASP.NET Core Identity, EF Core with PostgreSQL, OpenAPI + Scalar |
| Web app (`Shelfspace.Web`) | React 19, TypeScript, Vite, Mantine, React Router, TanStack Query, a client typed from the OpenAPI document |
| Orchestration (`Shelfspace.AppHost`) | .NET Aspire 17, publishing to Docker Compose |
| Tests (`Shelfspace.Server.Tests`) | MSTest 4 on Microsoft.Testing.Platform, Testcontainers for PostgreSQL |

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Aspire CLI](https://aspire.dev/get-started/install-cli/)
- [Node.js](https://nodejs.org/) (a version supported by Vite 8) and npm
- [Docker](https://www.docker.com/) (for PostgreSQL, the tests and deployment)

### Run it

```sh
git clone https://github.com/alanoic/Shelfspace.git
cd Shelfspace
cd src/Shelfspace.Web && npm ci && cd ../..
aspire run
```

Or start `Shelfspace.AppHost` from Visual Studio. The Aspire dashboard links to the web app, the API and its Scalar reference.

### API keys

The book and video lookups use outside services. Aspire asks for the keys as parameters (`google-books-api-key`, `omdb-api-key`), and they are stored as secrets, never in `appsettings.json`.

- **Books** (`Books:Source`): `Google` (default, needs a Google Books API key), `OpenLibrary` (no key) or `Fake` (offline).
- **Videos** (`Videos:Source`): `Omdb` (needs an [OMDb API key](https://www.omdbapi.com/apikey.aspx)) or `Fake` (offline).

## Self-hosted deployment

### From a release

Every [release](https://github.com/alanoic/Shelfspace/releases/latest) publishes the images to GitHub Container Registry (`ghcr.io/alanoic/shelfspace-server`, `-migrations` and `-web`) and attaches a `docker-compose.yaml` and `.env.example`:

1. Download both files into one folder and rename `.env.example` to `.env`.
2. Fill in `.env`: at least `POSTGRES_PASSWORD`, plus the API keys for book and film search.
3. Run `docker compose up -d`. The site is on port `8080` and the API on `8081`.

To upgrade, change `SHELFSPACE_VERSION` in `.env` and run `docker compose up -d` again. The database migrations run on start.

### From source

The AppHost declares a Docker Compose environment, used only by publish and deploy. `aspire run` is unaffected.

```sh
aspire publish -o artifacts/compose   # writes docker-compose.yaml, .env and a migration bundle
aspire deploy                         # builds the images and runs docker compose up locally
```

The stack has four services:

| Service | What it does | Port |
|---|---|---|
| `postgres` | The database | not exposed |
| `server-migrations` | EF Core migration bundle that runs once on start | |
| `server` | The API, with Scalar at `/scalar` | `8081` (`SHELFSPACE_API_PORT`) |
| `web` | The Vite build served by YARP, which proxies `/api` to `server` | `8080` (`SHELFSPACE_HTTP_PORT`) |

Set `ApiReference__Enabled=false` on `server` to turn off Scalar. To run the published files by hand, fill in `.env` (`POSTGRES_PASSWORD` and the `*_IMAGE` values) and run `docker compose up -d`. pgAdmin, pgweb and the Aspire dashboard are development-only and not deployed.

> [!NOTE]
> Shelfspace is built for a home network. If you expose it to the internet, put it behind a reverse proxy with HTTPS. See [SECURITY.md](SECURITY.md).

## Development

### Layout

```
src/
	Shelfspace.AppHost/       Aspire orchestrator
	Shelfspace.Server/        ASP.NET Core API
	Shelfspace.Web/           Vite + React frontend (TypeScript)
tests/
	Shelfspace.Server.Tests/  MSTest tests
docs/                       Decisions and design notes
deploy/                     Release compose file, .env.example and Dockerfiles
.github/                    CI and release workflows, Dependabot, issue and pull request templates
Directory.Build.props       Shared .NET settings
Directory.Packages.props    Central NuGet package versions
```

### Build and test

```sh
dotnet build Shelfspace.slnx
dotnet test --solution Shelfspace.slnx     # Docker must be running for the database tests
cd src/Shelfspace.Web && npm ci && npm run build && npm run lint
```

After changing the API, run the server and `npm run api:types` in `src/Shelfspace.Web` to regenerate the typed client.

### Adding a NuGet package

Versions live in `Directory.Packages.props`. Add a `<PackageVersion>` there and reference the package without a `Version` in the project file.

### Conventions

Code style, API rules and the folder layout are written down in [AGENTS.md](AGENTS.md). Formatting is tabs and LF (see `.editorconfig`); check it with `dotnet format whitespace Shelfspace.slnx --verify-no-changes`.

### Continuous integration

Every pull request and every push to `main` runs the [CI workflow](.github/workflows/ci.yml):

- **Lint**: `dotnet format whitespace` and ESLint.
- **Build and test**: builds the solution and runs the MSTest suite, with PostgreSQL in Docker.
- **Web build**: `npm run build`, which type-checks the frontend.
- **Vulnerability check**: known-vulnerable NuGet and npm packages.
- **Release dry run**: builds the three release images and starts them with `deploy/docker-compose.yaml`, without publishing anything.

Dependabot keeps NuGet, npm, Docker and GitHub Actions dependencies up to date every week.

## Releasing

Releases are cut by pushing a [semantic version](https://semver.org) tag:

```sh
git checkout main && git pull
git tag -a v0.1.0 -m "v0.1.0"
git push origin v0.1.0
```

The [Release workflow](.github/workflows/release.yml) then runs the tests, pushes the images to GitHub Container Registry tagged with the version (`0.1.0`, `0.1` and `latest`), and publishes a GitHub Release with the compose files attached. The release notes are generated from the merged pull requests and grouped by label (see [`.github/release.yml`](.github/release.yml)), so the [Releases page](https://github.com/alanoic/Shelfspace/releases) is the changelog. Tags with a suffix such as `v0.2.0-rc.1` are marked as pre-releases and don't move `latest`.

## Contributing

Shelfspace is a personal homelab project, but issues and pull requests are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md) first. To report a vulnerability, follow [SECURITY.md](SECURITY.md) instead of opening a public issue.

## License

Shelfspace is licensed under the [GNU Affero General Public License v3.0](LICENSE.txt). If you run a modified version as a network service, you must offer its source to the people who use it.
