using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.DTOs.Videos;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.Controllers;

/// <summary>
/// Films and shows: searching the video source, and the films and shows on shelves (the signed-in user's own under <c>profiles/me</c>, anyone's under <c>profiles/{username}</c>).
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
[Tags("Videos")]
public sealed class VideosController(IVideosService videosService, IShelfVideosService shelfVideosService) : ControllerBase
{
	/// <summary>
	/// The pattern of an IMDb title identifier, such as tt0076759.
	/// </summary>
	internal const string ImdbIdPattern = "^tt[0-9]{7,10}$";

	/// <summary>
	/// Searches for films and shows by title.
	/// </summary>
	/// <remarks>Results hold the IMDb identifier, title, type, year and poster; get the details with GET /api/v1/videos/{imdbId}.
	/// Use type to return only films (Movie) or only shows (Series).</remarks>
	/// <response code="200">The matching films and shows; empty when none matched.</response>
	/// <response code="400">No title was given, or a parameter is out of range.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="502">The video source could not be reached.</response>
	[HttpGet("videos")]
	[ProducesResponseType<IReadOnlyList<VideoSummaryDto>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
	public async Task<ActionResult<IReadOnlyList<VideoSummaryDto>>> SearchVideos([FromQuery] VideoSearchQuery query, CancellationToken cancellationToken)
	{
		try
		{
			var videos = await videosService.SearchVideosAsync(query, cancellationToken);
			return Ok(videos);
		}
		catch (VideosSourceException ex)
		{
			return Problem(
				title: "Video search is unavailable",
				detail: ex.Message,
				statusCode: StatusCodes.Status502BadGateway);
		}
	}

	/// <summary>
	/// Gets the details of a film or show by its IMDb identifier.
	/// </summary>
	/// <param name="imdbId">The IMDb identifier, such as tt0076759.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">The film or show.</response>
	/// <response code="400">The identifier is not an IMDb title identifier.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">No film or show has that identifier.</response>
	/// <response code="502">The video source could not be reached.</response>
	[HttpGet("videos/{imdbId}")]
	[ProducesResponseType<VideoDto>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
	public async Task<ActionResult<VideoDto>> GetVideo(
		[FromRoute, RegularExpression(ImdbIdPattern, ErrorMessage = "imdbId must look like tt0076759.")] string imdbId,
		CancellationToken cancellationToken)
	{
		try
		{
			var video = await videosService.GetVideoAsync(imdbId, cancellationToken);

			if (video is null)
			{
				return NotFound();
			}
			return Ok(video);
		}
		catch (VideosSourceException ex)
		{
			return Problem(
				title: "Video lookup is unavailable",
				detail: ex.Message,
				statusCode: StatusCodes.Status502BadGateway);
		}
	}

	/// <summary>
	/// Lists the signed-in user's films and shows, newest first.
	/// </summary>
	/// <response code="200">One page of the films and shows, with the total count; the page is empty when there are none.</response>
	/// <response code="400">A parameter is out of range.</response>
	/// <response code="401">The caller is not signed in.</response>
	[HttpGet("profiles/me/videos")]
	[ProducesResponseType<ShelfPage<ShelfVideoDto>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<ActionResult<ShelfPage<ShelfVideoDto>>> GetShelfVideos([FromQuery] ShelfQuery query, CancellationToken cancellationToken)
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
	[HttpGet("profiles/me/videos/{id:guid}")]
	[ProducesResponseType<ShelfVideoDto>(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfVideoDto>> GetShelfVideo(Guid id, CancellationToken cancellationToken)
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
	[HttpPost("profiles/me/videos")]
	[ProducesResponseType<ShelfVideoDto>(StatusCodes.Status201Created)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
	public async Task<ActionResult<ShelfVideoDto>> AddShelfVideo([FromBody] AddShelfVideoRequest request, CancellationToken cancellationToken)
	{
		try
		{
			var video = await shelfVideosService.AddVideoAsync(UserId, request, cancellationToken);
			if (video is null)
			{
				return Problem(title: "Video not found", detail: $"The video source has no title with id {request.VideoId}.", statusCode: StatusCodes.Status404NotFound);
			}
			return CreatedAtAction(nameof(GetShelfVideo), new { id = video.Id }, video);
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
	[HttpPut("profiles/me/videos/{id:guid}")]
	[ProducesResponseType<ShelfVideoDto>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfVideoDto>> UpdateShelfVideo(Guid id, [FromBody] UpdateShelfItemRequest request, CancellationToken cancellationToken)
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
	[HttpDelete("profiles/me/videos/{id:guid}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> RemoveShelfVideo(Guid id, CancellationToken cancellationToken)
	{
		if (!await shelfVideosService.RemoveVideoAsync(UserId, id, cancellationToken))
		{
			return NotFound();
		}
		return NoContent();
	}

	/// <summary>
	/// Lists the films and shows on a profile, newest first. Private notes are left out.
	/// </summary>
	/// <param name="username">The profile's username.</param>
	/// <param name="query">The status filter and page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">One page of the films and shows, with the total count; the page is empty when there are none.</response>
	/// <response code="400">The username or a parameter is invalid.</response>
	/// <response code="404">No profile has that username.</response>
	[HttpGet("profiles/{username}/videos")]
	[AllowAnonymous]
	[ProducesResponseType<ShelfPage<ShelfVideoDto>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfPage<ShelfVideoDto>>> GetProfileVideos(
		[FromRoute, RegularExpression(SaveProfileRequest.UsernamePattern, ErrorMessage = ProfilesController.UsernameError)] string username,
		[FromQuery] ShelfQuery query,
		CancellationToken cancellationToken)
	{
		var videos = await shelfVideosService.GetVideosByUsernameAsync(username, query, cancellationToken);
		if (videos is null)
		{
			return NotFound();
		}
		return Ok(videos);
	}

	/// <summary>
	/// Gets the signed-in user's id; [Authorize] guarantees there is one.
	/// </summary>
	private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
