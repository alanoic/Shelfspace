namespace Shelfspace.Server.DTOs.Videos;

// The parts of the OMDb API responses that Shelfspace reads. OMDb answers HTTP 200 with
// "Response": "False" and an "Error" when nothing matches, and writes "N/A" for missing values.
// https://www.omdbapi.com/

public sealed record OmdbSearchResponse
{
	public List<OmdbSearchResult>? Search { get; init; }
	public string? TotalResults { get; init; }
	public string? Response { get; init; }
	public string? Error { get; init; }
}

public sealed record OmdbSearchResult
{
	public string? Title { get; init; }
	public string? Year { get; init; }
	public string? ImdbId { get; init; }
	public string? Type { get; init; }
	public string? Poster { get; init; }
}

public sealed record OmdbTitleResponse
{
	public string? Title { get; init; }
	public string? Year { get; init; }
	public string? Released { get; init; }
	public string? Runtime { get; init; }
	public string? Genre { get; init; }
	public string? Director { get; init; }
	public string? Writer { get; init; }
	public string? Actors { get; init; }
	public string? Plot { get; init; }
	public string? Language { get; init; }
	public string? Poster { get; init; }
	public string? ImdbId { get; init; }
	public string? Type { get; init; }
	public string? TotalSeasons { get; init; }
	public string? Response { get; init; }
	public string? Error { get; init; }
}
