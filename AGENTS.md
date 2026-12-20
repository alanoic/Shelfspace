# Shelfspace

A .NET 10 Aspire app: an ASP.NET Core API (`Shelfspace.Server`) on PostgreSQL, a Vite + React + TypeScript frontend (`Shelfspace.Web`), deployed self-hosted with Docker Compose.

## Working rules

- **Don't create new .NET projects** (ServiceDefaults, Core, Infrastructure, Web.Tests and so on) without asking first. New code goes into the existing projects.
- **The user writes code here too.** Leave their uncommitted changes alone: don't revert, reformat or stage files you didn't change, and commit only your own files.
- Follow the patterns of the existing code (the Books feature is the reference). If something you need has no precedent, say so and pick the simplest option that fits.
- To add an API feature or endpoint, follow the step-by-step recipe in `.claude/skills/add-api-feature/SKILL.md` (written as a Claude Code skill, but plain Markdown any agent can follow).

## Layout

```
src/Shelfspace.AppHost/   Aspire orchestrator: Postgres + ShelfspaceDb, Server, EF migrations, Web, Compose publish
src/Shelfspace.Server/    ASP.NET Core API
src/Shelfspace.Web/       Vite + React + TS (esproj; npm is not run by MSBuild)
tests/Shelfspace.Server.Tests/  MSTest (MSTest.Sdk, Microsoft.Testing.Platform)
Directory.Build.props     net10.0, Nullable, ImplicitUsings, LangVersion latest for every .csproj
Directory.Packages.props  Central package versions
```

### Shelfspace.Server

| Folder | Holds | Namespace |
|---|---|---|
| `Controllers/` | `<Feature>Controller.cs`, MVC controllers | `Shelfspace.Server.Controllers` |
| `Services/` | `I<Feature>Service.cs` interfaces | `Shelfspace.Server.Services` |
| `Services/Implementations/` | Real implementations, e.g. `GoogleBooksService` | `Shelfspace.Server.Services.Implementations` |
| `Services/Fake/` | Offline in-memory implementations, e.g. `FakeBooksService` | `Shelfspace.Server.Services.Fake` |
| `DTOs/<Feature>/` | Request/response records (`<Name>Dto`, `<Name>Query`), external API payload records | `Shelfspace.Server.DTOs.<Feature>` |
| `Options/` | `<Feature>Options` bound from config section `<Feature>` | `Shelfspace.Server.Options` |
| `Exceptions/` | Feature exceptions, e.g. `BooksSourceException` | `Shelfspace.Server.Exceptions` |
| `Context/` | `ApplicationDbContext : IdentityDbContext<IdentityUser>` | `Shelfspace.Server.Context` |
| `Migrations/` | EF Core generated migrations (spaces, left as generated) | |
| `OpenApi/` | OpenAPI transformers | `Shelfspace.Server.OpenApi` |
| `Extensions.cs` | Aspire service defaults plus `Add<Feature>(IServiceCollection, IConfiguration)` registrations | `Microsoft.Extensions.Hosting` |

`Program.cs` wires everything: `AddServiceDefaults`, `AddProblemDetails`, `AddControllers`, OpenAPI with `BearerSecuritySchemeTransformer`, `AddNpgsqlDbContext<ApplicationDbContext>("ShelfspaceDb")`, Identity API endpoints, then one `builder.Services.Add<Feature>(builder.Configuration)` line per feature.

## Code conventions (C#)

- File-scoped namespaces, `using` outside the namespace, System usings first, Allman braces, `var` where the type is apparent.
- Primary constructors for DI (`BooksController(IBooksService booksService)`, `GoogleBooksService(HttpClient, IOptions<BooksOptions>, ILogger<...>)`). Read `options.Value` once into a `private readonly` field.
- Classes and records are `sealed` by default. DTOs are `sealed record` with `{ get; init; }` and collections as `IReadOnlyList<T>` defaulting to `[]`.
- XML doc comments on public types and members; controllers document every response with `<response code="...">`. The server has `GenerateDocumentationFile` on, so these become the OpenAPI summaries and descriptions (CS1591 is suppressed).
- An action that returns a list answers 200 with an empty list (`[]`) when there is nothing to return, never 204. Paged lists return a page object with `items`, `page`, `pageSize` and `totalCount` (`ShelfPage<T>`, `ProfilePage`).
- Async methods end in `Async` and take `CancellationToken cancellationToken = default` as the last parameter.
- Members that tests need are `internal` (the server has `InternalsVisibleTo Shelfspace.Server.Tests`).
- Errors from an outside source become a feature exception (`<Feature>SourceException`); the controller turns it into `Problem(...)` with 502. Bad input is rejected by DataAnnotations / `IValidatableObject` on the query record (automatic 400 via `[ApiController]`), and the service also guards with `ArgumentException`.

