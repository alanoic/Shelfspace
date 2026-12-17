using Microsoft.EntityFrameworkCore;
using Shelfspace.Server.Context;
using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.Entities;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Options;
using Shelfspace.Server.Services.Fake;
using Shelfspace.Server.Services.Implementations;
using MsOptions = Microsoft.Extensions.Options.Options;

namespace Shelfspace.Server.Tests.Services;

[TestClass]
public sealed class ShelfBooksServiceTests
{
	// Ids and ISBNs of FakeBooksService's catalogue.
	private const string PrideAndPrejudice = "fake-1";
	private const string Nineteen84 = "fake-2";
	private const string TheHobbit = "fake-3";
	private const string PrideAndPrejudiceIsbn13 = "9780141439518";

	private string _connectionString = null!;
	private ApplicationDbContext _context = null!;
	private ShelfBooksService _service = null!;
	private string _aliceId = null!;
	private string _bobId = null!;

	[TestInitialize]
	public async Task InitializeAsync()
	{
		_connectionString = await PostgresDatabase.CreateAsync();
		_context = PostgresDatabase.CreateContext(_connectionString);
		_aliceId = await PostgresDatabase.AddUserAsync(_context, "alice");
		_bobId = await PostgresDatabase.AddUserAsync(_context, "bob");
		_service = CreateService(_context);
	}

	[TestCleanup]
	public async Task CleanupAsync() => await _context.DisposeAsync();

	[TestMethod]
	public async Task AddBookAsync_NewBook_AddsCatalogueRowAndShelfItem()
	{
		var added = await _service.AddBookAsync(_aliceId, new AddShelfBookRequest
		{
			BookId = PrideAndPrejudice,
			Status = ProgressStatus.Finished,
			Format = CopyFormat.Digital,
			Rating = 9,
			Notes = "Loved it",
		});

		Assert.IsNotNull(added);
		Assert.AreEqual("Pride and Prejudice", added.Book.Title);
		Assert.AreEqual(PrideAndPrejudice, added.Book.Id);
		Assert.AreEqual(ProgressStatus.Finished, added.Status);
		Assert.AreEqual(9, added.Rating);

		await using var check = PostgresDatabase.CreateContext(_connectionString);
		var book = await check.Books.SingleAsync();
		Assert.AreEqual(BooksSource.Fake, book.Source);
		Assert.AreEqual(PrideAndPrejudiceIsbn13, book.Isbn13);
		Assert.AreEqual("Loved it", (await check.UserBooks.SingleAsync()).Notes);
	}

