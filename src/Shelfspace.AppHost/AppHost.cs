var builder = DistributedApplication.CreateBuilder(args);

// Publish target: `aspire publish` generates docker-compose.yaml + .env for a self-hosted deployment.
// Ignored by `aspire run`, so local development is unchanged.
var compose = builder.AddDockerComposeEnvironment("compose")
	.WithDashboard(enabled: false);

var postgres = builder.AddPostgres("Postgres")
	.WithDataVolume(isReadOnly: false);

if (builder.ExecutionContext.IsRunMode)
{
	// Database admin UIs are for local development only; keep them out of the deployment.
	postgres
		.WithPgAdmin()
		.WithPgWeb();
}

var shelfspaceDb = postgres.AddDatabase("ShelfspaceDb");

var googleBooksApiKey = builder.AddParameter("google-books-api-key", secret: true);
var omdbApiKey = builder.AddParameter("omdb-api-key", secret: true);

var server = builder.AddDotnetProject("Server", "../Shelfspace.Server/Shelfspace.Server.csproj")
	.WithHttpHealthCheck("/health")
	.WithExternalHttpEndpoints()
	.WithEnvironment("Books__GoogleBooksApiKey", googleBooksApiKey)
	.WithEnvironment("Videos__OmdbApiKey", omdbApiKey)
	.WithReference(shelfspaceDb)
	.WaitFor(shelfspaceDb);

var migrations = server.AddEFMigrations("Server-Migrations")
	.RunDatabaseUpdateOnStart()
	// Publish: package migrations as a bundle container that runs once before the server starts.
	// The startup project is a web app, so the bundle needs the ASP.NET Core runtime image.
	.PublishAsMigrationBundle(publishContainer: true, baseImage: "mcr.microsoft.com/dotnet/aspnet:10.0")
	.WithReference(shelfspaceDb)
	.WaitFor(shelfspaceDb);

server.WaitForCompletion(migrations);

var web = builder.AddViteApp("Web", "../Shelfspace.Web")
	.WithReference(server)
	.WaitFor(server)
	.WithExternalHttpEndpoints()
	// Publish: the Vite build gets its own container (YARP) that serves the static files and
	// reverse-proxies /api to the server, like the Vite dev proxy does in development.
	.PublishAsStaticWebsite("/api", server);

if (builder.ExecutionContext.IsPublishMode)
{
	server.WithEndpoint("http", endpoint => endpoint.TargetPort = 8080);

	// The named volume that keeps the server's files, such as uploaded images.
	const string ServerDataVolume = "server-data";

	// Compose-only tweaks. None of these affect `aspire run`.
	postgres.PublishAsDockerComposeService((_, service) =>
	{
		service.Restart = "unless-stopped";
		service.Healthcheck = new()
		{
			Test = ["CMD-SHELL", "pg_isready -U postgres"],
			Interval = "5s",
			Timeout = "5s",
			Retries = 10,
			StartPeriod = "10s",
		};
	});

	migrations.PublishAsDockerComposeService((_, service) =>
	{
		// Wait until PostgreSQL accepts connections, not just until its container has started.
		service.DependsOn["postgres"] = new() { Condition = "service_healthy" };
	});

	// The API is reachable directly too, with Scalar at /scalar.
	// Host port defaults to 8081; override with SHELFSPACE_API_PORT in .env.
	server
		.WithEnvironment("ApiReference__Enabled", "true")
		.WithEnvironment("Images__RootPath", "/home/app/images")
		.PublishAsDockerComposeService((_, service) =>
		{
			service.Restart = "unless-stopped";
			service.DependsOn["postgres"] = new() { Condition = "service_healthy" };
			service.Ports = ["${SHELFSPACE_API_PORT:-8081}:8080"];
			// Uploaded images (profile pictures) live in a named volume. It is mounted on the app user's home
			// folder because Docker gives a new volume the owner of the folder it replaces, and the server runs as
			// that non-root user; ASP.NET Core's data protection keys land there too, so they survive restarts.
			service.Volumes.Add(new Aspire.Hosting.Docker.Resources.ServiceNodes.Volume
			{
				Name = ServerDataVolume,
				Source = ServerDataVolume,
				Target = "/home/app",
				Type = "volume",
			});
		});
	compose.ConfigureComposeFile(file => file.AddVolume(new Aspire.Hosting.Docker.Resources.ServiceNodes.Volume
	{
		Name = ServerDataVolume,
		Driver = "local",
	}));

	// The site. Host port defaults to 8080; override with SHELFSPACE_HTTP_PORT in .env.
	web.PublishAsDockerComposeService((_, service) =>
	{
		service.Restart = "unless-stopped";
		// The YARP static-site container listens on 5000.
		service.Ports = ["${SHELFSPACE_HTTP_PORT:-8080}:5000"];
	});
}

builder.Build().Run();
