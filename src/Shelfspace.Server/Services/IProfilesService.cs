using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.Exceptions;

namespace Shelfspace.Server.Services;

/// <summary>
/// Reads and changes user profiles and their images.
/// </summary>
public interface IProfilesService
{
	/// <summary>
	/// Gets the profile of a user.
	/// </summary>
	/// <returns>The profile, or <see langword="null"/> when the user has not created one yet.</returns>
	/// <exception cref="ArgumentException">No user id was given.</exception>
	Task<ProfileDto?> GetProfileAsync(string userId, CancellationToken cancellationToken = default);

	/// <summary>
	/// Gets a profile by its username, ignoring case.
	/// </summary>
	/// <returns>The profile, or <see langword="null"/> when no profile has that username.</returns>
	/// <exception cref="ArgumentException">No username was given.</exception>
	Task<ProfileDto?> GetProfileByUsernameAsync(string username, CancellationToken cancellationToken = default);

	/// <summary>
	/// Finds profiles whose username or display name contains the query, ignoring case.
	/// An exact username comes first, then usernames that start with the query, then the rest by username.
	/// </summary>
	/// <returns>One page of matching profiles with the total count; empty when nothing matches.</returns>
	/// <exception cref="ArgumentException">The query is blank, or the page or page size is out of range.</exception>
	Task<ProfilePage> SearchProfilesAsync(ProfileSearchQuery query, CancellationToken cancellationToken = default);

	/// <summary>
	/// Creates the user's profile, or replaces its fields when it exists. The username is set once, on creation.
	/// </summary>
	/// <returns>The saved profile.</returns>
	/// <exception cref="ArgumentException">No user id was given, a field is invalid, or a new profile has no username.</exception>
	/// <exception cref="UsernameTakenException">Another profile has the username.</exception>
	/// <exception cref="UsernameChangeException">The profile exists and the request names a different username.</exception>
	Task<ProfileDto> SaveProfileAsync(string userId, SaveProfileRequest request, CancellationToken cancellationToken = default);

	/// <summary>
	/// Replaces the user's profile image.
	/// </summary>
	/// <param name="userId">The user's id.</param>
	/// <param name="content">A PNG, JPEG or WebP image no larger than Images:MaxBytes.</param>
	/// <param name="cancellationToken">Cancels the change.</param>
	/// <returns>The profile with its new image, or <see langword="null"/> when the user has no profile.</returns>
	/// <exception cref="ArgumentException">The image is empty, too large, or not a PNG, JPEG or WebP image.</exception>
	Task<ProfileDto?> SetAvatarAsync(string userId, Stream content, CancellationToken cancellationToken = default);

	/// <summary>
	/// Removes the user's profile image.
	/// </summary>
	/// <returns><see langword="false"/> when the user has no profile.</returns>
	Task<bool> RemoveAvatarAsync(string userId, CancellationToken cancellationToken = default);

	/// <summary>
	/// Opens the profile image of a username.
	/// </summary>
	/// <returns>The image, or <see langword="null"/> when no profile has that username or it has no image.</returns>
	Task<StoredImage?> GetAvatarAsync(string username, CancellationToken cancellationToken = default);
}
