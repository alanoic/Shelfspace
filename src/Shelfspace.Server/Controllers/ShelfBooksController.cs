using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.Controllers;

/// <summary>
/// The books the signed-in user owns.
/// </summary>
[ApiController]
[Route("api/v1/shelf/books")]
[Authorize]
[Produces("application/json")]
[Tags("Shelf")]
public sealed class ShelfBooksController(IShelfBooksService shelfBooksService) : ControllerBase
{
	/// <summary>
	/// Lists the signed-in user's books, newest first.
	/// </summary>
	/// <response code="200">One page of the books, with the total count; the page is empty when there are none.</response>
	/// <response code="400">A parameter is out of range.</response>
	/// <response code="401">The caller is not signed in.</response>
	[HttpGet]
	[ProducesResponseType<ShelfPage<ShelfBookDto>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<ActionResult<ShelfPage<ShelfBookDto>>> GetBooks([FromQuery] ShelfQuery query, CancellationToken cancellationToken)
	{
		return Ok(await shelfBooksService.GetBooksAsync(UserId, query, cancellationToken));
	}

	/// <summary>
	/// Gets one of the signed-in user's books.
	/// </summary>
	/// <param name="id">The shelf item's id.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">The book.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The user has no shelf item with that id.</response>
	[HttpGet("{id:guid}")]
	[ProducesResponseType<ShelfBookDto>(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfBookDto>> GetBook(Guid id, CancellationToken cancellationToken)
	{
		var book = await shelfBooksService.GetBookAsync(UserId, id, cancellationToken);
		if (book is null)
		{
			return NotFound();
		}
		return Ok(book);
	}

	/// <summary>
	/// Adds a book to the signed-in user's shelf.
	/// </summary>
	/// <remarks>Pass the id of a book search result. The same edition (matched by ISBN) can be on a shelf only once.</remarks>
	/// <response code="201">The new shelf item.</response>
	/// <response code="400">A field is missing or invalid.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The book source has no book with that id.</response>
	/// <response code="409">The book is already on the user's shelf.</response>
	/// <response code="502">The book source could not be reached.</response>
	[HttpPost]
	[ProducesResponseType<ShelfBookDto>(StatusCodes.Status201Created)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
	public async Task<ActionResult<ShelfBookDto>> AddBook([FromBody] AddShelfBookRequest request, CancellationToken cancellationToken)
	{
		try
		{
			var book = await shelfBooksService.AddBookAsync(UserId, request, cancellationToken);
			if (book is null)
			{
				return Problem(title: "Book not found", detail: $"The book source has no book with id {request.BookId}.", statusCode: StatusCodes.Status404NotFound);
			}
			return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
		}
		catch (AlreadyOnShelfException ex)
		{
			return Problem(title: "Already on your shelf", detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
		}
		catch (BooksSourceException ex)
		{
			return Problem(title: "Book lookup is unavailable", detail: ex.Message, statusCode: StatusCodes.Status502BadGateway);
		}
	}

	/// <summary>
	/// Replaces the signed-in user's fields on one of their books.
	/// </summary>
	/// <param name="id">The shelf item's id.</param>
	/// <param name="request">The new status, format, rating, notes and dates.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">The changed shelf item.</response>
	/// <response code="400">A field is invalid.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The user has no shelf item with that id.</response>
	[HttpPut("{id:guid}")]
	[ProducesResponseType<ShelfBookDto>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfBookDto>> UpdateBook(Guid id, [FromBody] UpdateShelfItemRequest request, CancellationToken cancellationToken)
	{
		var book = await shelfBooksService.UpdateBookAsync(UserId, id, request, cancellationToken);
		if (book is null)
		{
			return NotFound();
		}
		return Ok(book);
	}

	/// <summary>
	/// Removes a book from the signed-in user's shelf.
	/// </summary>
	/// <param name="id">The shelf item's id.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="204">The book was removed.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The user has no shelf item with that id.</response>
	[HttpDelete("{id:guid}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> RemoveBook(Guid id, CancellationToken cancellationToken)
	{
		if (!await shelfBooksService.RemoveBookAsync(UserId, id, cancellationToken))
		{
			return NotFound();
		}
		return NoContent();
	}

	/// <summary>
	/// Gets the signed-in user's id; [Authorize] guarantees there is one.
	/// </summary>
	private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
