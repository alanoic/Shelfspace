using Shelfspace.Server.DTOs.Books;
using Shelfspace.Server.Exceptions;

namespace Shelfspace.Server.Services;

public interface IBooksService
{
	/// <summary>
	/// Searches for books matching every given criterion.
	/// </summary>
	/// <exception cref="ArgumentException">No search criteria were given.</exception>
	/// <exception cref="BooksSourceException">The book source could not be reached or answered with an error.</exception>
	Task<IReadOnlyList<BookDto>> SearchBooksAsync(BookSearchQuery query, CancellationToken cancellationToken = default);

	/// <summary>
	/// Gets the details of a book by its identifier at the source (<see cref="BookDto.Id"/>).
	/// </summary>
	/// <returns>The book, or <see langword="null"/> when no book has that identifier.</returns>
	/// <exception cref="ArgumentException">No identifier was given.</exception>
	/// <exception cref="BooksSourceException">The book source could not be reached or answered with an error.</exception>
	Task<BookDto?> GetBookAsync(string id, CancellationToken cancellationToken = default);
}
