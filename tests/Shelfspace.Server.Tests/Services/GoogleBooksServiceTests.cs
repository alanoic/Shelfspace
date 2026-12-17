using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Shelfspace.Server.DTOs.Books;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Options;
using Shelfspace.Server.Services.Implementations;
using MsOptions = Microsoft.Extensions.Options.Options;

namespace Shelfspace.Server.Tests.Services;

[TestClass]
public sealed class GoogleBooksServiceTests
{
	private const string VolumesJson = """
		{
		  "totalItems": 4,
		  "items": [
			{ "id": "short1", "volumeInfo": { "title": "Shorter Book", "authors": ["Jane Austen"], "language": "en", "pageCount": 100,
			  "industryIdentifiers": [{ "type": "ISBN_10", "identifier": "1111111111" }] } },
			{ "id": "long1", "volumeInfo": { "title": "Longest Book", "authors": ["Jane Austen"], "language": "en", "pageCount": 300,
			  "industryIdentifiers": [{ "type": "ISBN_10", "identifier": "1234567890" }, { "type": "ISBN_13", "identifier": "9781234567890" }],
			  "imageLinks": { "smallThumbnail": "http://img/small", "thumbnail": "http://img/large" } } },
			{ "id": "french1", "volumeInfo": { "title": "Not English", "language": "fr", "pageCount": 500 } },
			{ "id": "nopages1", "volumeInfo": { "title": "No Pages", "language": "en", "pageCount": 0 } },
			{ "volumeInfo": { "title": "No Id", "language": "en", "pageCount": 999 } },
			{ "id": "no-volume-info" }
		  ]
		}
		""";

	[TestMethod]
	public async Task SearchBooksAsync_FiltersAndSortsByPageCount_MapsFields()
	{
		var handler = new StubHandler(HttpStatusCode.OK, VolumesJson);
		var service = CreateService(handler);

		var books = await service.SearchBooksAsync(new BookSearchQuery { Author = "Jane Austen" });

		Assert.HasCount(2, books);
		Assert.AreEqual("long1", books[0].Id);
		Assert.AreEqual("Longest Book", books[0].Title);
		Assert.AreEqual(300, books[0].PageCount);
		Assert.AreEqual("1234567890", books[0].Isbn10);
		Assert.AreEqual("9781234567890", books[0].Isbn13);
		Assert.AreEqual("http://img/large", books[0].Thumbnail);
		CollectionAssert.AreEqual(new[] { "Jane Austen" }, books[0].Authors.ToArray());
		Assert.AreEqual("Shorter Book", books[1].Title);
		Assert.IsNull(books[1].Isbn13);
	}

	[TestMethod]
	public async Task SearchBooksAsync_BuildsEscapedQueryWithKey()
	{
		var handler = new StubHandler(HttpStatusCode.OK, """{ "totalItems": 0 }""");
		var service = CreateService(handler, apiKey: "test-key");

		var books = await service.SearchBooksAsync(new BookSearchQuery { Author = "Jane Austen", Title = "Pride & \"Prejudice\"" });

		Assert.IsEmpty(books);
		var uri = handler.LastRequestUri!;
		Assert.AreEqual("www.googleapis.com", uri.Host);
		var query = Uri.UnescapeDataString(uri.Query);
		StringAssert.Contains(query, "q=inauthor:\"Jane Austen\" intitle:\"Pride & Prejudice\"&");
		StringAssert.Contains(query, "&key=test-key");
		StringAssert.Contains(query, "&langRestrict=en");
		// The ampersand in the title must not split the query string.
		StringAssert.Contains(uri.Query, "Pride%20%26%20Prejudice");
	}

	[TestMethod]
	public async Task SearchBooksAsync_StripsIsbnSeparators()
	{
		var handler = new StubHandler(HttpStatusCode.OK, """{ "totalItems": 0 }""");
		var service = CreateService(handler);

		await service.SearchBooksAsync(new BookSearchQuery { Isbn = "978-0-14-143951-8" });

		var query = Uri.UnescapeDataString(handler.LastRequestUri!.Query);
		StringAssert.Contains(query, "q=isbn:9780141439518&");
	}

