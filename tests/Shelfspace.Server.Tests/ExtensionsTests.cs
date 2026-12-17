using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shelfspace.Server.Options;
using Shelfspace.Server.Services;
using Shelfspace.Server.Services.Fake;
using Shelfspace.Server.Services.Implementations;

namespace Shelfspace.Server.Tests;

[TestClass]
public sealed class ExtensionsTests
{
	private const string ApiUrl = "https://www.googleapis.com/books/v1/volumes";

	[TestMethod]
	public void AddBooks_FakeSourceWithoutApiKey_ResolvesFakeService()
	{
		using var provider = BuildProvider(new() { ["Books:Source"] = "Fake" });
		using var scope = provider.CreateScope();

		var service = scope.ServiceProvider.GetRequiredService<IBooksService>();

		Assert.IsInstanceOfType<FakeBooksService>(service);
	}

	[TestMethod]
	public void AddBooks_GoogleSourceWithApiKey_ResolvesGoogleService()
	{
		using var provider = BuildProvider(new()
		{
			["Books:Source"] = "Google",
			["Books:GoogleBooksApiUrl"] = ApiUrl,
			["Books:GoogleBooksApiKey"] = "test-key",
		});
		using var scope = provider.CreateScope();

		var service = scope.ServiceProvider.GetRequiredService<IBooksService>();

		Assert.IsInstanceOfType<GoogleBooksService>(service);
	}

	[TestMethod]
	public void AddBooks_GoogleSourceWithoutApiKey_FailsValidation()
	{
		using var provider = BuildProvider(new()
		{
			["Books:Source"] = "Google",
			["Books:GoogleBooksApiUrl"] = ApiUrl,
		});

		var exception = Assert.ThrowsExactly<OptionsValidationException>(
			() => provider.GetRequiredService<IOptions<BooksOptions>>().Value);

		StringAssert.Contains(exception.Message, "Books:GoogleBooksApiKey");
	}

	[TestMethod]
	public void AddBooks_OpenLibrarySourceWithoutApiKey_ResolvesOpenLibraryServiceWithUserAgent()
	{
		using var provider = BuildProvider(new()
		{
			["Books:Source"] = "OpenLibrary",
			["Books:OpenLibraryApiUrl"] = "https://openlibrary.org/search.json",
			["Books:OpenLibraryContact"] = "admin@example.org",
		});
		using var scope = provider.CreateScope();

		var service = scope.ServiceProvider.GetRequiredService<IBooksService>();

		Assert.IsInstanceOfType<OpenLibraryBooksService>(service);
		var client = provider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(OpenLibraryBooksService));
		Assert.AreEqual("Shelfspace (admin@example.org)", client.DefaultRequestHeaders.UserAgent.ToString());
	}

	[TestMethod]
	public void AddBooks_OpenLibrarySourceWithoutUrl_FailsValidation()
	{
		using var provider = BuildProvider(new() { ["Books:Source"] = "OpenLibrary" });

		var exception = Assert.ThrowsExactly<OptionsValidationException>(
			() => provider.GetRequiredService<IOptions<BooksOptions>>().Value);

		StringAssert.Contains(exception.Message, "Books:OpenLibraryApiUrl");
	}

	[TestMethod]
	public void AddVideos_FakeSourceWithoutApiKey_ResolvesFakeService()
	{
		using var provider = BuildProvider(new() { ["Videos:Source"] = "Fake" });
		using var scope = provider.CreateScope();

		var service = scope.ServiceProvider.GetRequiredService<IVideosService>();

		Assert.IsInstanceOfType<FakeVideosService>(service);
	}

	[TestMethod]
	public void AddVideos_OmdbSourceWithApiKey_ResolvesOmdbService()
	{
		using var provider = BuildProvider(new()
		{
			["Videos:Source"] = "Omdb",
			["Videos:OmdbApiUrl"] = "https://www.omdbapi.com/",
			["Videos:OmdbApiKey"] = "test-key",
		});
		using var scope = provider.CreateScope();

		var service = scope.ServiceProvider.GetRequiredService<IVideosService>();

		Assert.IsInstanceOfType<OmdbVideosService>(service);
	}

	[TestMethod]
	public void AddVideos_OmdbSourceWithoutApiKey_FailsValidation()
	{
		using var provider = BuildProvider(new()
		{
			["Videos:Source"] = "Omdb",
			["Videos:OmdbApiUrl"] = "https://www.omdbapi.com/",
		});

		var exception = Assert.ThrowsExactly<OptionsValidationException>(
			() => provider.GetRequiredService<IOptions<VideosOptions>>().Value);

		StringAssert.Contains(exception.Message, "Videos:OmdbApiKey");
	}

	private static ServiceProvider BuildProvider(Dictionary<string, string?> settings)
	{
		var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
		var services = new ServiceCollection();
		services.AddLogging(logging => logging.ClearProviders());
		services.AddBooks(configuration);
		services.AddVideos(configuration);
		return services.BuildServiceProvider();
	}
}
