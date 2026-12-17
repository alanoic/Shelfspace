using Shelfspace.Server.DTOs.Books;
using Shelfspace.Server.Services.Fake;

namespace Shelfspace.Server.Tests.Services;

[TestClass]
public sealed class FakeBooksServiceTests
{
	private readonly FakeBooksService _service = new();

	[TestMethod]
	public async Task SearchBooksAsync_ByAuthor_IsCaseInsensitivePartialMatch()
	{
		var books = await _service.SearchBooksAsync(new BookSearchQuery { Author = "  austen " });

		Assert.HasCount(1, books);
		Assert.AreEqual("Pride and Prejudice", books[0].Title);
	}

	[TestMethod]
	public async Task SearchBooksAsync_ByIsbn13_Matches()
	{
		var books = await _service.SearchBooksAsync(new BookSearchQuery { Isbn = "9780547928227" });

		Assert.HasCount(1, books);
		Assert.AreEqual("The Hobbit", books[0].Title);
	}

	[TestMethod]
	public async Task SearchBooksAsync_AllCriteriaMustMatch()
	{
		var books = await _service.SearchBooksAsync(new BookSearchQuery { Author = "Orwell", Title = "Hobbit" });

		Assert.IsEmpty(books);
	}

	[TestMethod]
	public async Task SearchBooksAsync_NoCriteria_Throws()
	{
		await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.SearchBooksAsync(new BookSearchQuery()));
	}

	[TestMethod]
	public async Task GetBookAsync_KnownId_ReturnsBook()
	{
		var book = await _service.GetBookAsync("fake-3");

		Assert.IsNotNull(book);
		Assert.AreEqual("The Hobbit", book.Title);
	}

	[TestMethod]
	public async Task GetBookAsync_UnknownId_ReturnsNull()
	{
		Assert.IsNull(await _service.GetBookAsync("fake-99"));
	}
}
