using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.Controllers;

/// <summary>
/// Profiles: the signed-in user's own profile under <c>me</c>, and public profile pages that anyone can find and read without signing in.
/// </summary>
/// <remarks><c>me</c> can't be a username, since usernames are at least 3 characters.</remarks>
[ApiController]
[Route("api/v1/profiles")]
[Authorize]
[Produces("application/json")]
[Tags("Profiles")]
public sealed class ProfilesController(IProfilesService profilesService) : ControllerBase
{
	/// <summary>
	/// The largest request an image upload may be; the image itself is limited by Images:MaxBytes.
	/// </summary>
	private const long AvatarRequestLimit = 10 * 1024 * 1024;

	/// <summary>
	/// The validation message for a malformed username in a route.
	/// </summary>
	internal const string UsernameError = "username must be 3 to 30 letters, digits, dots, dashes or underscores.";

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
	/// Gets the signed-in user's profile.
	/// </summary>
	/// <response code="200">The profile.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The user has not created a profile yet; create it with PUT.</response>
	[HttpGet("me")]
	[ProducesResponseType<ProfileDto>(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ProfileDto>> GetMyProfile(CancellationToken cancellationToken)
	{
		var profile = await profilesService.GetProfileAsync(UserId, cancellationToken);
		if (profile is null)
		{
			return NotFound();
		}
		return Ok(profile);
	}

	/// <summary>
	/// Creates the signed-in user's profile, or replaces its fields.
	/// </summary>
	/// <remarks>
	/// Every field is replaced, links included. The username is required when the profile is created and can never
	/// change: later saves leave it out or send the current one. The profile image is set separately with
	/// PUT /api/v1/profiles/me/avatar.
	/// </remarks>
	/// <response code="200">The saved profile.</response>
	/// <response code="400">A field is missing or invalid, or a new profile has no username.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="409">Another profile has that username, or the request tries to change the username.</response>
	[HttpPut("me")]
	[ProducesResponseType<ProfileDto>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
	public async Task<ActionResult<ProfileDto>> SaveMyProfile([FromBody] SaveProfileRequest request, CancellationToken cancellationToken)
	{
		try
		{
			return Ok(await profilesService.SaveProfileAsync(UserId, request, cancellationToken));
		}
		catch (UsernameTakenException ex)
		{
			return Problem(title: "Username taken", detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
		}
		catch (UsernameChangeException ex)
		{
			return Problem(title: "Username can't be changed", detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
		}
		catch (ArgumentException ex)
		{
			// For example a new profile without a username, which the request alone can't tell.
			ModelState.AddModelError(ex.ParamName ?? string.Empty, ex.Message);
			return ValidationProblem(ModelState);
		}
	}

	/// <summary>
	/// Replaces the signed-in user's profile image.
	/// </summary>
	/// <remarks>Send the image as the multipart form field "file": a PNG, JPEG or WebP image of at most 2 MB (Images:MaxBytes).</remarks>
	/// <response code="200">The profile with its new image URL.</response>
	/// <response code="400">No file was sent, or it is too large or not a PNG, JPEG or WebP image.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The user has not created a profile yet.</response>
	[HttpPut("me/avatar")]
	[Consumes("multipart/form-data")]
	[RequestSizeLimit(AvatarRequestLimit)]
	[RequestFormLimits(MultipartBodyLengthLimit = AvatarRequestLimit)]
	[ProducesResponseType<ProfileDto>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ProfileDto>> SetMyAvatar(IFormFile file, CancellationToken cancellationToken)
	{
		try
		{
			await using var content = file.OpenReadStream();
			var profile = await profilesService.SetAvatarAsync(UserId, content, cancellationToken);
			if (profile is null)
			{
				return NotFound();
			}
			return Ok(profile);
		}
		catch (ArgumentException ex)
		{
			ModelState.AddModelError(nameof(file), ex.Message);
			return ValidationProblem(ModelState);
		}
	}

	/// <summary>
	/// Removes the signed-in user's profile image.
	/// </summary>
	/// <response code="204">The image was removed, or there was none.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The user has not created a profile yet.</response>
	[HttpDelete("me/avatar")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> RemoveMyAvatar(CancellationToken cancellationToken)
	{
		if (!await profilesService.RemoveAvatarAsync(UserId, cancellationToken))
		{
			return NotFound();
		}
		return NoContent();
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
	/// Gets the signed-in user's id; [Authorize] guarantees there is one.
	/// </summary>
	private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
