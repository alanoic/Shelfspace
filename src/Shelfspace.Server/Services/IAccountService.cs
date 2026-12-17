namespace Shelfspace.Server.Services;

/// <summary>
/// The outcome of <see cref="IAccountService.DeleteAccountAsync"/>.
/// </summary>
public enum DeleteAccountResult
{
	/// <summary>
	/// The account and everything it owned were deleted.
	/// </summary>
	Deleted,

	/// <summary>
	/// No account has that user id.
	/// </summary>
	NotFound,

	/// <summary>
	/// The password did not match, so nothing was deleted.
	/// </summary>
	WrongPassword,
}

/// <summary>
/// Manages a user's account beyond what the Identity endpoints offer.
/// </summary>
public interface IAccountService
{
	/// <summary>
	/// Deletes a user's account after checking their password. Their profile, profile image and shelves go with it;
	/// the shared book and video catalogue stays.
	/// </summary>
	/// <exception cref="ArgumentException">No user id or password was given.</exception>
	/// <exception cref="InvalidOperationException">Identity refused to delete the user.</exception>
	Task<DeleteAccountResult> DeleteAccountAsync(string userId, string password, CancellationToken cancellationToken = default);
}