## API conventions

- One controller per domain, not per audience: `ProfilesController` holds the signed-in user's own profile (`profiles/me`, `profiles/me/avatar`) and public profiles (`profiles`, `profiles/{username}`); each media type's controller (`BooksController`, `VideosController`, later games) holds its catalogue (`books`, `books/{id}`), the signed-in user's shelf (`profiles/me/books[/{id}]`) and public shelves (`profiles/{username}/books`). `AccountController` is identity (`account`). `me` can't be a username (usernames are 3+ characters), and the literal route wins over `{username}`.
- MVC controllers: `[ApiController]`, lowercase routes: `[Route("api/v1/profiles")]` when every action sits under one path (Profiles, Account), otherwise `[Route("api/v1")]` with each action spelling out its path (`[HttpGet("profiles/me/books")]`), `[Authorize]`, `[Produces("application/json")]`, `[Tags("<Feature>")]`, `sealed`, derive from `ControllerBase`.
- Each action lists `[ProducesResponseType]` for every status, including 400 (`ValidationProblemDetails`), 401, and 502 (`ProblemDetails`) where it applies.
- Query parameters bind to a record with `[FromQuery]`. Don't give the action parameter the same name as one of the record's properties (`query` vs `Query`): model binding then expects `query.Query`. `ProfilesController.SearchProfiles` names it `search` for that reason.
- Search returns slim summary DTOs; details come from `GET api/v1/<feature>/{id}`, which answers 404 via `NotFound()` (problem details) when nothing has that id. Validate route ids with an attribute on the parameter (`[RegularExpression]`). Videos is the example.
- Enums in DTOs serialize as strings: put `[JsonConverter(typeof(JsonStringEnumConverter<T>))]` on the enum (see `VideoType`).
- Errors are RFC 7807 problem details (`AddProblemDetails` + `UseExceptionHandler`).
- OpenAPI is at `/openapi/v1.json` and Scalar at `/scalar`, in Development or when `ApiReference:Enabled=true`.
- Health checks are at `/health` (all checks) and `/alive` (liveness only), in every environment; the AppHost probes `/health`.

## Auth

- ASP.NET Core Identity API endpoints at `/api/v1/auth` (`MapIdentityApi<IdentityUser>`), stored in Postgres via `ApplicationDbContext`.
- Clients sign in with `POST /api/v1/auth/login` and send `Authorization: Bearer <accessToken>` (cookies also work).
- Every feature controller gets `[Authorize]` at class level. Use `[AllowAnonymous]` only on purpose. `BearerSecuritySchemeTransformer` marks authorized operations in OpenAPI automatically.
- User-owned data references `IdentityUser` by its Id (FK with cascade delete) and is filtered by the signed-in user's id from `User.FindFirstValue(ClaimTypes.NameIdentifier)`. Profiles and shelves are the example (`ProfilesController` `me` actions, the shelf actions in `BooksController`).
- Public profile pages (`profiles/{username}...` actions) are `[AllowAnonymous]` on purpose; they never return private notes.

## Configuration and secrets

- Each feature has a config section named after it (`Books`), bound to `<Feature>Options` with `SectionName`, validated with `.Validate(...)` and `.ValidateOnStart()`.
- Non-secret defaults go in `appsettings.json`. Secrets never: they come from an AppHost parameter (`builder.AddParameter("...", secret: true)`) passed as an env var (`Books__GoogleBooksApiKey`), or user secrets.
- External services get a `Fake` implementation and a `Source` switch, so the app and tests run offline. A feature can have several real sources behind one interface (Books: `Google`, `OpenLibrary`). A key is required (validated on start) only for the source that uses it; the fake needs none. Keyless public APIs get an identifying User-Agent set on their typed `HttpClient` in `Add<Feature>` (see Open Library).

## Data and migrations

- One `ApplicationDbContext` (Identity, default schema `Identity`). Add `DbSet<T>`s there.
- App tables go in the `Application` schema (`ToTable("...", ApplicationDbContext.ApplicationSchema)`); entities live in `Entities/`. Enums are stored as strings (`ConfigureConventions`).
- Books and videos form a shared catalogue (`Books`, `Videos`); what a user owns is a `UserBook`/`UserVideo` row. Books match on ISBN-13 first, then on `(Source, SourceId)`; videos on IMDb id.
- Profile links are stored as `LinkPlatform` + handle (JSON column), never as URLs; `Services/ProfileLinks.cs` holds each platform's handle format, pasted-URL parsing and URL template. Add a platform there and in the enum.
- Uploaded images go through `IImageStore` (files under `Images:RootPath`; in Compose the `server-data` volume at `/home/app`).
- Add a migration from the repo root (needs the `dotnet-ef` tool):
  `dotnet ef migrations add <PascalCaseName> --project src/Shelfspace.Server`
