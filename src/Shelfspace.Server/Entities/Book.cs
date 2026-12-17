using Shelfspace.Server.Options;

namespace Shelfspace.Server.Entities;

/// <summary>
/// A book edition in the shared catalogue, with the metadata copied from its source when it was first added.
/// Users who own the same edition share one row.
/// </summary>
public sealed class Book
{
	/// <summary>
	/// Gets or sets the catalogue id.
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Gets or sets the source the metadata came from.
	/// </summary>
	public BooksSource Source { get; set; }

	/// <summary>
	/// Gets or sets the book's id at <see cref="Source"/>: a Google Books volume id or an Open Library edition key.
	/// </summary>
	public required string SourceId { get; set; }

	/// <summary>
	/// Gets or sets the ISBN-13, unique across the catalogue. Books are matched on it first.
	/// </summary>
	public string? Isbn13 { get; set; }

	/// <summary>
	/// Gets or sets the ISBN-10.
	/// </summary>
	public string? Isbn10 { get; set; }

	/// <summary>
	/// Gets or sets the title.
	/// </summary>
	public string? Title { get; set; }

	/// <summary>
	/// Gets or sets the subtitle.
	/// </summary>
	public string? Subtitle { get; set; }

	/// <summary>
	/// Gets or sets the authors.
	/// </summary>
	public List<string> Authors { get; set; } = [];

	/// <summary>
	/// Gets or sets the categories.
	/// </summary>
	public List<string> Categories { get; set; } = [];

	/// <summary>
	/// Gets or sets the description.
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// Gets or sets the number of pages.
	/// </summary>
	public int? PageCount { get; set; }

	/// <summary>
	/// Gets or sets the two-letter language code.
	/// </summary>
	public string? Language { get; set; }

	/// <summary>
	/// Gets or sets the publisher.
	/// </summary>
	public string? Publisher { get; set; }

	/// <summary>
	/// Gets or sets the publication date as the source gives it.
	/// </summary>
	public string? PublishedDate { get; set; }

	/// <summary>
	/// Gets or sets the URL of the small cover image.
	/// </summary>
	public string? SmallThumbnail { get; set; }

	/// <summary>
	/// Gets or sets the URL of the cover image.
	/// </summary>
	public string? Thumbnail { get; set; }

	/// <summary>
	/// Gets or sets when the book was added to the catalogue.
	/// </summary>
	public DateTimeOffset CreatedAt { get; set; }
}
