namespace Shelfspace.Server.DTOs.Videos;

/// <summary>
/// A film or show returned by a video search. Fetch it by <see cref="ImdbId"/> for the details.
/// </summary>
public sealed record VideoSummaryDto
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
	/// Gets or initializes the poster image URL.
	/// </summary>
	public string? Poster { get; init; }
}