- Don't hand-edit or reformat generated migration files. The AppHost applies migrations on start (`RunDatabaseUpdateOnStart`), and publish ships them as a migration bundle container.

## Tests

- MSTest 4 in `tests/Shelfspace.Server.Tests`, mirroring server folders (`Services/<Name>Tests.cs`). Class: `[TestClass] public sealed class <Type>Tests`.
- Method names: `Method_Scenario_Expectation` (`SearchBooksAsync_NoCriteria_Throws`).
- Use the MSTest 4 asserts: `Assert.HasCount`, `Assert.IsEmpty`, `Assert.ThrowsExactlyAsync<T>`, `StringAssert.Contains`.
- No mocking library: build services directly, stub HTTP with a private `HttpMessageHandler` subclass, use `Options.Create(...)` (aliased `MsOptions`) and `NullLogger<T>.Instance`.
- Tests run in parallel at method level (`MSTestSettings.cs`).
- Database tests run against real PostgreSQL with Testcontainers, so Docker must be running: `PostgresDatabase.CreateAsync()` gives each test its own migrated database.

## Web client (Shelfspace.Web)

- React 19 + Vite + TypeScript with **Mantine** for every component (theme in `src/theme.ts`: cyan accent, Inter/Manrope via @fontsource, one colour per media type). Avoid hand-written CSS; the cover tile (`components/CoverTile.module.css`) is the only CSS module.
- Routing with React Router (`src/app/router.tsx`, guards in `src/app/guards.tsx`), server state with TanStack Query (`src/api/queries.ts`).
- The API client is typed from the server's OpenAPI document: `src/api/schema.d.ts` is generated, don't edit it. After changing an API, run the server and `npm run api:types` (or `npm run api:types -- <url-or-file>` when it isn't on http://localhost:5406).
- Sign-in uses Identity cookies (`/api/v1/auth/login?useCookies=true`). Registering creates no profile, so the app sends signed-in users without one to `/welcome` to pick a username. Usernames are permanent: `PUT profile` returns 409 if a save names a different one, so the edit page shows it read-only and never sends it.
- Show a person as their display name with `@username` beneath, or `@username` alone when there is no display name (`displayNameOf` in `src/profileName.ts`).
- Media types live in `src/media.ts`; a new type (games) is one entry there plus its queries.

## Formatting

- Tabs and LF everywhere (`.editorconfig`, `.gitattributes`). Exceptions: YAML and `package-lock.json` use spaces, `**/Migrations/*.cs` stays as EF generates it, `.cmd/.bat/.ps1` use CRLF.
- UTF-8 without BOM, final newline, no trailing whitespace.
- Check with `dotnet format whitespace Shelfspace.slnx --verify-no-changes`.
- Frontend: no Prettier; `npm run lint` (ESLint) only.

## Packages

Add a `<PackageVersion>` to `Directory.Packages.props` (in the matching labelled `ItemGroup`), then `<PackageReference Include="..." />` with no `Version` in the project.

## Commands

```
dotnet build Shelfspace.slnx
dotnet test --solution Shelfspace.slnx
aspire run                                   # or start Shelfspace.AppHost in Visual Studio
cd src/Shelfspace.Web && npm ci && npm run build && npm run lint
aspire publish -o artifacts/compose          # docker-compose.yaml, .env, migration bundle
aspire deploy                                # build images and docker compose up
```

The Vite dev server proxies `/api` to the server; in Compose, YARP in the `web` container does the same.

## Pull requests and releases

- Changes reach `main` through pull requests from `fix/...` or `feature/...` branches, squash-merged. Give each one a label from the table in CONTRIBUTING.md, because the release notes are generated from them (`.github/release.yml`).
- CI (`.github/workflows/ci.yml`) runs lint, build and tests, the web build, a vulnerability check and a release dry run that builds the three images and starts `deploy/docker-compose.yaml`.
- A release is a pushed `vX.Y.Z` tag; `.github/workflows/release.yml` pushes `ghcr.io/alanoic/shelfspace-{server,migrations,web}` and creates the GitHub Release. There is no CHANGELOG file.
- `deploy/` (compose file, `.env.example`, Dockerfiles) mirrors the Compose settings in `AppHost.cs`; change both together.

## Known inconsistencies (not fixed; ask before changing)

- `Extensions.cs` mixes the Aspire service defaults (adapted from the template) with feature registration (`AddBooks`), all in namespace `Microsoft.Extensions.Hosting`.
- `ApplicationDbContext` sets the default schema to `Identity`, so a new app table lands in `Identity` unless it is given the `Application` schema explicitly.
- `GoogleVolumesResponse`, `OpenLibrarySearchResponse` and friends (the upstream wire formats) sit in `DTOs/Books` next to the API's own DTOs and are public, as do the OMDb records in `DTOs/Videos`.
