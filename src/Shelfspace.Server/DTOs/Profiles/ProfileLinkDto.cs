using System.ComponentModel.DataAnnotations;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.DTOs.Profiles;

/// <summary>
/// A profile's account on another site.
/// </summary>
public sealed record ProfileLinkDto
{
	/// <summary>
	/// Gets or initializes the site.
	/// </summary>
	public LinkPlatform Platform { get; init; }

	/// <summary>
	/// Gets or initializes the username or id on the site; for Website, the full URL.
	/// </summary>
	public required string Handle { get; init; }

	/// <summary>
	/// Gets or initializes the profile URL, built from the handle. <see langword="null"/> for Discord, which has no public profile pages.
	/// </summary>
	public string? Url { get; init; }
}

/// <summary>
/// An account on another site to show on the profile.
/// </summary>
public sealed record SaveProfileLinkRequest : IValidatableObject
{
	/// <summary>
	/// Gets or initializes the site.
	/// </summary>
	public LinkPlatform Platform { get; init; }

	/// <summary>
	/// Gets or initializes the username or id on the site, with or without a leading @. A pasted profile URL works too.
	/// For Mastodon use user@server; for Website, the full http or https URL.
	/// </summary>
	[Required]
	[StringLength(ProfileLinks.HandleMaxLength)]
	public required string Handle { get; init; }

	/// <summary>
	/// Validates the handle against the platform's format.
	/// </summary>
	/// <param name="validationContext">The context information for validating the link.</param>
	/// <returns>A validation result when the handle is not valid for the platform.</returns>
	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (!ProfileLinks.TryNormalize(Platform, Handle, out _))
		{
			yield return new ValidationResult($"This is not a valid {Platform} username or profile URL.", [nameof(Handle)]);
		}
	}
}
