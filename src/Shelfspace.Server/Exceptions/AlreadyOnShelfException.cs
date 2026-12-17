namespace Shelfspace.Server.Exceptions;

/// <summary>
/// The user already has this book or video on their shelf.
/// </summary>
public sealed class AlreadyOnShelfException(string message, Exception? innerException = null) : Exception(message, innerException);
