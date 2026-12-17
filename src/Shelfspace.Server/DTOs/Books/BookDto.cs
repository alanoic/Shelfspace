namespace Shelfspace.Server.DTOs.Books;

/// <summary>
/// A book returned by a book search.
/// </summary>
public sealed record BookDto
{
	/// <summary>
	/// Gets or initializes the book's identifier at its source: a Google Books volume id, or an Open Library
	/// edition key such as OL7353617M. Pass it to GET /api/v1/books/{id}, or to add the book to a shelf.
	/// </summary>
	public required string Id { get; init; }

	/// <summary>
	/// Gets or initializes the title.
	/// </summary>
	public string? Title { get; init; }

	/// <summary>
	/// Gets or initializes the subtitle of the book.
	/// </summary>
	public string? Subtitle { get; init; }

	/// <summary>
	/// Gets the authors of the book.
	/// </summary>
	public IReadOnlyList<string> Authors { get; init; } = [];

	/// <summary>
	/// Gets or initializes the categories.
	/// </summary>
	public IReadOnlyList<string> Categories { get; init; } = [];

	/// <summary>
	/// Gets or initializes additional information about the book.
	/// </summary>
	public string? Description { get; init; }

	/// <summary>
	/// Gets or initializes the total number of pages in the book.
	/// </summary>
	public int? PageCount { get; init; }

	/// <summary>
	/// Gets or initializes the language associated with the book.
	/// </summary>
	public string? Language { get; init; }

	/// <summary>
	/// Gets or initializes the International Standard Book Number (ISBN-10).
	/// </summary>
	public string? Isbn10 { get; init; }

	/// <summary>
	/// Gets or initializes the International Standard Book Number (ISBN-13).
	/// </summary>
	public string? Isbn13 { get; init; }

	/// <summary>
	/// Gets or initializes the publisher of the book.
	/// </summary>
	public string? Publisher { get; init; }

	/// <summary>
	/// The publication date as the source gives it: a year, a year and month, or a full date.
	/// </summary>
	public string? PublishedDate { get; init; }

	/// <summary>
	/// Gets or initializes the URL of the small thumbnail.
	/// </summary>
	public string? SmallThumbnail { get; init; }

	/// <summary>
	/// Gets or initializes the thumbnail URL for the book.
	/// </summary>
	public string? Thumbnail { get; init; }
}
