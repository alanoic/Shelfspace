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
public sealed class OpenLibraryBooksServiceTests
{
	private const string SearchJson = """
		{
		  "numFound": 3,
		  "docs": [
			{
			  "key": "/works/OL66554W", "title": "Pride and Prejudice", "author_name": ["Jane Austen"],
			  "subject": ["Fiction", "Romance", "Courtship", "Sisters", "Families", "Marriage", "England"],
			  "number_of_pages_median": 432, "first_publish_year": 1813, "cover_i": 111,
			  "editions": { "docs": [ { "key": "/books/OL3700132M", "language": ["eng"], "publisher": ["Penguin Books"],
				"publish_date": ["2003"], "isbn": ["9780141439518", "0141439513"], "cover_i": 222 } ] }
			},
			{
			  "key": "/works/OL1W", "title": "Orgueil et préjugés", "author_name": ["Jane Austen"],
			  "editions": { "docs": [ { "key": "/books/OL2M", "language": ["fre"] } ] }
			},
			{
			  "key": "/works/OL2W", "title": "Old Edition", "author_name": ["Jane Austen"], "first_publish_year": 1813, "cover_i": 333,
			  "editions": { "docs": [ { "key": "/books/OL3M", "title": "Old Edition (Nelson)", "language": ["eng"], "publish_date": ["xxxx"] } ] }
			},
			{ "key": "/works/OL3W", "title": "No Edition" }
		  ]
		}
		""";

