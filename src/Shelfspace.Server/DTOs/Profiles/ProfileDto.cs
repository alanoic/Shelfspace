namespace Shelfspace.Server.DTOs.Profiles;

/// <summary>
/// A user's public profile.
/// </summary>
public sealed record ProfileDto
{
	/// <summary>
	/// Gets or initializes the public handle, used in profile URLs.
	/// </summary>
	public required string Username { get; init; }

	/// <summary>
	/// Gets or initializes the name shown on the profile.
	/// </summary>
	public string? DisplayName { get; init; }

	/// <summary>
	/// Gets or initializes the free text about the user.
	/// </summary>
	public string? Bio { get; init; }

	/// <summary>
	/// Gets or initializes the URL of the profile image, or <see langword="null"/> when there is none.
	/// The URL changes whenever the image does, so it can be cached.
	/// </summary>
	public string? AvatarUrl { get; init; }

	/// <summary>
	/// Gets or initializes the links to the user's pages on other sites, in display order.
	/// </summary>
	public IReadOnlyList<ProfileLinkDto> Links { get; init; } = [];

	/// <summary>
	/// Gets or initializes when the profile was created.
	/// </summary>
	public DateTimeOffset CreatedAt { get; init; }
}
