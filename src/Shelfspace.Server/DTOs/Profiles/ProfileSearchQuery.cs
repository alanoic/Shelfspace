using System.ComponentModel.DataAnnotations;

namespace Shelfspace.Server.DTOs.Profiles;

/// <summary>
/// Query string parameters for finding profiles.
/// </summary>
public sealed record ProfileSearchQuery : IValidatableObject
{
	/// <summary>
	/// The most characters in a search.
	/// </summary>
	public const int MaxLength = 100;

	/// <summary>
	/// The most profiles on a page.
	/// </summary>
	public const int MaxPageSize = 50;

	/// <summary>
	/// Text to find in the username or display name, ignoring case.
	/// </summary>
	[StringLength(MaxLength)]
	public string? Query { get; init; }

	/// <summary>
	/// The page to return, starting at 1.
	/// </summary>
	[Range(1, 100_000)]
	public int Page { get; init; } = 1;

	/// <summary>
	/// The most profiles on a page, from 1 to 50.
	/// </summary>
	[Range(1, MaxPageSize)]
	public int PageSize { get; init; } = 20;

	/// <summary>
	/// Validates that there is something to search for.
	/// </summary>
	/// <param name="validationContext">The context information for validating the query.</param>
	/// <returns>The validation errors, if any.</returns>
	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (string.IsNullOrWhiteSpace(Query))
		{
			yield return new ValidationResult("query is required.", [nameof(Query)]);
		}
	}
}
