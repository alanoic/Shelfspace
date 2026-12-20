---
name: add-api-feature
description: Add a new API feature or endpoint to Shelfspace.Server (controller, service interface and implementation, DTOs, options, DI registration, tests, and an EF migration when it stores data). Use when asked to add, port or extend an API feature, resource or endpoint in this repo.
---

# Add an API feature to Shelfspace.Server

The Books feature is the reference implementation. Read these first and copy their shape:
`Controllers/BooksController.cs`, `Services/IBooksService.cs`, `Services/Implementations/GoogleBooksService.cs`, `Services/Fake/FakeBooksService.cs`, `DTOs/Books/`, `Options/BooksOptions.cs`, `AddBooks` in `Extensions.cs`, and `tests/Shelfspace.Server.Tests/Services/`.

Rules from AGENTS.md apply: no new .NET projects without asking, leave the user's uncommitted changes alone, tabs + LF, file-scoped namespaces, sealed types, XML docs on public members.

Below, `<Feature>` is the plural PascalCase name (e.g. `Books`, `Shelves`); paths are under `src/Shelfspace.Server/` unless stated.

## 1. DTOs: `DTOs/<Feature>/`

- Response: `<Name>Dto` as `public sealed record` with `{ get; init; }`, collections `IReadOnlyList<T> = []`.
- Query/body input: `<Name>Query` / `<Name>Request` record with DataAnnotations (`[StringLength]`, `[Required]`, a `MaxLength` const) and `IValidatableObject` for cross-field rules.
- External API payloads (if any) also go here as `sealed record`s, with a comment linking the upstream docs.
- Namespace `Shelfspace.Server.DTOs.<Feature>`.

## 2. Service: `Services/`

- `Services/I<Feature>Service.cs`: interface with XML docs, including `<exception>` tags. Methods are `...Async(..., CancellationToken cancellationToken = default)` and return DTOs (`IReadOnlyList<T>` for lists).
- Real implementation in `Services/Implementations/<Name><Feature>Service.cs`, `public sealed class`, primary-constructor DI. Namespace `Shelfspace.Server.Services.Implementations`.
- If it calls an outside service: typed `HttpClient`, wrap `HttpRequestException`, `JsonException` and non-user timeouts in a `<Feature>SourceException` in `Exceptions/`, log the status with `ILogger`, and add `Services/Fake/Fake<Feature>Service.cs` with a small in-memory data set so it runs without network or keys.
- Guard arguments: `ArgumentNullException.ThrowIfNull`, `ArgumentException` for invalid input even though the controller validated it.
- Members tests need to reach directly: `internal`.

## 3. Options (only if it has settings): `Options/<Feature>Options.cs`

- `public sealed class <Feature>Options` with `public const string SectionName = "<Feature>";`, documented properties with defaults.
- Non-secret defaults in `appsettings.json` under `"<Feature>"`. Secrets: an AppHost `AddParameter("<name>", secret: true)` passed with `.WithEnvironment("<Feature>__<Key>", param)` on the server, never in appsettings.

## 4. DI registration: `Extensions.cs` + `Program.cs`

Add next to `AddBooks`:

```csharp
/// <summary>
/// Registers <see cref="I<Feature>Service"/> ...
/// </summary>
public static IServiceCollection Add<Feature>(this IServiceCollection services, IConfiguration configuration)
{
	services.AddOptions<<Feature>Options>()
		.Bind(configuration.GetSection(<Feature>Options.SectionName))
		.Validate(o => ..., "<Feature>:<Key> must ...")
		.ValidateOnStart();

	services.AddScoped<I<Feature>Service, <Impl>>(); // or AddHttpClient<Impl>() + a Source switch like AddBooks
	return services;
}
```

Then one line in `Program.cs` after `AddBooks`: `builder.Services.Add<Feature>(builder.Configuration);`

## 5. Controller: `Controllers/<Feature>Controller.cs`

