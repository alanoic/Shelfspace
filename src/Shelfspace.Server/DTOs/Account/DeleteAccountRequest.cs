using System.ComponentModel.DataAnnotations;

namespace Shelfspace.Server.DTOs.Account;

/// <summary>
/// Confirms deleting the signed-in user's account.
/// </summary>
public sealed record DeleteAccountRequest
{
	/// <summary>
	/// Gets or initializes the user's current password.
	/// </summary>
	[Required]
	public required string Password { get; init; }
}
