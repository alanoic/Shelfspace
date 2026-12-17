using Shelfspace.Server.DTOs.Shelves;

namespace Shelfspace.Server.Entities;

/// <summary>
/// The fields a user keeps about a copy they own. <see cref="UserBook"/> and <see cref="UserVideo"/> each map
/// to their own table; this base type is not mapped on its own.
/// </summary>
public abstract class ShelfItem
{
	/// <summary>
	/// The lowest rating.
	/// </summary>
	public const int MinRating = 1;

	/// <summary>
	/// The highest rating.
	/// </summary>
	public const int MaxRating = 10;

	/// <summary>
	/// The most characters in the notes.
	/// </summary>
	public const int NotesMaxLength = 2000;

	/// <summary>
	/// Gets or sets the shelf item's id.
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Gets or sets the id of the Identity user who owns the copy.
	/// </summary>
	public required string UserId { get; set; }

	/// <summary>
	/// Gets or sets how far the user has got.
	/// </summary>
	public ProgressStatus Status { get; set; }

	/// <summary>
	/// Gets or sets whether the copy is physical or digital.
	/// </summary>
	public CopyFormat Format { get; set; }

	/// <summary>
	/// Gets or sets the user's rating from <see cref="MinRating"/> to <see cref="MaxRating"/>, if any.
	/// </summary>
	public int? Rating { get; set; }

	/// <summary>
	/// Gets or sets the user's private notes.
	/// </summary>
	public string? Notes { get; set; }

	/// <summary>
	/// Gets or sets the day the user started.
	/// </summary>
	public DateOnly? StartedOn { get; set; }

	/// <summary>
	/// Gets or sets the day the user finished.
	/// </summary>
	public DateOnly? FinishedOn { get; set; }

	/// <summary>
	/// Gets or sets when the item was added to the shelf.
	/// </summary>
	public DateTimeOffset AddedAt { get; set; }

	/// <summary>
	/// Gets or sets when the item last changed.
	/// </summary>
	public DateTimeOffset UpdatedAt { get; set; }
}

/// <summary>
/// A book edition a user owns.
/// </summary>
public sealed class UserBook : ShelfItem
{
	/// <summary>
	/// Gets or sets the catalogue id of the book.
	/// </summary>
	public Guid BookId { get; set; }

	/// <summary>
	/// Gets or sets the book.
	/// </summary>
	public Book? Book { get; set; }
}

/// <summary>
/// A film or show a user owns.
/// </summary>
public sealed class UserVideo : ShelfItem
{
	/// <summary>
	/// Gets or sets the catalogue id of the video.
	/// </summary>
	public Guid VideoId { get; set; }

	/// <summary>
	/// Gets or sets the video.
	/// </summary>
	public Video? Video { get; set; }
}
