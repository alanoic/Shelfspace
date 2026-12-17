namespace Shelfspace.Server.DTOs.Shelves;

/// <summary>
/// One page of a shelf, with the total number of items that match the status filter.
/// </summary>
/// <typeparam name="TItem">The kind of shelf item.</typeparam>
public sealed record ShelfPage<TItem>
	where TItem : ShelfItemDto
{
	/// <summary>
	/// The items on this page, newest first; empty past the last page.
	/// </summary>
	public IReadOnlyList<TItem> Items { get; init; } = [];

	/// <summary>
	/// The page number, starting at 1.
	/// </summary>
	public int Page { get; init; }

	/// <summary>
	/// The most items on a page.
	/// </summary>
	public int PageSize { get; init; }

	/// <summary>
	/// How many items match the status filter, on all pages.
	/// </summary>
	public int TotalCount { get; init; }
}
