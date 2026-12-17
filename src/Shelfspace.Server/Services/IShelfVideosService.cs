using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.Exceptions;

namespace Shelfspace.Server.Services;

/// <summary>
/// Reads and changes the films and shows users own.
/// </summary>
public interface IShelfVideosService
{
	/// <summary>
	/// Lists one page of a user's films and shows, newest first, with how many there are in all.
	/// </summary>
	/// <exception cref="ArgumentException">No user id was given.</exception>
	Task<ShelfPage<ShelfVideoDto>> GetVideosAsync(string userId, ShelfQuery query, CancellationToken cancellationToken = default);

	/// <summary>
	/// Lists one page of the films and shows of the profile with a username, newest first, without the owner's private notes.
	/// </summary>
	/// <returns>The page, or <see langword="null"/> when no profile has that username.</returns>
	/// <exception cref="ArgumentException">No username was given.</exception>
	Task<ShelfPage<ShelfVideoDto>?> GetVideosByUsernameAsync(string username, ShelfQuery query, CancellationToken cancellationToken = default);

	/// <summary>
	/// Gets one of a user's films or shows.
	/// </summary>
	/// <returns>The video, or <see langword="null"/> when the user has no shelf item with that id.</returns>
	Task<ShelfVideoDto?> GetVideoAsync(string userId, Guid id, CancellationToken cancellationToken = default);

	/// <summary>
	/// Adds a film or show to a user's shelf. It is looked up at the video source and matched to the catalogue by
	/// IMDb id; a video new to Shelfspace is added to the catalogue.
	/// </summary>
	/// <returns>The new shelf item, or <see langword="null"/> when the video source has no title with that id.</returns>
	/// <exception cref="ArgumentException">No user id or IMDb id was given.</exception>
	/// <exception cref="AlreadyOnShelfException">The user already has this film or show.</exception>
	/// <exception cref="VideosSourceException">The video source could not be reached.</exception>
	Task<ShelfVideoDto?> AddVideoAsync(string userId, AddShelfVideoRequest request, CancellationToken cancellationToken = default);

	/// <summary>
	/// Replaces the user's fields on one of their films or shows.
	/// </summary>
	/// <returns>The changed item, or <see langword="null"/> when the user has no shelf item with that id.</returns>
	Task<ShelfVideoDto?> UpdateVideoAsync(string userId, Guid id, UpdateShelfItemRequest request, CancellationToken cancellationToken = default);

	/// <summary>
	/// Removes a film or show from a user's shelf. It stays in the catalogue.
	/// </summary>
	/// <returns><see langword="false"/> when the user has no shelf item with that id.</returns>
	Task<bool> RemoveVideoAsync(string userId, Guid id, CancellationToken cancellationToken = default);
}
