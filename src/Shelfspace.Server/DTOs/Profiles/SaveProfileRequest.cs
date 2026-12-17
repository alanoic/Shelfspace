using System.ComponentModel.DataAnnotations;
using Shelfspace.Server.Entities;

namespace Shelfspace.Server.DTOs.Profiles;

/// <summary>
/// The profile fields the signed-in user sets. Creates the profile the first time.
/// </summary>
public sealed record SaveProfileRequest : IValidatableObject
{
	/// <summary>
	/// The pattern of a username: 3 to 30 letters, digits, dots, dashes or underscores.
	/// </summary>
	public const string UsernamePattern = "^[A-Za-z0-9._-]{3,30}$";

	/// <summary>
	/// The most links a profile can have.
	/// </summary>
	public const int MaxLinks = 10;

	/// <summary>
	/// Gets or initializes the public handle, unique ignoring case: 3 to 30 letters, digits, dots, dashes or underscores.
	/// Required when the profile is created. The username can never change after that, so on later saves leave it
	/// out or send the current one exactly.
	/// </summary>
	[RegularExpression(UsernamePattern, ErrorMessage = "The username must be 3 to 30 letters, digits, dots, dashes or underscores.")]
	public string? Username { get; init; }

	/// <summary>
	/// Gets or initializes the name shown on the profile.
	/// </summary>
	[StringLength(UserProfile.DisplayNameMaxLength)]
	public string? DisplayName { get; init; }

	/// <summary>
	/// Gets or initializes the free text about the user.
	/// </summary>
	[StringLength(UserProfile.BioMaxLength)]
	public string? Bio { get; init; }

	/// <summary>
	/// Gets or initializes the user's accounts on other sites, in display order, at most one per platform.
	/// Replaces the current links.
	/// </summary>
	[MaxLength(MaxLinks)]
	public IReadOnlyList<SaveProfileLinkRequest> Links { get; init; } = [];

	/// <summary>
	/// Validates that no platform is linked twice.
	/// </summary>
	/// <param name="validationContext">The context information for validating the request.</param>
	/// <returns>A validation result when a platform appears more than once.</returns>
	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		var repeated = Links.GroupBy(link => link.Platform).Where(group => group.Count() > 1).Select(group => group.Key).ToList();
		if (repeated.Count > 0)
		{
			yield return new ValidationResult($"Each platform can be linked once; repeated: {string.Join(", ", repeated)}.", [nameof(Links)]);
		}
	}
}
