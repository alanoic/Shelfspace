namespace Shelfspace.Server.DTOs.Profiles;

/// <summary>
/// A profile as shown in search results.
/// </summary>
public sealed record ProfileSummaryDto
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
	/// Gets or initializes the URL of the profile image, or <see langword="null"/> when there is none.
	/// </summary>
	public string? AvatarUrl { get; init; }

	/// <summary>
	/// Gets or initializes how many books are on the profile's shelf.
	/// </summary>
	public int BookCount { get; init; }

	/// <summary>
	/// Gets or initializes how many films and shows are on the profile's shelf.
	/// </summary>
	public int VideoCount { get; init; }
}
