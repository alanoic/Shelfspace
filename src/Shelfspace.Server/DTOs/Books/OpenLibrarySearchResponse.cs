using System.Text.Json.Serialization;

namespace Shelfspace.Server.DTOs.Books;

// The parts of the Open Library search response that Shelfspace reads. Each doc is a work;
// "editions" holds the edition that best matches the query (and the lang parameter).
// https://openlibrary.org/dev/docs/api/search

public sealed record OpenLibrarySearchResponse
{
	public int NumFound { get; init; }
	public List<OpenLibraryWork>? Docs { get; init; }
}

public sealed record OpenLibraryWork
{
	public string? Key { get; init; }
	public string? Title { get; init; }
	public string? Subtitle { get; init; }
	[JsonPropertyName("author_name")]
	public List<string>? AuthorName { get; init; }
	public List<string>? Subject { get; init; }
	[JsonPropertyName("number_of_pages_median")]
	public int? NumberOfPagesMedian { get; init; }
	[JsonPropertyName("first_publish_year")]
	public int? FirstPublishYear { get; init; }
	[JsonPropertyName("cover_i")]
	public long? CoverId { get; init; }
	public OpenLibraryEditions? Editions { get; init; }
}

public sealed record OpenLibraryEditions
{
	public List<OpenLibraryEdition>? Docs { get; init; }
}

public sealed record OpenLibraryEdition
{
	public string? Key { get; init; }
	public string? Title { get; init; }
	public string? Subtitle { get; init; }
	public List<string>? Isbn { get; init; }
	public List<string>? Language { get; init; }
	public List<string>? Publisher { get; init; }
	[JsonPropertyName("publish_date")]
	public List<string>? PublishDate { get; init; }
	[JsonPropertyName("cover_i")]
	public long? CoverId { get; init; }
}
