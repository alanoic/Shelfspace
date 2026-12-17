using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.ServiceDiscovery;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Shelfspace.Server.Options;
using Shelfspace.Server.Services;
using Shelfspace.Server.Services.Fake;
using Shelfspace.Server.Services.Implementations;

namespace Microsoft.Extensions.Hosting;

// Adds common Aspire services: service discovery, resilience, health checks, and OpenTelemetry.
// This project should be referenced by each service project in your solution.
// To learn more about using this project, see https://aka.ms/aspire/service-defaults
public static class Extensions
{
	private const string HealthEndpointPath = "/health";
	private const string AlivenessEndpointPath = "/alive";

	/// <summary>
	/// Adds the default service configuration for health checks, OpenTelemetry, service discovery, and resilient HTTP
	/// clients.
	/// </summary>
	/// <remarks>Configures default health checks and OpenTelemetry, enables service discovery, and adds
	/// standard resilience handlers to HTTP clients.</remarks>
	/// <typeparam name="TBuilder">The type of the host application builder.</typeparam>
	/// <param name="builder">The host application builder.</param>
	/// <returns>The host application builder.</returns>
	public static TBuilder AddServiceDefaults<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
	{
		builder.ConfigureOpenTelemetry();

		builder.AddDefaultHealthChecks();

		builder.Services.AddServiceDiscovery();

		builder.Services.ConfigureHttpClientDefaults(http =>
		{
			// Turn on resilience by default
			http.AddStandardResilienceHandler();

			// Turn on service discovery by default
			http.AddServiceDiscovery();
		});

		// Uncomment the following to restrict the allowed schemes for service discovery.
		// builder.Services.Configure<ServiceDiscoveryOptions>(options =>
		// {
		//     options.AllowedSchemes = ["https"];
		// });

		return builder;
	}

	/// <summary>
	/// Configures OpenTelemetry logging, metrics, tracing, and exporters for the application.
	/// </summary>
	/// <remarks>Excludes health check and liveness requests from tracing.</remarks>
	/// <typeparam name="TBuilder">The type of host application builder.</typeparam>
	/// <param name="builder">The host application builder to configure.</param>
	/// <returns>The configured host application builder.</returns>
	public static TBuilder ConfigureOpenTelemetry<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
	{
		builder.Logging.AddOpenTelemetry(logging =>
		{
			logging.IncludeFormattedMessage = true;
			logging.IncludeScopes = true;
		});

		builder.Services.AddOpenTelemetry()
			.WithMetrics(metrics =>
			{
				metrics.AddAspNetCoreInstrumentation()
					.AddHttpClientInstrumentation()
					.AddRuntimeInstrumentation();
			})
			.WithTracing(tracing =>
			{
				tracing.AddSource(builder.Environment.ApplicationName)
					.AddAspNetCoreInstrumentation(tracing =>
						// Exclude health check requests from tracing
						tracing.Filter = context =>
							!context.Request.Path.StartsWithSegments(HealthEndpointPath)
							&& !context.Request.Path.StartsWithSegments(AlivenessEndpointPath)
					)
					// Uncomment the following line to enable gRPC instrumentation (requires the OpenTelemetry.Instrumentation.GrpcNetClient package)
					//.AddGrpcClientInstrumentation()
					.AddHttpClientInstrumentation();
			});

		builder.AddOpenTelemetryExporters();

		return builder;
	}

	/// <summary>
	/// Adds the OpenTelemetry OTLP exporter to the application builder when an OTLP endpoint is configured.
	/// </summary>
	/// <typeparam name="TBuilder">The type of the host application builder.</typeparam>
	/// <param name="builder">The host application builder.</param>
	/// <returns>The host application builder.</returns>
	private static TBuilder AddOpenTelemetryExporters<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
	{
		var useOtlpExporter = !string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);

		if (useOtlpExporter)
		{
			builder.Services.AddOpenTelemetry().UseOtlpExporter();
		}

		// Uncomment the following lines to enable the Azure Monitor exporter (requires the Azure.Monitor.OpenTelemetry.AspNetCore package)
		//if (!string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
		//{
		//    builder.Services.AddOpenTelemetry()
		//       .UseAzureMonitor();
		//}

