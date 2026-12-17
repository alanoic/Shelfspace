using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelfspace.Server.DTOs.Books;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.Controllers;

/// <summary>
/// Searches for books to add to a shelf.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Produces("application/json")]
[Tags("Books")]
public sealed class BooksController(IBooksService booksService) : ControllerBase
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
	[HttpGet]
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
	[HttpGet("{id}")]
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
}
