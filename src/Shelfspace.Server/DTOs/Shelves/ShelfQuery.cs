using System.ComponentModel.DataAnnotations;

namespace Shelfspace.Server.DTOs.Shelves;

/// <summary>
/// Query string parameters for listing a shelf, newest first.
/// </summary>
public sealed record ShelfQuery
{
	/// <summary>
	/// Maximum number of items allowed in a single page.
	/// </summary>
	public const int MaxPageSize = 100;

	/// <summary>
	/// Only items with this status, when given.
	/// </summary>
	public ProgressStatus? Status { get; init; }

	/// <summary>
	/// The page to return, starting at 1.
	/// </summary>
	[Range(1, 100_000)]
	public int Page { get; init; } = 1;

	/// <summary>
	/// The most items on a page, from 1 to 100.
	/// </summary>
	[Range(1, MaxPageSize)]
	public int PageSize { get; init; } = 50;
}
