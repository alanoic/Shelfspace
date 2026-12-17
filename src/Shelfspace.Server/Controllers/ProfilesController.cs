using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.Controllers;

/// <summary>
/// Public profile pages: anyone can find profiles and look up a profile, its image and its collection, without signing in.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Produces("application/json")]
[Tags("Profiles")]
public sealed class ProfilesController(
	IProfilesService profilesService,
	IShelfBooksService shelfBooksService,
	IShelfVideosService shelfVideosService) : ControllerBase
{
	private const string UsernameError = "username must be 3 to 30 letters, digits, dots, dashes or underscores.";

	/// <summary>
	/// Finds profiles whose username or display name contains the query, ignoring case.
	/// </summary>
	/// <remarks>An exact username comes first, then usernames that start with the query, then the rest by username.</remarks>
	/// <param name="search">The text to find and the page. Named so the query string's <c>query</c> parameter binds to the record's property, not to the record as a whole.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">One page of matching profiles, with the total count; the page is empty when nothing matches.</response>
	/// <response code="400">The query is missing or too long, or a parameter is out of range.</response>
	[HttpGet]
	[AllowAnonymous]
	[ProducesResponseType<ProfilePage>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	public async Task<ActionResult<ProfilePage>> SearchProfiles(
		[FromQuery] ProfileSearchQuery search,
		CancellationToken cancellationToken)
	{
		return Ok(await profilesService.SearchProfilesAsync(search, cancellationToken));
	}

	/// <summary>
	/// Gets a profile by username, ignoring case.
	/// </summary>
	/// <param name="username">The profile's username.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">The profile.</response>
	/// <response code="400">The username is malformed.</response>
	/// <response code="404">No profile has that username.</response>
	[HttpGet("{username}")]
	[AllowAnonymous]
	[ProducesResponseType<ProfileDto>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ProfileDto>> GetProfile(
		[FromRoute, RegularExpression(SaveProfileRequest.UsernamePattern, ErrorMessage = UsernameError)] string username,
		CancellationToken cancellationToken)
	{
		var profile = await profilesService.GetProfileByUsernameAsync(username, cancellationToken);
		if (profile is null)
		{
			return NotFound();
		}
		return Ok(profile);
	}

	/// <summary>
	/// Gets a profile's image.
	/// </summary>
	/// <remarks>Use the avatarUrl of the profile, which changes whenever the image does.</remarks>
	/// <param name="username">The profile's username.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">The PNG, JPEG or WebP image.</response>
	/// <response code="400">The username is malformed.</response>
	/// <response code="404">No profile has that username, or it has no image.</response>
	[HttpGet("{username}/avatar")]
	[AllowAnonymous]
	[ProducesResponseType<FileStreamResult>(StatusCodes.Status200OK, "image/png", "image/jpeg", "image/webp")]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetAvatar(
		[FromRoute, RegularExpression(SaveProfileRequest.UsernamePattern, ErrorMessage = UsernameError)] string username,
		CancellationToken cancellationToken)
	{
		var image = await profilesService.GetAvatarAsync(username, cancellationToken);
		if (image is null)
		{
			return NotFound();
		}

		// Avatar URLs carry a version that changes with the image, so browsers may keep it for a while.
		Response.Headers.CacheControl = "public, max-age=86400";
		return File(image.Content, image.ContentType);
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
	[HttpGet("{username}/books")]
	[AllowAnonymous]
	[ProducesResponseType<ShelfPage<ShelfBookDto>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfPage<ShelfBookDto>>> GetBooks(
		[FromRoute, RegularExpression(SaveProfileRequest.UsernamePattern, ErrorMessage = UsernameError)] string username,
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
	/// Lists the films and shows on a profile, newest first. Private notes are left out.
	/// </summary>
	/// <param name="username">The profile's username.</param>
	/// <param name="query">The status filter and page.</param>
	/// <param name="cancellationToken">Cancels the request.</param>
	/// <response code="200">One page of the films and shows, with the total count; the page is empty when there are none.</response>
	/// <response code="400">The username or a parameter is invalid.</response>
	/// <response code="404">No profile has that username.</response>
	[HttpGet("{username}/videos")]
	[AllowAnonymous]
	[ProducesResponseType<ShelfPage<ShelfVideoDto>>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ShelfPage<ShelfVideoDto>>> GetVideos(
		[FromRoute, RegularExpression(SaveProfileRequest.UsernamePattern, ErrorMessage = UsernameError)] string username,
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
}
