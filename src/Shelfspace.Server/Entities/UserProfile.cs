namespace Shelfspace.Server.Entities;

/// <summary>
/// The public profile of a user, one per Identity user.
/// </summary>
public sealed class UserProfile
{
	/// <summary>
	/// The most characters in a username.
	/// </summary>
	public const int UsernameMaxLength = 30;

	/// <summary>
	/// The most characters in a display name.
	/// </summary>
	public const int DisplayNameMaxLength = 100;

	/// <summary>
	/// The most characters in a bio.
	/// </summary>
	public const int BioMaxLength = 1000;

	/// <summary>
	/// Gets or sets the Identity user's id; also the primary key.
	/// </summary>
	public required string UserId { get; set; }

	/// <summary>
	/// Gets or sets the public handle, as the user typed it.
	/// </summary>
	public required string Username { get; set; }

	/// <summary>
	/// Gets or sets the username in upper case, unique across profiles so usernames differ by more than case.
	/// </summary>
	public required string NormalizedUsername { get; set; }

	/// <summary>
	/// Gets or sets the name shown on the profile.
	/// </summary>
	public string? DisplayName { get; set; }

	/// <summary>
	/// Gets or sets the free text about the user.
	/// </summary>
	public string? Bio { get; set; }

	/// <summary>
	/// Gets or sets the links to the user's pages on other sites, in display order. Stored as JSON.
	/// </summary>
	public List<ProfileLink> Links { get; set; } = [];

	/// <summary>
	/// Gets or sets the key of the profile image in the image store, or <see langword="null"/> when there is none.
	/// </summary>
	public string? AvatarKey { get; set; }

	/// <summary>
	/// Gets or sets when the profile was created.
	/// </summary>
	public DateTimeOffset CreatedAt { get; set; }

	/// <summary>
	/// Gets or sets when the profile or its image last changed.
	/// </summary>
	public DateTimeOffset UpdatedAt { get; set; }
}
