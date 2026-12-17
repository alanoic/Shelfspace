using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.Controllers;

/// <summary>
/// The films and shows the signed-in user owns.
/// </summary>
[ApiController]
[Route("api/v1/shelf/videos")]
[Authorize]
[Produces("application/json")]
[Tags("Shelf")]
public sealed class ShelfVideosController(IShelfVideosService shelfVideosService) : ControllerBase
{
	/// <summary>
	/// Lists the signed-in user's films and shows, newest first.
	/// </summary>
	/// <response code="200">One page of the films and shows, with the total count; the page is empty when there are none.</response>
	/// <response code="400">A parameter is out of range.</response>
	/// <response code="401">The caller is not signed in.</response>
	[HttpGet]
	[ProducesResponseType<ShelfPage<ShelfVideoDto>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<ActionResult<ShelfPage<ShelfVideoDto>>> GetVideos([FromQuery] ShelfQuery query, CancellationToken cancellationToken)
	{
		return Ok(await shelfVideosService.GetVideosAsync(UserId, query, cancellationToken));
	}

	/// <summary>
	/// Gets one of the signed-in user's films or shows.
	/// </summary>
	/// <param name="id">The shelf item's id.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">The film or show.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The user has no shelf item with that id.</response>
	[HttpGet("{id:guid}")]
	[ProducesResponseType<ShelfVideoDto>(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfVideoDto>> GetVideo(Guid id, CancellationToken cancellationToken)
	{
		var video = await shelfVideosService.GetVideoAsync(UserId, id, cancellationToken);
		if (video is null)
		{
			return NotFound();
		}
		return Ok(video);
	}

	/// <summary>
	/// Adds a film or show to the signed-in user's shelf.
	/// </summary>
	/// <remarks>Pass the IMDb id of a video search result. A title can be on a shelf only once.</remarks>
	/// <response code="201">The new shelf item.</response>
	/// <response code="400">A field is missing or invalid.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The video source has no title with that id.</response>
	/// <response code="409">The film or show is already on the user's shelf.</response>
	/// <response code="502">The video source could not be reached.</response>
	[HttpPost]
	[ProducesResponseType<ShelfVideoDto>(StatusCodes.Status201Created)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
	public async Task<ActionResult<ShelfVideoDto>> AddVideo([FromBody] AddShelfVideoRequest request, CancellationToken cancellationToken)
	{
		try
		{
			var video = await shelfVideosService.AddVideoAsync(UserId, request, cancellationToken);
			if (video is null)
			{
				return Problem(title: "Video not found", detail: $"The video source has no title with id {request.VideoId}.", statusCode: StatusCodes.Status404NotFound);
			}
			return CreatedAtAction(nameof(GetVideo), new { id = video.Id }, video);
		}
		catch (AlreadyOnShelfException ex)
		{
			return Problem(title: "Already on your shelf", detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
		}
		catch (VideosSourceException ex)
		{
			return Problem(title: "Video lookup is unavailable", detail: ex.Message, statusCode: StatusCodes.Status502BadGateway);
		}
	}

	/// <summary>
	/// Replaces the signed-in user's fields on one of their films or shows.
	/// </summary>
	/// <param name="id">The shelf item's id.</param>
	/// <param name="request">The new status, format, rating, notes and dates.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">The changed shelf item.</response>
	/// <response code="400">A field is invalid.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The user has no shelf item with that id.</response>
	[HttpPut("{id:guid}")]
	[ProducesResponseType<ShelfVideoDto>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfVideoDto>> UpdateVideo(Guid id, [FromBody] UpdateShelfItemRequest request, CancellationToken cancellationToken)
	{
		var video = await shelfVideosService.UpdateVideoAsync(UserId, id, request, cancellationToken);
		if (video is null)
		{
			return NotFound();
		}
		return Ok(video);
	}

	/// <summary>
	/// Removes a film or show from the signed-in user's shelf.
	/// </summary>
	/// <param name="id">The shelf item's id.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="204">The film or show was removed.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The user has no shelf item with that id.</response>
	[HttpDelete("{id:guid}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> RemoveVideo(Guid id, CancellationToken cancellationToken)
	{
		if (!await shelfVideosService.RemoveVideoAsync(UserId, id, cancellationToken))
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
