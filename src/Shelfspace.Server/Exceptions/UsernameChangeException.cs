namespace Shelfspace.Server.Exceptions;

/// <summary>
/// A save tried to change the username of an existing profile, which is never allowed.
/// </summary>
public sealed class UsernameChangeException(string username)
	: Exception($"The username {username} can't be changed.");
