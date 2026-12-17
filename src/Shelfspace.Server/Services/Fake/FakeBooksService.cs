using Shelfspace.Server.DTOs.Books;

namespace Shelfspace.Server.Services.Fake;

/// <summary>
/// Searches a small built-in catalogue, for development and tests without a Google Books API key.
/// </summary>
public sealed class FakeBooksService : IBooksService
{
	/// <summary>
	/// Gets the collection of sample books.
	/// </summary>
	private static readonly IReadOnlyList<BookDto> Books =
	[
		new()
		{
			Id = "fake-1",
			Title = "Pride and Prejudice",
			Subtitle = "This is the subtitle for Pride and Prejudice",
			Authors = ["Jane Austen"],
			Categories = ["Fiction", "Romance"],
			Description = "The story of Elizabeth Bennet and her family.",
			PageCount = 432,
			Language = "en",
			Isbn10 = "0141439513",
			Isbn13 = "9780141439518",
			Publisher = "Penguin Classics",
			PublishedDate = "2002",
		},
		new()
		{
			Id = "fake-2",
			Title = "1984",
			Subtitle = "This is the subtitle for 1984",
			Authors = ["George Orwell"],
			Categories = ["Fiction", "Dystopian"],
			Description = "A novel about surveillance and totalitarianism.",
			PageCount = 328,
			Language = "en",
			Isbn10 = "0451524934",
			Isbn13 = "9780451524935",
			Publisher = "Signet Classics",
			PublishedDate = "1950",
		},
		new()
		{
			Id = "fake-3",
			Title = "The Hobbit",
			Subtitle = "This is the subtitle for The Hobbit",
			Authors = ["J. R. R. Tolkien"],
			Categories = ["Fantasy", "Adventure"],
			Description = "Bilbo Baggins sets out on an unexpected journey.",
			PageCount = 310,
			Language = "en",
			Isbn10 = "054792822X",
			Isbn13 = "9780547928227",
			Publisher = "Mariner Books",
			PublishedDate = "2012",
		},
	];

	/// <inheritdoc/>
	public Task<IReadOnlyList<BookDto>> SearchBooksAsync(BookSearchQuery query, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(query);
		if (!query.HasAnyCriteria)
		{
			throw new ArgumentException("At least one search parameter (author, title, isbn) must be provided.", nameof(query));
		}

		var author = query.Author?.Trim();
		var title = query.Title?.Trim();
		var isbn = query.Isbn?.Trim();

		IReadOnlyList<BookDto> matches = [.. Books
			.Where(book => string.IsNullOrEmpty(author)
				|| book.Authors.Any(name => name.Contains(author, StringComparison.OrdinalIgnoreCase)))
			.Where(book => string.IsNullOrEmpty(title)
				|| (book.Title?.Contains(title, StringComparison.OrdinalIgnoreCase) ?? false))
			.Where(book => string.IsNullOrEmpty(isbn)
				|| new[] { book.Isbn10, book.Isbn13 }.Any(value => value?.Contains(isbn, StringComparison.OrdinalIgnoreCase) ?? false))];

		return Task.FromResult(matches);
	}

	/// <inheritdoc/>
	public Task<BookDto?> GetBookAsync(string id, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(id);

		var trimmed = id.Trim();
		return Task.FromResult(Books.FirstOrDefault(book => string.Equals(book.Id, trimmed, StringComparison.OrdinalIgnoreCase)));
	}
}
