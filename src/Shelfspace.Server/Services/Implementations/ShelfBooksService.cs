using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Shelfspace.Server.Context;
using Shelfspace.Server.DTOs.Books;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.Entities;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Options;

namespace Shelfspace.Server.Services.Implementations;

/// <summary>
/// Stores the books users own, over the shared book catalogue.
/// </summary>
public sealed class ShelfBooksService(
	ApplicationDbContext dbContext,
	IBooksService booksService,
	IOptions<BooksOptions> options,
	TimeProvider timeProvider) : IShelfBooksService
{
	private readonly BooksOptions _options = options.Value;

	/// <inheritdoc/>
	public async Task<ShelfPage<ShelfBookDto>> GetBooksAsync(string userId, ShelfQuery query, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);

		return await ListAsync(userId, query, includeNotes: true, cancellationToken);
	}

	/// <inheritdoc/>
	public async Task<ShelfPage<ShelfBookDto>?> GetBooksByUsernameAsync(string username, ShelfQuery query, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(username);

		var normalized = ProfilesService.Normalize(username);
		var userId = await dbContext.Profiles
			.Where(p => p.NormalizedUsername == normalized)
			.Select(p => p.UserId)
			.FirstOrDefaultAsync(cancellationToken);
		return userId is null ? null : await ListAsync(userId, query, includeNotes: false, cancellationToken);
	}

	/// <inheritdoc/>
	public async Task<ShelfBookDto?> GetBookAsync(string userId, Guid id, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);

		var item = await dbContext.UserBooks.AsNoTracking()
			.Include(ub => ub.Book)
			.FirstOrDefaultAsync(ub => ub.Id == id && ub.UserId == userId, cancellationToken);
		return item is null ? null : ToDto(item, includeNotes: true);
	}

	/// <inheritdoc/>
	public async Task<ShelfBookDto?> AddBookAsync(string userId, AddShelfBookRequest request, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);
		ArgumentNullException.ThrowIfNull(request);
		if (string.IsNullOrWhiteSpace(request.BookId))
		{
			throw new ArgumentException("A book id must be given.", nameof(request));
		}
		ShelfItems.Validate(request);

		var found = await booksService.GetBookAsync(request.BookId, cancellationToken);
		if (found is null)
		{
			return null;
		}

		// A second attempt covers another request adding the same new book at the same moment.
		for (var attempt = 1; ; attempt++)
		{
			var book = await FindOrAddBookAsync(found, cancellationToken);
			var alreadyOwned = await dbContext.UserBooks
				.AnyAsync(ub => ub.UserId == userId && ub.BookId == book.Id, cancellationToken);
			if (alreadyOwned)
			{
				throw new AlreadyOnShelfException("This book is already on your shelf.");
			}

			var now = timeProvider.GetUtcNow();
			var item = new UserBook
			{
				Id = Guid.CreateVersion7(),
				UserId = userId,
				BookId = book.Id,
				Book = book,
				AddedAt = now,
			};
			ShelfItems.Apply(item, request, now);
			dbContext.UserBooks.Add(item);

			try
			{
				await dbContext.SaveChangesAsync(cancellationToken);
				return ToDto(item, includeNotes: true);
			}
			catch (DbUpdateException ex) when (attempt == 1 && ShelfItems.IsUniqueViolation(ex))
			{
				dbContext.ChangeTracker.Clear();
			}
		}
	}

	/// <inheritdoc/>
	public async Task<ShelfBookDto?> UpdateBookAsync(string userId, Guid id, UpdateShelfItemRequest request, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);
		ShelfItems.Validate(request);

		var item = await dbContext.UserBooks
			.Include(ub => ub.Book)
			.FirstOrDefaultAsync(ub => ub.Id == id && ub.UserId == userId, cancellationToken);
		if (item is null)
		{
			return null;
		}

		ShelfItems.Apply(item, request, timeProvider.GetUtcNow());
		await dbContext.SaveChangesAsync(cancellationToken);
		return ToDto(item, includeNotes: true);
	}

	/// <inheritdoc/>
	public async Task<bool> RemoveBookAsync(string userId, Guid id, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);

		var deleted = await dbContext.UserBooks
			.Where(ub => ub.Id == id && ub.UserId == userId)
			.ExecuteDeleteAsync(cancellationToken);
		return deleted > 0;
	}

	private Task<ShelfPage<ShelfBookDto>> ListAsync(string userId, ShelfQuery query, bool includeNotes, CancellationToken cancellationToken) =>
		dbContext.UserBooks.AsNoTracking()
			.Include(ub => ub.Book)
			.Where(ub => ub.UserId == userId)
			.ToPageAsync(query, item => ToDto(item, includeNotes), cancellationToken);

	/// <summary>
	/// Finds the catalogue row of a book by ISBN-13, then by its id at the current source, or adds a new one (unsaved).
	/// </summary>
	/// <remarks>
	/// A book matched by ISBN keeps the source and id it was first added with, so its id may belong to a different source than the current Books:Source.
	/// </remarks>
	private async Task<Book> FindOrAddBookAsync(BookDto found, CancellationToken cancellationToken)
	{
		var isbn13 = Isbn.ToIsbn13(found.Isbn13, found.Isbn10);
		var book = isbn13 is null
			? null
			: await dbContext.Books.FirstOrDefaultAsync(b => b.Isbn13 == isbn13, cancellationToken);
		book ??= await dbContext.Books
			.FirstOrDefaultAsync(b => b.Source == _options.Source && b.SourceId == found.Id, cancellationToken);
		if (book is not null)
		{
			return book;
		}

		book = new Book
		{
			Id = Guid.CreateVersion7(),
			Source = _options.Source,
			SourceId = found.Id,
			Isbn13 = isbn13,
			Isbn10 = found.Isbn10?.Replace("-", "").Replace(" ", "") is { Length: 10 } isbn10 ? isbn10 : null,
			Title = found.Title,
			Subtitle = found.Subtitle,
			Authors = [.. found.Authors],
			Categories = [.. found.Categories],
			Description = found.Description,
			PageCount = found.PageCount,
			Language = found.Language,
			Publisher = found.Publisher,
			PublishedDate = found.PublishedDate,
			SmallThumbnail = found.SmallThumbnail,
			Thumbnail = found.Thumbnail,
			CreatedAt = timeProvider.GetUtcNow(),
		};
		dbContext.Books.Add(book);
		return book;
	}

	private static ShelfBookDto ToDto(UserBook item, bool includeNotes) => new()
	{
		Id = item.Id,
		Book = ToBookDto(item.Book!),
		Status = item.Status,
		Format = item.Format,
		Rating = item.Rating,
		Notes = includeNotes ? item.Notes : null,
		StartedOn = item.StartedOn,
		FinishedOn = item.FinishedOn,
		AddedAt = item.AddedAt,
		UpdatedAt = item.UpdatedAt,
	};

	private static BookDto ToBookDto(Book book) => new()
	{
		Id = book.SourceId,
		Title = book.Title,
		Subtitle = book.Subtitle,
		Authors = book.Authors,
		Categories = book.Categories,
		Description = book.Description,
		PageCount = book.PageCount,
		Language = book.Language,
		Isbn10 = book.Isbn10,
		Isbn13 = book.Isbn13,
		Publisher = book.Publisher,
		PublishedDate = book.PublishedDate,
		SmallThumbnail = book.SmallThumbnail,
		Thumbnail = book.Thumbnail,
	};
}
