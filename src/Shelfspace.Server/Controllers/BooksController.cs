using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelfspace.Server.DTOs.Books;
using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.Controllers;

/// <summary>
/// Books: searching the book source, and the books on shelves (the signed-in user's own under <c>profiles/me</c>, anyone's under <c>profiles/{username}</c>).
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
[Tags("Books")]
public sealed class BooksController(IBooksService booksService, IShelfBooksService shelfBooksService) : ControllerBase
{
	/// <summary>
	/// The pattern of a book id at a source: Google Books volume ids and Open Library edition keys both fit.
	/// </summary>
	internal const string BookIdPattern = "^[A-Za-z0-9_-]{1,64}$";

	/// <summary>
	/// Searches for books by author, title and/or ISBN.
	/// </summary>
	/// <remarks>At least one parameter must be given. Books must match every parameter given.</remarks>
	/// <response code="200">The matching books; empty when none matched.</response>
	/// <response code="400">No search parameter was given, or one is too long.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="502">The book source could not be reached.</response>
	[HttpGet("books")]
	[ProducesResponseType<IReadOnlyList<BookDto>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
	public async Task<ActionResult<IReadOnlyList<BookDto>>> SearchBooks([FromQuery] BookSearchQuery query, CancellationToken cancellationToken)
	{
		try
		{
			var books = await booksService.SearchBooksAsync(query, cancellationToken);
			return Ok(books);
		}
		catch (BooksSourceException ex)
		{
			return Problem(
				title: "Book search is unavailable",
				detail: ex.Message,
				statusCode: StatusCodes.Status502BadGateway);
		}
	}

	/// <summary>
	/// Gets the details of a book by its identifier at the book source.
	/// </summary>
	/// <param name="id">The book's id from a search result: a Google Books volume id, or an Open Library edition key such as OL7353617M.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">The book.</response>
	/// <response code="400">The identifier is malformed.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">No book has that identifier.</response>
	/// <response code="502">The book source could not be reached.</response>
	[HttpGet("books/{id}")]
	[ProducesResponseType<BookDto>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
	public async Task<ActionResult<BookDto>> GetBook(
		[FromRoute, RegularExpression(BookIdPattern, ErrorMessage = "id must be a book id from a search result.")] string id,
		CancellationToken cancellationToken)
	{
		try
		{
			var book = await booksService.GetBookAsync(id, cancellationToken);
			if (book is null)
			{
				return NotFound();
			}
			return Ok(book);
		}
		catch (BooksSourceException ex)
		{
			return Problem(
				title: "Book lookup is unavailable",
				detail: ex.Message,
				statusCode: StatusCodes.Status502BadGateway);
		}
	}

	/// <summary>
	/// Lists the signed-in user's books, newest first.
	/// </summary>
	/// <response code="200">One page of the books, with the total count; the page is empty when there are none.</response>
	/// <response code="400">A parameter is out of range.</response>
	/// <response code="401">The caller is not signed in.</response>
	[HttpGet("profiles/me/books")]
	[ProducesResponseType<ShelfPage<ShelfBookDto>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<ActionResult<ShelfPage<ShelfBookDto>>> GetShelfBooks([FromQuery] ShelfQuery query, CancellationToken cancellationToken)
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
	[HttpGet("profiles/me/books/{id:guid}")]
	[ProducesResponseType<ShelfBookDto>(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfBookDto>> GetShelfBook(Guid id, CancellationToken cancellationToken)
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
	[HttpPost("profiles/me/books")]
	[ProducesResponseType<ShelfBookDto>(StatusCodes.Status201Created)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
	public async Task<ActionResult<ShelfBookDto>> AddShelfBook([FromBody] AddShelfBookRequest request, CancellationToken cancellationToken)
	{
		try
		{
			var book = await shelfBooksService.AddBookAsync(UserId, request, cancellationToken);
			if (book is null)
			{
				return Problem(title: "Book not found", detail: $"The book source has no book with id {request.BookId}.", statusCode: StatusCodes.Status404NotFound);
			}
			return CreatedAtAction(nameof(GetShelfBook), new { id = book.Id }, book);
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
	[HttpPut("profiles/me/books/{id:guid}")]
	[ProducesResponseType<ShelfBookDto>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfBookDto>> UpdateShelfBook(Guid id, [FromBody] UpdateShelfItemRequest request, CancellationToken cancellationToken)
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
	[HttpDelete("profiles/me/books/{id:guid}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> RemoveShelfBook(Guid id, CancellationToken cancellationToken)
	{
		if (!await shelfBooksService.RemoveBookAsync(UserId, id, cancellationToken))
		{
			return NotFound();
		}
		return NoContent();
	}

	/// <summary>
	/// Lists the books on a profile, newest first. Private notes are left out.
	/// </summary>
	/// <param name="username">The profile's username.</param>
	/// <param name="query">The status filter and page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">One page of the books, with the total count; the page is empty when there are none.</response>
	/// <response code="400">The username or a parameter is invalid.</response>
	/// <response code="404">No profile has that username.</response>
	[HttpGet("profiles/{username}/books")]
	[AllowAnonymous]
	[ProducesResponseType<ShelfPage<ShelfBookDto>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfPage<ShelfBookDto>>> GetProfileBooks(
		[FromRoute, RegularExpression(SaveProfileRequest.UsernamePattern, ErrorMessage = ProfilesController.UsernameError)] string username,
		[FromQuery] ShelfQuery query,
		CancellationToken cancellationToken)
	{
		var books = await shelfBooksService.GetBooksByUsernameAsync(username, query, cancellationToken);
		if (books is null)
		{
			return NotFound();
		}
		return Ok(books);
	}

	/// <summary>
	/// Gets the signed-in user's id; [Authorize] guarantees there is one.
	/// </summary>
	private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
