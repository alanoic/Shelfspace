namespace Shelfspace.Server.DTOs.Books;

// The parts of the Google Books API volumes response that Shelfspace reads.
// https://developers.google.com/books/docs/v1/reference/volumes

public sealed record GoogleVolumesResponse
{
	public int TotalItems { get; init; }
	public List<GoogleVolume>? Items { get; init; }
}

public sealed record GoogleVolume
{
	public string? Id { get; init; }
	public GoogleVolumeInfo? VolumeInfo { get; init; }
}

public sealed record GoogleVolumeInfo
{
	public string? Title { get; init; }
	public string? Subtitle { get; init; }
	public List<string>? Authors { get; init; }
	public string? Publisher { get; init; }
	public string? PublishedDate { get; init; }
	public string? Description { get; init; }
	public List<GoogleIndustryIdentifier>? IndustryIdentifiers { get; init; }
	public int? PageCount { get; init; }
	public List<string>? Categories { get; init; }
	public GoogleImageLinks? ImageLinks { get; init; }
	public string? Language { get; init; }
}

public sealed record GoogleIndustryIdentifier
{
	public string? Type { get; init; }
	public string? Identifier { get; init; }
}

public sealed record GoogleImageLinks
{
	public string? SmallThumbnail { get; init; }
	public string? Thumbnail { get; init; }
}