	[TestMethod]
	public async Task AddBookAsync_TwoUsersSameBook_ShareOneCatalogueRow()
	{
		await _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = TheHobbit });
		await _service.AddBookAsync(_bobId, new AddShelfBookRequest { BookId = TheHobbit });

		Assert.AreEqual(1, await _context.Books.CountAsync());
		Assert.AreEqual(2, await _context.UserBooks.CountAsync());
	}

	[TestMethod]
	public async Task AddBookAsync_SameIsbnFromAnotherSource_MatchesTheExistingRow()
	{
		var existing = new Book
		{
			Id = Guid.CreateVersion7(),
			Source = BooksSource.Google,
			SourceId = "google-volume",
			Isbn13 = PrideAndPrejudiceIsbn13,
			Title = "Pride and Prejudice (Google)",
		};
		_context.Books.Add(existing);
		await _context.SaveChangesAsync();

		var added = await _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = PrideAndPrejudice });

		Assert.IsNotNull(added);
		Assert.AreEqual("Pride and Prejudice (Google)", added.Book.Title);
		Assert.AreEqual(1, await _context.Books.CountAsync());
	}

	[TestMethod]
	public async Task AddBookAsync_AlreadyOnShelf_Throws()
	{
		await _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = Nineteen84 });

		await Assert.ThrowsExactlyAsync<AlreadyOnShelfException>(
			() => _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = Nineteen84 }));
	}

	[TestMethod]
	public async Task AddBookAsync_UnknownBook_ReturnsNull()
	{
		Assert.IsNull(await _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = "fake-99" }));
		Assert.AreEqual(0, await _context.Books.CountAsync());
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(11)]
	public async Task AddBookAsync_RatingOutOfRange_Throws(int rating)
	{
		await Assert.ThrowsExactlyAsync<ArgumentException>(
			() => _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = TheHobbit, Rating = rating }));
	}

	[TestMethod]
	public async Task AddBookAsync_FinishedBeforeStarted_Throws()
	{
		await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.AddBookAsync(_aliceId, new AddShelfBookRequest
		{
			BookId = TheHobbit,
			StartedOn = new DateOnly(2026, 5, 2),
			FinishedOn = new DateOnly(2026, 5, 1),
		}));
	}

	[TestMethod]
	public async Task GetBooksAsync_FiltersByStatusAndPagesNewestFirst()
	{
		await _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = PrideAndPrejudice, Status = ProgressStatus.Finished });
		await _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = Nineteen84, Status = ProgressStatus.InProgress });
		await _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = TheHobbit, Status = ProgressStatus.Finished });
		await _service.AddBookAsync(_bobId, new AddShelfBookRequest { BookId = Nineteen84, Status = ProgressStatus.Finished });

		var finished = await _service.GetBooksAsync(_aliceId, new ShelfQuery { Status = ProgressStatus.Finished });
		var secondPage = await _service.GetBooksAsync(_aliceId, new ShelfQuery { Page = 2, PageSize = 2 });

		CollectionAssert.AreEqual(new[] { "The Hobbit", "Pride and Prejudice" }, finished.Items.Select(b => b.Book.Title).ToArray());
		Assert.AreEqual(2, finished.TotalCount);
		Assert.HasCount(1, secondPage.Items);
		Assert.AreEqual("Pride and Prejudice", secondPage.Items[0].Book.Title);
		Assert.AreEqual(2, secondPage.Page);
		Assert.AreEqual(2, secondPage.PageSize);
		Assert.AreEqual(3, secondPage.TotalCount);
	}

	[TestMethod]
	public async Task GetBooksAsync_PastTheLastPage_ReturnsEmptyItemsWithTotal()
	{
		await _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = TheHobbit });

		var page = await _service.GetBooksAsync(_aliceId, new ShelfQuery { Page = 2, PageSize = 1 });

		Assert.IsEmpty(page.Items);
		Assert.AreEqual(1, page.TotalCount);
	}

	[TestMethod]
	public async Task GetBooksByUsernameAsync_LeavesOutNotes()
	{
		var profiles = ProfilesServiceTests.CreateService(_context, Path.GetTempPath());
		await profiles.SaveProfileAsync(_aliceId, new SaveProfileRequest { Username = "alice" });
		await _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = TheHobbit, Notes = "Private" });

		var books = await _service.GetBooksByUsernameAsync("Alice", new ShelfQuery());

		Assert.IsNotNull(books);
		Assert.HasCount(1, books.Items);
		Assert.AreEqual(1, books.TotalCount);
		Assert.IsNull(books.Items[0].Notes);
		Assert.IsNull(await _service.GetBooksByUsernameAsync("nobody", new ShelfQuery()));
	}

	[TestMethod]
	public async Task UpdateBookAsync_ReplacesFields_OnlyForTheOwner()
	{
		var added = await _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = TheHobbit, Rating = 5, Notes = "Hmm" });
		var request = new UpdateShelfItemRequest { Status = ProgressStatus.Abandoned, Format = CopyFormat.Digital };

		var notMine = await _service.UpdateBookAsync(_bobId, added!.Id, request);
		var updated = await _service.UpdateBookAsync(_aliceId, added.Id, request);

		Assert.IsNull(notMine);
		Assert.IsNotNull(updated);
		Assert.AreEqual(ProgressStatus.Abandoned, updated.Status);
		Assert.AreEqual(CopyFormat.Digital, updated.Format);
		Assert.IsNull(updated.Rating);
		Assert.IsNull(updated.Notes);
	}

	[TestMethod]
	public async Task RemoveBookAsync_RemovesShelfItem_KeepsCatalogueRow()
	{
		var added = await _service.AddBookAsync(_aliceId, new AddShelfBookRequest { BookId = TheHobbit });

		Assert.IsFalse(await _service.RemoveBookAsync(_bobId, added!.Id));
		Assert.IsTrue(await _service.RemoveBookAsync(_aliceId, added.Id));

		Assert.IsNull(await _service.GetBookAsync(_aliceId, added.Id));
		Assert.AreEqual(1, await _context.Books.CountAsync());
	}

	internal static ShelfBooksService CreateService(ApplicationDbContext context) =>
		new(context, new FakeBooksService(), MsOptions.Create(new BooksOptions { Source = BooksSource.Fake }), TimeProvider.System);
}
