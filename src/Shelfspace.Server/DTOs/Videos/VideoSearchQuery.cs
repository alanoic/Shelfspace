using System.ComponentModel.DataAnnotations;

namespace Shelfspace.Server.DTOs.Videos;

/// <summary>
/// Query string parameters for searching films and shows.
/// </summary>
public sealed record VideoSearchQuery : IValidatableObject
{
	public const int MaxLength = 200;

	/// <summary>
	/// Title to search for. Required.
	/// </summary>
	[StringLength(MaxLength)]
	public string? Title { get; init; }

	/// <summary>
	/// Only return films (Movie) or only shows (Series). Both when not given.
	/// </summary>
	public VideoType? Type { get; init; }

	/// <summary>
	/// Only return videos from this year.
	/// </summary>
	[Range(1870, 2200)]
	public int? Year { get; init; }

	/// <summary>
	/// The page of results, starting at 1. A page holds up to 10 videos.
	/// </summary>
	[Range(1, 100)]
	public int Page { get; init; } = 1;

	/// <summary>
	/// Gets a value indicating whether a title to search for is given.
	/// </summary>
	internal bool HasTitle => !string.IsNullOrWhiteSpace(Title);

	/// <summary>
	/// Validates that a title is given.
	/// </summary>
	/// <param name="validationContext">The context information for validating the search query.</param>
	/// <returns>A validation result when the title is missing.</returns>
	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (!HasTitle)
		{
			yield return new ValidationResult("The search parameter title must be provided.", [nameof(Title)]);
		}
	}
}
