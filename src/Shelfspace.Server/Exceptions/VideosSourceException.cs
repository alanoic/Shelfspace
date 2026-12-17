namespace Shelfspace.Server.Exceptions;

/// <summary>
/// The external video source failed to answer a search or lookup.
/// </summary>
public sealed class VideosSourceException(string message, Exception? innerException = null) : Exception(message, innerException);
