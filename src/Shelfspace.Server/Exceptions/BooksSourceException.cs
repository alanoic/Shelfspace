namespace Shelfspace.Server.Exceptions;

/// <summary>
/// The external book source failed to answer a search.
/// </summary>
public sealed class BooksSourceException(string message, Exception? innerException = null) : Exception(message, innerException);
