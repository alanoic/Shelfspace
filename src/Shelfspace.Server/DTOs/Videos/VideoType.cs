using System.Text.Json.Serialization;

namespace Shelfspace.Server.DTOs.Videos;

/// <summary>
/// Whether a video is a film or a show.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<VideoType>))]
public enum VideoType
{
	/// <summary>
	/// A film.
	/// </summary>
	Movie,

	/// <summary>
	/// A show with seasons and episodes.
	/// </summary>
	Series,
}
