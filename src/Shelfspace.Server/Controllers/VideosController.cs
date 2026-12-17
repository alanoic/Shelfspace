using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelfspace.Server.DTOs.Videos;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.Controllers;

/// <summary>
/// Searches for films and shows to add to a shelf.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Produces("application/json")]
[Tags("Videos")]
public sealed class VideosController(IVideosService videosService) : ControllerBase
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
	[HttpGet]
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
	[HttpGet("{imdbId}")]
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
}
