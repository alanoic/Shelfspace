using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shelfspace.Server.DTOs.Account;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.Controllers;

/// <summary>
/// The signed-in user's account, beyond what the Identity endpoints under /api/v1/auth offer.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Produces("application/json")]
[Tags("Account")]
public sealed class AccountController(IAccountService accountService, SignInManager<IdentityUser> signInManager) : ControllerBase
{
	/// <summary>
	/// Deletes the signed-in user's account, with their profile, profile image and shelves.
	/// </summary>
	/// <remarks>Cannot be undone. Books and videos stay in the shared catalogue for other users.</remarks>
	/// <response code="204">The account was deleted.</response>
	/// <response code="400">The password is missing or wrong.</response>
	/// <response code="401">The caller is not signed in.</response>
	/// <response code="404">The account no longer exists.</response>
	[HttpDelete]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> DeleteAccount([FromBody] DeleteAccountRequest request, CancellationToken cancellationToken)
	{
		var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
		var result = await accountService.DeleteAccountAsync(userId, request.Password, cancellationToken);
		switch (result)
		{
			case DeleteAccountResult.NotFound:
				return NotFound();
			case DeleteAccountResult.WrongPassword:
				ModelState.AddModelError(nameof(request.Password), "The password is wrong.");
				return ValidationProblem(ModelState);
			default:
				await signInManager.SignOutAsync();
				return NoContent();
		}
	}
}
