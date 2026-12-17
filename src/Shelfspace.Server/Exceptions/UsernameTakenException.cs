namespace Shelfspace.Server.Exceptions;

/// <summary>
/// Another profile already has the requested username (ignoring case).
/// </summary>
public sealed class UsernameTakenException(string username, Exception? innerException = null)
	: Exception($"The username {username} is already taken.", innerException);
