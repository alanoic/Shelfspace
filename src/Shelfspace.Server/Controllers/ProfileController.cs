using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.Controllers;

/// <summary>
/// The signed-in user's own profile.
/// </summary>
[ApiController]
[Route("api/v1/profile")]
[Authorize]
[Produces("application/json")]
[Tags("Profile")]
public sealed class ProfileController(IProfilesService profilesService) : ControllerBase
{
	/// <summary>
	/// The largest request an image upload may be; the image itself is limited by Images:MaxBytes.
	/// </summary>
	private const long AvatarRequestLimit = 10 * 1024 * 1024;

	/// <summary>
	/// Gets the signed-in user's profile.
	/// </summary>
	/// <response code="200">The profile.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The user has not created a profile yet; create it with PUT.</response>
	[HttpGet]
	[ProducesResponseType<ProfileDto>(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ProfileDto>> GetProfile(CancellationToken cancellationToken)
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
	/// PUT /api/v1/profile/avatar.
	/// </remarks>
	/// <response code="200">The saved profile.</response>
	/// <response code="400">A field is missing or invalid, or a new profile has no username.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="409">Another profile has that username, or the request tries to change the username.</response>
	[HttpPut]
	[ProducesResponseType<ProfileDto>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
	public async Task<ActionResult<ProfileDto>> SaveProfile([FromBody] SaveProfileRequest request, CancellationToken cancellationToken)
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
	[HttpPut("avatar")]
	[Consumes("multipart/form-data")]
	[RequestSizeLimit(AvatarRequestLimit)]
	[RequestFormLimits(MultipartBodyLengthLimit = AvatarRequestLimit)]
	[ProducesResponseType<ProfileDto>(StatusCodes.Status200OK)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<ActionResult<ProfileDto>> SetAvatar(IFormFile file, CancellationToken cancellationToken)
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
	[HttpDelete("avatar")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> RemoveAvatar(CancellationToken cancellationToken)
	{
		if (!await profilesService.RemoveAvatarAsync(UserId, cancellationToken))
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
