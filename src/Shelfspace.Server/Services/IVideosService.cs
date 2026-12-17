using Shelfspace.Server.DTOs.Videos;
using Shelfspace.Server.Exceptions;

namespace Shelfspace.Server.Services;

public interface IVideosService
{
	/// <summary>
	/// Searches for films and shows by title.
	/// </summary>
	/// <exception cref="ArgumentException">No title was given.</exception>
	/// <exception cref="VideosSourceException">The video source could not be reached or answered with an error.</exception>
	Task<IReadOnlyList<VideoSummaryDto>> SearchVideosAsync(VideoSearchQuery query, CancellationToken cancellationToken = default);

	/// <summary>
	/// Gets the details of a film or show by its IMDb identifier.
	/// </summary>
	/// <returns>The video, or <see langword="null"/> when no film or show has that identifier.</returns>
	/// <exception cref="ArgumentException">No IMDb identifier was given.</exception>
	/// <exception cref="VideosSourceException">The video source could not be reached or answered with an error.</exception>
	Task<VideoDto?> GetVideoAsync(string imdbId, CancellationToken cancellationToken = default);
}
