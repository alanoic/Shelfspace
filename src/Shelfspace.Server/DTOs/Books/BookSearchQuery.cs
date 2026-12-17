using System.ComponentModel.DataAnnotations;

namespace Shelfspace.Server.DTOs.Books;

/// <summary>
/// Query string parameters for searching books. At least one of them must be given.
/// </summary>
public sealed record BookSearchQuery : IValidatableObject
{
	public const int MaxLength = 200;

	/// <summary>
	/// Author name to search for.
	/// </summary>
	[StringLength(MaxLength)]
	public string? Author { get; init; }

	/// <summary>
	/// Book title to search for.
	/// </summary>
	[StringLength(MaxLength)]
	public string? Title { get; init; }

	/// <summary>
	/// ISBN-10 or ISBN-13 to search for.
	/// </summary>
	[StringLength(MaxLength)]
	public string? Isbn { get; init; }

	/// <summary>
	/// Gets a value indicating whether at least one book search criterion is specified.
	/// </summary>
	internal bool HasAnyCriteria => !string.IsNullOrWhiteSpace(Author) || !string.IsNullOrWhiteSpace(Title) || !string.IsNullOrWhiteSpace(Isbn);

	/// <summary>
	/// Validates that at least one search criterion is provided.
	/// </summary>
	/// <param name="validationContext">The context information for validating the search query.</param>
	/// <returns>A collection of validation results describing the search criteria that are missing.</returns>
	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (!HasAnyCriteria)
		{
			yield return new ValidationResult(
				"At least one search parameter (author, title, isbn) must be provided.",
				[nameof(Author), nameof(Title), nameof(Isbn)]);
		}
	}
}
