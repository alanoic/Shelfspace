using Shelfspace.Server.DTOs.Books;
using Shelfspace.Server.DTOs.Videos;

namespace Shelfspace.Server.DTOs.Shelves;

/// <summary>
/// The user's fields on a book or video they own.
/// </summary>
public abstract record ShelfItemDto
{
	/// <summary>
	/// Gets or initializes the shelf item's id.
	/// </summary>
	public Guid Id { get; init; }

	/// <summary>
	/// Gets or initializes how far the user has got.
	/// </summary>
	public ProgressStatus Status { get; init; }

	/// <summary>
	/// Gets or initializes whether the copy is physical or digital.
	/// </summary>
	public CopyFormat Format { get; init; }

	/// <summary>
	/// Gets or initializes the user's rating from 1 to 10, if any.
	/// </summary>
	public int? Rating { get; init; }

	/// <summary>
	/// Gets or initializes the user's private notes. Always <see langword="null"/> on a public profile.
	/// </summary>
	public string? Notes { get; init; }

	/// <summary>
	/// Gets or initializes the day the user started.
	/// </summary>
	public DateOnly? StartedOn { get; init; }

	/// <summary>
	/// Gets or initializes the day the user finished.
	/// </summary>
	public DateOnly? FinishedOn { get; init; }

	/// <summary>
	/// Gets or initializes when the item was added to the shelf.
	/// </summary>
	public DateTimeOffset AddedAt { get; init; }

	/// <summary>
	/// Gets or initializes when the item last changed.
	/// </summary>
	public DateTimeOffset UpdatedAt { get; init; }
}

/// <summary>
/// A book on a user's shelf.
/// </summary>
public sealed record ShelfBookDto : ShelfItemDto
{
	/// <summary>
	/// Gets or initializes the book, as stored when it was first added to Shelfspace.
	/// </summary>
	public required BookDto Book { get; init; }
}

/// <summary>
/// A film or show on a user's shelf.
/// </summary>
public sealed record ShelfVideoDto : ShelfItemDto
{
	/// <summary>
	/// Gets or initializes the film or show, as stored when it was first added to Shelfspace.
	/// </summary>
	public required VideoDto Video { get; init; }
}