One controller per domain: a media type owns its catalogue search, the signed-in user's shelf and the public shelf (`BooksController`); everything about profiles is in `ProfilesController`. Extend the domain's controller rather than adding a second controller for it.

```csharp
/// <summary>...</summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
[Tags("<Feature>")]
public sealed class <Feature>Controller(I<Feature>Service <feature>Service) : ControllerBase
```

- Each action spells out its lowercase path: `[HttpGet("<features>")]`, `[HttpGet("<features>/{id}")]` for the catalogue, `profiles/me/<features>[/{id:guid}]` for the signed-in user's shelf, `profiles/{username}/<features>` (`[AllowAnonymous]`) for a public one. Action names are unique in the controller (`GetBook` for the catalogue, `GetShelfBook`, `GetProfileBooks`).
- Each action: XML `<summary>`, `<remarks>` if needed, one `<response code>` per status, and matching `[ProducesResponseType]` (`ProducesResponseType<T>(StatusCodes.Status200OK)`, `ValidationProblemDetails` for 400, plain 401, `ProblemDetails` for 502).
- Inputs with `[FromQuery]` / `[FromBody]` records; always take `CancellationToken cancellationToken`.
- Catch only the feature's source exception and return `Problem(title: ..., detail: ex.Message, statusCode: StatusCodes.Status502BadGateway)`.
- Keep `[Authorize]`. For per-user data, read the user id from `User` (`ClaimTypes.NameIdentifier`) or `UserManager<IdentityUser>` and filter by it.

## 6. Persistence (only if it stores data)

- Entity class in `Entities/`, namespace `Shelfspace.Server.Entities` (see `UserProfile`, `Book`, `ShelfItem`). User-owned rows get a `string UserId` FK to `IdentityUser` with cascade delete.
- `DbSet<TEntity>` on `Context/ApplicationDbContext.cs`; configure in `OnModelCreating` after `base.OnModelCreating`, with `ToTable("<Name>", ApplicationSchema)` so it lands in the `Application` schema, not the default `Identity`. Register new enums as strings in `ConfigureConventions`.
- Service tests for stored data use `PostgresDatabase.CreateAsync()` (Testcontainers; needs Docker).
- Map entities to DTOs in the service; never return entities from controllers.
- Migration from the repo root: `dotnet ef migrations add <PascalCaseName> --project src/Shelfspace.Server`. Don't reformat the generated files. The AppHost applies it on `aspire run`.

## 7. Tests: `tests/Shelfspace.Server.Tests/Services/<Impl>Tests.cs`

- `[TestClass] public sealed class <Impl>Tests`, methods `Method_Scenario_Expectation`, `async Task` for async code.
- Construct the service directly. HTTP: a private `StubHandler : HttpMessageHandler` returning canned JSON. Options: `MsOptions.Create(new <Feature>Options { ... })` with `using MsOptions = Microsoft.Extensions.Options.Options;` (set every option the code dereferences). Logging: `NullLogger<T>.Instance`.
- Cover: happy path mapping, each validation guard (`Assert.ThrowsExactlyAsync<ArgumentException>`), upstream error and bad JSON (`<Feature>SourceException`), and the fake service's matching.
- MSTest 4 asserts: `Assert.HasCount`, `Assert.IsEmpty`, `Assert.AreEqual`, `StringAssert.Contains`, `CollectionAssert.AreEqual`.

## 8. Packages and AppHost

- New NuGet package: `<PackageVersion>` in `Directory.Packages.props` (right labelled group), versionless `<PackageReference>` in the csproj.
- New infrastructure (cache, queue, external parameter) goes in `src/Shelfspace.AppHost/AppHost.cs`; keep dev-only tools inside `IsRunMode` and Compose tweaks inside `IsPublishMode`.

## 9. Verify

```
dotnet build Shelfspace.slnx
dotnet test --solution Shelfspace.slnx
dotnet format whitespace Shelfspace.slnx --verify-no-changes
```

Report test results honestly, separating new failures from ones that already failed before the change. Commit only the files you added or changed.
