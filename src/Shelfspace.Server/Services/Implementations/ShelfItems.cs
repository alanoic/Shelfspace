using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.Entities;

namespace Shelfspace.Server.Services.Implementations;

/// <summary>
/// What the book and video shelf services share: applying a request, paging a list, and recognising duplicates.
/// </summary>
internal static class ShelfItems
{
	/// <summary>
	/// Throws when a request breaks a rule its validation attributes state, for callers that skip MVC validation.
	/// </summary>
	/// <exception cref="ArgumentException">The rating, notes or dates are invalid.</exception>
	public static void Validate(ShelfItemRequest request)
	{
		ArgumentNullException.ThrowIfNull(request);
		if (request.Rating is < ShelfItem.MinRating or > ShelfItem.MaxRating)
		{
			throw new ArgumentException($"The rating must be from {ShelfItem.MinRating} to {ShelfItem.MaxRating}.", nameof(request));
		}
		if (request.Notes?.Length > ShelfItem.NotesMaxLength)
		{
			throw new ArgumentException($"The notes must be at most {ShelfItem.NotesMaxLength} characters.", nameof(request));
		}
		if (request.StartedOn is { } started && request.FinishedOn is { } finished && finished < started)
		{
			throw new ArgumentException("The finish day cannot be before the start day.", nameof(request));
		}
		if (!Enum.IsDefined(request.Status) || !Enum.IsDefined(request.Format))
		{
			throw new ArgumentException("The status or format is not a known value.", nameof(request));
		}
	}

	/// <summary>
	/// Copies the user's fields from a validated request onto a shelf item.
	/// </summary>
	public static void Apply(ShelfItem item, ShelfItemRequest request, DateTimeOffset now)
	{
		item.Status = request.Status;
		item.Format = request.Format;
		item.Rating = request.Rating;
		item.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
		item.StartedOn = request.StartedOn;
		item.FinishedOn = request.FinishedOn;
		item.UpdatedAt = now;
	}

	/// <summary>
	/// Filters a shelf by status, counts the matches and returns one page of them, newest first.
	/// </summary>
	/// <exception cref="ArgumentException">The page or page size is out of range.</exception>
	public static async Task<ShelfPage<TDto>> ToPageAsync<TItem, TDto>(
		this IQueryable<TItem> items,
		ShelfQuery query,
		Func<TItem, TDto> toDto,
		CancellationToken cancellationToken = default)
		where TItem : ShelfItem
		where TDto : ShelfItemDto
	{
		ArgumentNullException.ThrowIfNull(query);
		if (query.Page < 1 || query.PageSize is < 1 or > ShelfQuery.MaxPageSize)
		{
			throw new ArgumentException($"The page must be at least 1 and the page size from 1 to {ShelfQuery.MaxPageSize}.", nameof(query));
		}

		if (query.Status is { } status)
		{
			items = items.Where(item => item.Status == status);
		}
		var totalCount = await items.CountAsync(cancellationToken);
		var page = await items
			.OrderByDescending(item => item.AddedAt)
			.ThenByDescending(item => item.Id)
			.Skip((query.Page - 1) * query.PageSize)
			.Take(query.PageSize)
			.ToListAsync(cancellationToken);
		return new ShelfPage<TDto>
		{
			Items = [.. page.Select(toDto)],
			Page = query.Page,
			PageSize = query.PageSize,
			TotalCount = totalCount,
		};
	}

	/// <summary>
	/// Gets whether a save failed on a unique index, such as a concurrent add of the same book.
	/// </summary>
	public static bool IsUniqueViolation(DbUpdateException exception) =>
		exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