	[TestMethod]
	public async Task SearchBooksAsync_NoCriteria_Throws()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, "{}"));

		await Assert.ThrowsExactlyAsync<ArgumentException>(
			() => service.SearchBooksAsync(new BookSearchQuery { Author = "  " }));
	}

	[TestMethod]
	public async Task SearchBooksAsync_ErrorStatus_ThrowsBooksSourceException()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.TooManyRequests, "{}"));

		await Assert.ThrowsExactlyAsync<BooksSourceException>(
			() => service.SearchBooksAsync(new BookSearchQuery { Title = "Hobbit" }));
	}

	[TestMethod]
	public async Task SearchBooksAsync_InvalidJson_ThrowsBooksSourceException()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, "not json"));

		await Assert.ThrowsExactlyAsync<BooksSourceException>(
			() => service.SearchBooksAsync(new BookSearchQuery { Title = "Hobbit" }));
	}

	[TestMethod]
	public void SelectBestMatches_ReturnsAtMostMaxResults()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, "{}"), maxResults: 3);
		var volumes = Enumerable.Range(1, 20)
			.Select(i => new GoogleVolume { Id = $"v{i}", VolumeInfo = new GoogleVolumeInfo { Title = $"Book {i}", Language = "en", PageCount = i } });

		var books = service.SelectBestMatches(volumes);

		CollectionAssert.AreEqual(new int?[] { 20, 19, 18 }, books.Select(b => b.PageCount).ToArray());
	}

	[TestMethod]
	public async Task GetBookAsync_Found_MapsVolumeAndRequestsVolumeUri()
	{
		var handler = new StubHandler(HttpStatusCode.OK, """
			{ "id": "zyTCAlFPjgYC", "volumeInfo": { "title": "The Google Story", "language": "en",
			  "industryIdentifiers": [{ "type": "ISBN_13", "identifier": "9780553804577" }] } }
			""");
		var service = CreateService(handler, apiKey: "test-key");

		var book = await service.GetBookAsync(" zyTCAlFPjgYC ");

		Assert.IsNotNull(book);
		Assert.AreEqual("zyTCAlFPjgYC", book.Id);
		Assert.AreEqual("The Google Story", book.Title);
		Assert.AreEqual("9780553804577", book.Isbn13);
		Assert.AreEqual("/books/v1/volumes/zyTCAlFPjgYC", handler.LastRequestUri!.AbsolutePath);
		StringAssert.Contains(handler.LastRequestUri.Query, "key=test-key");
	}

	[TestMethod]
	public async Task GetBookAsync_NotFound_ReturnsNull()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.NotFound, "{}"));

		Assert.IsNull(await service.GetBookAsync("missing"));
	}

	[TestMethod]
	public async Task GetBookAsync_ErrorStatus_ThrowsBooksSourceException()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.InternalServerError, "{}"));

		await Assert.ThrowsExactlyAsync<BooksSourceException>(() => service.GetBookAsync("abc"));
	}

	private static GoogleBooksService CreateService(StubHandler handler, string apiKey = "unused-key", int maxResults = 10)
	{
		var options = MsOptions.Create(new BooksOptions
		{
			Source = BooksSource.Google,
			GoogleBooksApiUrl = new Uri("https://www.googleapis.com/books/v1/volumes"),
			GoogleBooksApiKey = apiKey,
			MaxResults = maxResults,
		});
		return new GoogleBooksService(new HttpClient(handler), options, NullLogger<GoogleBooksService>.Instance);
	}

	private sealed class StubHandler(HttpStatusCode statusCode, string body) : HttpMessageHandler
	{
		public Uri? LastRequestUri { get; private set; }

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			LastRequestUri = request.RequestUri;
			return Task.FromResult(new HttpResponseMessage(statusCode)
			{
				Content = new StringContent(body, Encoding.UTF8, "application/json"),
			});
		}
	}
}
