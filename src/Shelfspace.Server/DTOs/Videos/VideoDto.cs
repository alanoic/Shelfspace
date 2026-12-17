namespace Shelfspace.Server.DTOs.Videos;

/// <summary>
/// The details of a film or show.
/// </summary>
public sealed record VideoDto
{
	/// <summary>
	/// Gets or initializes the IMDb identifier, such as tt0076759.
	/// </summary>
	public required string ImdbId { get; init; }

	/// <summary>
	/// Gets or initializes the title.
	/// </summary>
	public string? Title { get; init; }

	/// <summary>
	/// Gets or initializes whether this is a film or a show.
	/// </summary>
	public VideoType Type { get; init; }

	/// <summary>
	/// The year as the source gives it: a single year for a film, a range such as 2019–2023 for a show.
	/// </summary>
	public string? Year { get; init; }

	/// <summary>
	/// Gets or initializes the release date of a film, or the first air date of a show.
	/// </summary>
	public DateOnly? Released { get; init; }

	/// <summary>
	/// Gets or initializes the running time in minutes: of the film, or of an episode of a show.
	/// </summary>
	public int? RuntimeMinutes { get; init; }

	/// <summary>
	/// Gets or initializes the number of seasons. Set for shows only.
	/// </summary>
	public int? TotalSeasons { get; init; }

	/// <summary>
	/// Gets or initializes the genres.
	/// </summary>
	public IReadOnlyList<string> Genres { get; init; } = [];

	/// <summary>
	/// Gets or initializes the directors. Usually empty for shows.
	/// </summary>
	public IReadOnlyList<string> Directors { get; init; } = [];

	/// <summary>
	/// Gets or initializes the writers, or the creators of a show.
	/// </summary>
	public IReadOnlyList<string> Writers { get; init; } = [];

	/// <summary>
	/// Gets or initializes the main cast.
	/// </summary>
	public IReadOnlyList<string> Actors { get; init; } = [];

	/// <summary>
	/// Gets or initializes the plot summary.
	/// </summary>
	public string? Plot { get; init; }

	/// <summary>
	/// Gets or initializes the spoken languages.
	/// </summary>
	public IReadOnlyList<string> Languages { get; init; } = [];

	/// <summary>
	/// Gets or initializes the poster image URL.
	/// </summary>
	public string? Poster { get; init; }
}