	[TestMethod]
	public async Task SearchBooksAsync_KeepsMatchingLanguage_MapsEditionFields()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, SearchJson));

		var books = await service.SearchBooksAsync(new BookSearchQuery { Author = "Jane Austen" });

		Assert.HasCount(2, books);
		var first = books[0];
		Assert.AreEqual("Pride and Prejudice", first.Title);
		Assert.AreEqual(432, first.PageCount);
		Assert.AreEqual("en", first.Language);
		Assert.AreEqual("0141439513", first.Isbn10);
		Assert.AreEqual("9780141439518", first.Isbn13);
		Assert.AreEqual("Penguin Books", first.Publisher);
		Assert.AreEqual("2003", first.PublishedDate);
		Assert.AreEqual("https://covers.openlibrary.org/b/id/222-M.jpg", first.Thumbnail);
		Assert.AreEqual("https://covers.openlibrary.org/b/id/222-S.jpg", first.SmallThumbnail);
		Assert.HasCount(OpenLibraryBooksService.MaxCategories, first.Categories);
		CollectionAssert.AreEqual(new[] { "Jane Austen" }, first.Authors.ToArray());
	}

	[TestMethod]
	public async Task SearchBooksAsync_UnknownEditionDate_FallsBackToWorkYearAndCover()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, SearchJson));

		var books = await service.SearchBooksAsync(new BookSearchQuery { Author = "Jane Austen" });

		var old = books[1];
		Assert.AreEqual("Old Edition (Nelson)", old.Title);
		Assert.AreEqual("1813", old.PublishedDate);
		Assert.AreEqual("https://covers.openlibrary.org/b/id/333-M.jpg", old.Thumbnail);
		Assert.IsNull(old.Isbn13);
	}

	[TestMethod]
	public async Task SearchBooksAsync_BuildsEscapedQuery()
	{
		var handler = new StubHandler(HttpStatusCode.OK, """{ "numFound": 0, "docs": [] }""");
		var service = CreateService(handler, maxResults: 5);

		var books = await service.SearchBooksAsync(new BookSearchQuery { Author = "Jane Austen", Title = "Pride & Prejudice", Isbn = "978-0-14-143951-8" });

		Assert.IsEmpty(books);
		var uri = handler.LastRequestUri!;
		Assert.AreEqual("openlibrary.org", uri.Host);
		Assert.AreEqual("/search.json", uri.AbsolutePath);
		StringAssert.Contains(uri.Query, "author=Jane%20Austen&");
		StringAssert.Contains(uri.Query, "title=Pride%20%26%20Prejudice&");
		StringAssert.Contains(uri.Query, "isbn=9780141439518&");
		StringAssert.Contains(uri.Query, "lang=en&limit=5&fields=");
		Assert.DoesNotContain("q=", uri.Query);
	}

	[TestMethod]
	public async Task SearchBooksAsync_WithoutIsbn_AsksForEditionsWithIsbn()
	{
		var handler = new StubHandler(HttpStatusCode.OK, """{ "numFound": 0, "docs": [] }""");
		var service = CreateService(handler);

		await service.SearchBooksAsync(new BookSearchQuery { Title = "Hobbit" });

		StringAssert.Contains(handler.LastRequestUri!.Query, "q=isbn%3A%2A&");
	}

	[TestMethod]
	public async Task SearchBooksAsync_NoCriteria_Throws()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, "{}"));

		await Assert.ThrowsExactlyAsync<ArgumentException>(
			() => service.SearchBooksAsync(new BookSearchQuery { Title = " " }));
	}

	[TestMethod]
	public async Task SearchBooksAsync_ErrorStatus_ThrowsBooksSourceException()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.ServiceUnavailable, "{}"));

		await Assert.ThrowsExactlyAsync<BooksSourceException>(
			() => service.SearchBooksAsync(new BookSearchQuery { Title = "Hobbit" }));
	}

	[TestMethod]
	public async Task SearchBooksAsync_InvalidJson_ThrowsBooksSourceException()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, "<html>"));

		await Assert.ThrowsExactlyAsync<BooksSourceException>(
			() => service.SearchBooksAsync(new BookSearchQuery { Title = "Hobbit" }));
	}

	[TestMethod]
	public async Task SearchBooksAsync_UsesEditionKeyAsId()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, SearchJson));

		var books = await service.SearchBooksAsync(new BookSearchQuery { Author = "Jane Austen" });

		CollectionAssert.AreEqual(new[] { "OL3700132M", "OL3M" }, books.Select(b => b.Id).ToArray());
	}

	[TestMethod]
	public async Task GetBookAsync_Found_ReturnsThatEditionAndQueriesByEditionKey()
	{
		var handler = new StubHandler(HttpStatusCode.OK, """
			{ "numFound": 1, "docs": [ { "key": "/works/OL45804W", "title": "Fantastic Mr Fox", "author_name": ["Roald Dahl"],
			  "editions": { "docs": [ { "key": "/books/OL7353617M", "title": "Fantastic Mr. Fox", "language": ["eng"],
				"isbn": ["9780140328721", "0140328726"] } ] } } ] }
			""");
		var service = CreateService(handler);

		var book = await service.GetBookAsync("OL7353617M");

		Assert.IsNotNull(book);
		Assert.AreEqual("OL7353617M", book.Id);
		Assert.AreEqual("Fantastic Mr. Fox", book.Title);
		Assert.AreEqual("9780140328721", book.Isbn13);
		Assert.AreEqual("en", book.Language);
		StringAssert.Contains(handler.LastRequestUri!.Query, "q=edition_key%3AOL7353617M&limit=1&fields=");
	}

	[TestMethod]
	public async Task GetBookAsync_NoMatchingEdition_ReturnsNull()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, """{ "numFound": 0, "docs": [] }"""));

		Assert.IsNull(await service.GetBookAsync("OL1M"));
	}

	[TestMethod]
	public async Task GetBookAsync_NotAnEditionKey_ReturnsNullWithoutRequest()
	{
		var handler = new StubHandler(HttpStatusCode.OK, "{}");
		var service = CreateService(handler);

		Assert.IsNull(await service.GetBookAsync("zyTCAlFPjgYC"));
		Assert.IsNull(handler.LastRequestUri);
	}

	[TestMethod]
	public void SelectMatches_ReturnsAtMostMaxResults()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, "{}"), maxResults: 3);
		var works = Enumerable.Range(1, 10).Select(i => new OpenLibraryWork
		{
			Title = $"Book {i}",
			Editions = new() { Docs = [new OpenLibraryEdition { Key = $"/books/OL{i}M", Language = ["eng"] }] },
		});

		var books = service.SelectMatches(works);

		CollectionAssert.AreEqual(new[] { "Book 1", "Book 2", "Book 3" }, books.Select(b => b.Title).ToArray());
	}

	[TestMethod]
	[DataRow("eng", "en")]
	[DataRow("fre", "fr")]
	[DataRow("GER", "de")]
	[DataRow("xyz", null)]
	public void ToTwoLetterLanguage_MapsMarcCodes(string code, string? expected)
	{
		Assert.AreEqual(expected, OpenLibraryBooksService.ToTwoLetterLanguage(code));
	}

	private static OpenLibraryBooksService CreateService(StubHandler handler, int maxResults = 10)
	{
		var options = MsOptions.Create(new BooksOptions
		{
			Source = BooksSource.OpenLibrary,
			OpenLibraryApiUrl = new Uri("https://openlibrary.org/search.json"),
			OpenLibraryCoversUrl = new Uri("https://covers.openlibrary.org/b/id/"),
			MaxResults = maxResults,
		});
		return new OpenLibraryBooksService(new HttpClient(handler), options, NullLogger<OpenLibraryBooksService>.Instance);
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
