using Shelfspace.Server.DTOs.Videos;

namespace Shelfspace.Server.Entities;

/// <summary>
/// A film or show in the shared catalogue, with the metadata copied from OMDb when it was first added.
/// </summary>
public sealed class Video
{
	/// <summary>
	/// Gets or sets the catalogue id.
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Gets or sets the IMDb identifier, unique across the catalogue.
	/// </summary>
	public required string ImdbId { get; set; }

	/// <summary>
	/// Gets or sets whether this is a film or a show.
	/// </summary>
	public VideoType Type { get; set; }

	/// <summary>
	/// Gets or sets the title.
	/// </summary>
	public string? Title { get; set; }

	/// <summary>
	/// Gets or sets the year as the source gives it, such as 1977 or 2019–2023.
	/// </summary>
	public string? Year { get; set; }

	/// <summary>
	/// Gets or sets the release date, or the first air date of a show.
	/// </summary>
	public DateOnly? Released { get; set; }

	/// <summary>
	/// Gets or sets the running time in minutes, of the film or of an episode.
	/// </summary>
	public int? RuntimeMinutes { get; set; }

	/// <summary>
	/// Gets or sets the number of seasons of a show.
	/// </summary>
	public int? TotalSeasons { get; set; }

	/// <summary>
	/// Gets or sets the genres.
	/// </summary>
	public List<string> Genres { get; set; } = [];

	/// <summary>
	/// Gets or sets the directors.
	/// </summary>
	public List<string> Directors { get; set; } = [];

	/// <summary>
	/// Gets or sets the writers or creators.
	/// </summary>
	public List<string> Writers { get; set; } = [];

	/// <summary>
	/// Gets or sets the main cast.
	/// </summary>
	public List<string> Actors { get; set; } = [];

	/// <summary>
	/// Gets or sets the plot summary.
	/// </summary>
	public string? Plot { get; set; }

	/// <summary>
	/// Gets or sets the spoken languages.
	/// </summary>
	public List<string> Languages { get; set; } = [];

	/// <summary>
	/// Gets or sets the poster image URL.
	/// </summary>
	public string? Poster { get; set; }

	/// <summary>
	/// Gets or sets when the video was added to the catalogue.
	/// </summary>
	public DateTimeOffset CreatedAt { get; set; }
}
