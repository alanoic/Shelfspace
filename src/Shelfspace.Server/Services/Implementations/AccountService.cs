using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shelfspace.Server.Context;

namespace Shelfspace.Server.Services.Implementations;

/// <summary>
/// Deletes accounts through Identity's <see cref="UserManager{TUser}"/>; the database cascades the delete to the
/// user's profile and shelves.
/// </summary>
public sealed class AccountService(
	UserManager<IdentityUser> userManager,
	ApplicationDbContext dbContext,
	IImageStore imageStore,
	ILogger<AccountService> logger) : IAccountService
{
	/// <inheritdoc/>
	public async Task<DeleteAccountResult> DeleteAccountAsync(string userId, string password, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);
		ArgumentException.ThrowIfNullOrEmpty(password);

		var user = await userManager.FindByIdAsync(userId);
		if (user is null)
		{
			return DeleteAccountResult.NotFound;
		}
		if (!await userManager.CheckPasswordAsync(user, password))
		{
			return DeleteAccountResult.WrongPassword;
		}

		var avatarKey = await dbContext.Profiles
			.Where(p => p.UserId == userId)
			.Select(p => p.AvatarKey)
			.FirstOrDefaultAsync(cancellationToken);

		var result = await userManager.DeleteAsync(user);
		if (!result.Succeeded)
		{
			var errors = string.Join(" ", result.Errors.Select(error => error.Description));
			logger.LogError("Deleting user {UserId} failed: {Errors}", userId, errors);
			throw new InvalidOperationException($"The account could not be deleted. {errors}");
		}

		if (avatarKey is not null)
		{
			await imageStore.DeleteAsync(avatarKey, CancellationToken.None);
		}
		return DeleteAccountResult.Deleted;
	}
}
