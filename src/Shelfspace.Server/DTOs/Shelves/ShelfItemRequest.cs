using System.ComponentModel.DataAnnotations;
using Shelfspace.Server.Controllers;
using Shelfspace.Server.Entities;

namespace Shelfspace.Server.DTOs.Shelves;

/// <summary>
/// The fields a user sets on a book or video they own.
/// </summary>
public abstract record ShelfItemRequest : IValidatableObject
{
	/// <summary>
	/// Gets or initializes how far the user has got. Defaults to NotStarted.
	/// </summary>
	[EnumDataType(typeof(ProgressStatus))]
	public ProgressStatus Status { get; init; }

	/// <summary>
	/// Gets or initializes whether the copy is physical or digital. Defaults to Physical.
	/// </summary>
	[EnumDataType(typeof(CopyFormat))]
	public CopyFormat Format { get; init; }

	/// <summary>
	/// Gets or initializes the user's rating from 1 to 10, if any.
	/// </summary>
	[Range(ShelfItem.MinRating, ShelfItem.MaxRating)]
	public int? Rating { get; init; }

	/// <summary>
	/// Gets or initializes the user's private notes. They are not shown on the public profile.
	/// </summary>
	[StringLength(ShelfItem.NotesMaxLength)]
	public string? Notes { get; init; }

	/// <summary>
	/// Gets or initializes the day the user started.
	/// </summary>
	public DateOnly? StartedOn { get; init; }

	/// <summary>
	/// Gets or initializes the day the user finished; not before <see cref="StartedOn"/>.
	/// </summary>
	public DateOnly? FinishedOn { get; init; }

	/// <summary>
	/// Validates that the user did not finish before they started.
	/// </summary>
	/// <param name="validationContext">The context information for validating the request.</param>
	/// <returns>A validation result when the finish day is before the start day.</returns>
	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (StartedOn is { } started && FinishedOn is { } finished && finished < started)
		{
			yield return new ValidationResult("finishedOn cannot be before startedOn.", [nameof(FinishedOn)]);
		}
	}
}

/// <summary>
/// Adds a book to the signed-in user's shelf.
/// </summary>
public sealed record AddShelfBookRequest : ShelfItemRequest
{
	/// <summary>
	/// Gets or initializes the book's id from a book search result.
	/// </summary>
	[Required]
	[RegularExpression(BooksController.BookIdPattern, ErrorMessage = "bookId must be a book id from a search result.")]
	public required string BookId { get; init; }
}

/// <summary>
/// Adds a film or show to the signed-in user's shelf.
/// </summary>
public sealed record AddShelfVideoRequest : ShelfItemRequest
{
	/// <summary>
	/// Gets or initializes the IMDb identifier, such as tt0076759.
	/// </summary>
	[Required]
	[RegularExpression(VideosController.ImdbIdPattern, ErrorMessage = "videoId must look like tt0076759.")]
	public required string VideoId { get; init; }
}

/// <summary>
/// Replaces the user's fields on a book or video on their shelf.
/// </summary>
public sealed record UpdateShelfItemRequest : ShelfItemRequest;
