namespace Shelfspace.Server.DTOs.Profiles;

/// <summary>
/// One page of profile search results, with the total number of matches.
/// </summary>
public sealed record ProfilePage
{
	/// <summary>
	/// The profiles on this page; empty past the last page.
	/// </summary>
	public IReadOnlyList<ProfileSummaryDto> Items { get; init; } = [];

	/// <summary>
	/// The page number, starting at 1.
	/// </summary>
	public int Page { get; init; }

	/// <summary>
	/// The most profiles on a page.
	/// </summary>
	public int PageSize { get; init; }

	/// <summary>
	/// How many profiles match, on all pages.
	/// </summary>
	public int TotalCount { get; init; }
}