		return builder;
	}

	/// <summary>
	/// Adds the default health checks to the host application.
	/// </summary>
	/// <typeparam name="TBuilder">The type of the host application builder.</typeparam>
	/// <param name="builder">The host application builder.</param>
	/// <returns>The host application builder.</returns>
	public static TBuilder AddDefaultHealthChecks<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
	{
		builder.Services.AddHealthChecks()
			// Add a default liveness check to ensure app is responsive
			.AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

		return builder;
	}

	/// <summary>
	/// Maps the default health check endpoints for the application.
	/// </summary>
	/// <remarks>Health check endpoints are mapped only in the development environment.</remarks>
	/// <param name="app">The application to map the health check endpoints on.</param>
	/// <returns>The application with the default health check endpoints mapped.</returns>
	public static WebApplication MapDefaultEndpoints(this WebApplication app)
	{
		// Adding health checks endpoints to applications in non-development environments has security implications.
		// See https://aka.ms/aspire/healthchecks for details before enabling these endpoints in non-development environments.
		if (app.Environment.IsDevelopment())
		{
			// All health checks must pass for app to be considered ready to accept traffic after starting
			app.MapHealthChecks(HealthEndpointPath);

			// Only health checks tagged with the "live" tag must pass for app to be considered alive
			app.MapHealthChecks(AlivenessEndpointPath, new HealthCheckOptions
			{
				Predicate = r => r.Tags.Contains("live")
			});
		}

		return app;
	}

	/// <summary>
	/// Registers <see cref="IBooksService"/>, backed by Google Books, Open Library or the fake catalogue depending on Books:Source.
	/// </summary>
	public static IServiceCollection AddBooks(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddOptions<BooksOptions>()
			.Bind(configuration.GetSection(BooksOptions.SectionName))
			.Validate(o => o.MaxResults > 0, "Books:MaxResults must be greater than 0.")
			.Validate(options => options.Source switch
			{
				BooksSource.Google => !string.IsNullOrWhiteSpace(options.GoogleBooksApiKey),
				_ => true,
			}, "Books:GoogleBooksApiKey must be set when Books:Source is Google.")
			.Validate(options => options.Source switch
			{
				BooksSource.Google => options.GoogleBooksApiUrl is not null,
				_ => true,
			}, "Books:GoogleBooksApiUrl must be set when Books:Source is Google.")
			.Validate(options => options.Source switch
			{
				BooksSource.OpenLibrary => options.OpenLibraryApiUrl is not null,
				_ => true,
			}, "Books:OpenLibraryApiUrl must be set when Books:Source is OpenLibrary.")
			.ValidateOnStart();

		services.AddHttpClient<GoogleBooksService>();
		services.AddHttpClient<OpenLibraryBooksService>((provider, client) =>
		{
			// Open Library asks clients to identify themselves, and allows more requests when a contact is given.
			var contact = provider.GetRequiredService<IOptions<BooksOptions>>().Value.OpenLibraryContact;
			client.DefaultRequestHeaders.UserAgent.ParseAdd(
				string.IsNullOrWhiteSpace(contact) ? "Shelfspace" : $"Shelfspace ({contact.Trim()})");
		});
		services.AddSingleton<FakeBooksService>();

		services.AddScoped<IBooksService>(provider =>
			provider.GetRequiredService<IOptions<BooksOptions>>().Value.Source switch
			{
				BooksSource.Google => provider.GetRequiredService<GoogleBooksService>(),
				BooksSource.OpenLibrary => provider.GetRequiredService<OpenLibraryBooksService>(),
				_ => provider.GetRequiredService<FakeBooksService>(),
			});

		return services;
	}

	/// <summary>
	/// Registers <see cref="IVideosService"/>, backed by OMDb or the fake catalogue depending on Videos:Source.
	/// </summary>
	public static IServiceCollection AddVideos(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddOptions<VideosOptions>()
			.Bind(configuration.GetSection(VideosOptions.SectionName))
			.Validate(options => options.Source switch
			{
				VideosSource.Omdb => !string.IsNullOrWhiteSpace(options.OmdbApiKey),
				_ => true,
			}, "Videos:OmdbApiKey must be set when Videos:Source is Omdb.")
			.Validate(options => options.Source switch
			{
				VideosSource.Omdb => options.OmdbApiUrl is not null,
				_ => true,
			}, "Videos:OmdbApiUrl must be set when Videos:Source is Omdb.")
			.ValidateOnStart();

		services.AddHttpClient<OmdbVideosService>();
		services.AddSingleton<FakeVideosService>();

		services.AddScoped<IVideosService>(provider =>
			provider.GetRequiredService<IOptions<VideosOptions>>().Value.Source switch
			{
				VideosSource.Omdb => provider.GetRequiredService<OmdbVideosService>(),
				_ => provider.GetRequiredService<FakeVideosService>(),
			});

		return services;
	}

	/// <summary>
	/// Registers <see cref="IProfilesService"/>, <see cref="IAccountService"/> and the <see cref="IImageStore"/> that keeps
	/// profile images in the folder Images:RootPath.
	/// </summary>
	public static IServiceCollection AddProfiles(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddOptions<ImagesOptions>()
			.Bind(configuration.GetSection(ImagesOptions.SectionName))
			.Validate(options => !string.IsNullOrWhiteSpace(options.RootPath), "Images:RootPath must be set.")
			.Validate(options => options.MaxBytes > 0, "Images:MaxBytes must be greater than 0.")
			.ValidateOnStart();

		services.TryAddSingleton(TimeProvider.System);
		services.AddSingleton<IImageStore, FileSystemImageStore>();
		services.AddScoped<IProfilesService, ProfilesService>();
		services.AddScoped<IAccountService, AccountService>();

		return services;
	}

	/// <summary>
	/// Registers <see cref="IShelfBooksService"/> and <see cref="IShelfVideosService"/>. Needs <see cref="AddBooks"/> and
	/// <see cref="AddVideos"/>, whose sources look up the books and videos users add.
	/// </summary>
	public static IServiceCollection AddShelves(this IServiceCollection services)
	{
		services.TryAddSingleton(TimeProvider.System);
		services.AddScoped<IShelfBooksService, ShelfBooksService>();
		services.AddScoped<IShelfVideosService, ShelfVideosService>();

		return services;
	}
}
