using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.Exceptions;

namespace Shelfspace.Server.Services;

/// <summary>
/// Reads and changes the books users own.
/// </summary>
public interface IShelfBooksService
{
	/// <summary>
	/// Lists one page of a user's books, newest first, with how many there are in all.
	/// </summary>
	/// <exception cref="ArgumentException">No user id was given.</exception>
	Task<ShelfPage<ShelfBookDto>> GetBooksAsync(string userId, ShelfQuery query, CancellationToken cancellationToken = default);

	/// <summary>
	/// Lists one page of the books of the profile with a username, newest first, without the owner's private notes.
	/// </summary>
	/// <returns>The page, or <see langword="null"/> when no profile has that username.</returns>
	/// <exception cref="ArgumentException">No username was given.</exception>
	Task<ShelfPage<ShelfBookDto>?> GetBooksByUsernameAsync(string username, ShelfQuery query, CancellationToken cancellationToken = default);

	/// <summary>
	/// Gets one of a user's books.
	/// </summary>
	/// <returns>The book, or <see langword="null"/> when the user has no shelf item with that id.</returns>
	Task<ShelfBookDto?> GetBookAsync(string userId, Guid id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Adds a book to a user's shelf. The book is looked up at the book source and matched to the catalogue by
	/// ISBN-13 first, then by its source id; a book new to Shelfspace is added to the catalogue.
	/// </summary>
	/// <returns>The new shelf item, or <see langword="null"/> when the book source has no book with that id.</returns>
	/// <exception cref="ArgumentException">No user id or book id was given.</exception>
	/// <exception cref="AlreadyOnShelfException">The user already has this book.</exception>
	/// <exception cref="BooksSourceException">The book source could not be reached.</exception>
	Task<ShelfBookDto?> AddBookAsync(string userId, AddShelfBookRequest request, CancellationToken cancellationToken = default);

	/// <summary>
	/// Replaces the user's fields on one of their books.
	/// </summary>
	/// <returns>The changed item, or <see langword="null"/> when the user has no shelf item with that id.</returns>
	Task<ShelfBookDto?> UpdateBookAsync(string userId, Guid id, UpdateShelfItemRequest request, CancellationToken cancellationToken = default);

	/// <summary>
	/// Removes a book from a user's shelf. The book stays in the catalogue.
	/// </summary>
	/// <returns><see langword="false"/> when the user has no shelf item with that id.</returns>
	Task<bool> RemoveBookAsync(string userId, Guid id, CancellationToken cancellationToken = default);
}
