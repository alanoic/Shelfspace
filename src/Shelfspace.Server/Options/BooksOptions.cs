namespace Shelfspace.Server.Options;

/// <summary>
/// Specifies the source used to retrieve books.
/// </summary>
/// <remarks>Use Fake for a built-in catalogue that requires no network or API key, Google to retrieve books
/// from the Google Books API (needs a key), or OpenLibrary to retrieve them from Open Library (no key).</remarks>
public enum BooksSource
{
	///<summary>
	///A small built-in catalogue; needs no network or API key.
	///</summary>
	Fake,

	/// <summary>
	/// The Google Books API.
	/// </summary>
	Google,

	/// <summary>
	/// The Open Library search API; needs no API key.
	/// </summary>
	OpenLibrary,
}

/// <summary>
/// Settings for book search, bound from the "Books" configuration section.
/// </summary>
public sealed class BooksOptions
{
	/// <summary>
	/// The name of the configuration section for books.
	/// </summary>
	public const string SectionName = "Books";

	/// <summary>
	/// Gets or sets the source used to provide book data.
	/// </summary>
	public BooksSource Source { get; set; } = BooksSource.Fake;

	/// <summary>
	/// Gets or sets the base URL for the Google Books API.
	/// </summary>
	public Uri? GoogleBooksApiUrl { get; set; }

	/// <summary>
	/// Google Books API key. Required when <see cref="Source"/> is <see cref="BooksSource.Google"/>; not used by the fake source.
	/// Keep it in user secrets or an environment variable (Books__GoogleBooksApiKey), not in appsettings.
	/// </summary>
	public string? GoogleBooksApiKey { get; set; }

	/// <summary>
	/// Gets or sets the URL of the Open Library search API, such as https://openlibrary.org/search.json.
	/// </summary>
	public Uri? OpenLibraryApiUrl { get; set; }

	/// <summary>
	/// Gets or sets the base URL of Open Library cover images, such as https://covers.openlibrary.org/b/id/.
	/// </summary>
	public Uri? OpenLibraryCoversUrl { get; set; }

	/// <summary>
	/// A contact (an email address or URL) sent in the User-Agent to Open Library, which then allows about
	/// 3 requests a second instead of 1. Optional; set it in user secrets or Books__OpenLibraryContact, not in appsettings.
	/// </summary>
	public string? OpenLibraryContact { get; set; }

	/// <summary>
	/// Only books in this language are returned.
	/// </summary>
	public string Language { get; set; } = "en";

	/// <summary>
	/// The most books a search returns.
	/// </summary>
	public int MaxResults { get; set; } = 10;
}
