namespace Shelfspace.Server.Options;

/// <summary>
/// Specifies the source used to retrieve films and shows.
/// </summary>
/// <remarks>Use Fake for a built-in catalogue that requires no network or API key, or Omdb to retrieve videos
/// from the OMDb API.</remarks>
public enum VideosSource
{
	/// <summary>
	/// A small built-in catalogue; needs no network or API key.
	/// </summary>
	Fake,

	/// <summary>
	/// The OMDb API (https://www.omdbapi.com/).
	/// </summary>
	Omdb,
}

/// <summary>
/// Settings for film and show search, bound from the "Videos" configuration section.
/// </summary>
public sealed class VideosOptions
{
	/// <summary>
	/// The name of the configuration section for videos.
	/// </summary>
	public const string SectionName = "Videos";

	/// <summary>
	/// Gets or sets the source used to provide video data.
	/// </summary>
	public VideosSource Source { get; set; } = VideosSource.Fake;

	/// <summary>
	/// Gets or sets the base URL for the OMDb API.
	/// </summary>
	public Uri? OmdbApiUrl { get; set; }

	/// <summary>
	/// OMDb API key. Required when <see cref="Source"/> is <see cref="VideosSource.Omdb"/>; not used by the fake source.
	/// Keep it in user secrets or an environment variable (Videos__OmdbApiKey), not in appsettings.
	/// </summary>
	public string? OmdbApiKey { get; set; }
}
