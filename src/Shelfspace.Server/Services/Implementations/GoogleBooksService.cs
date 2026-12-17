using System.Net;
using Microsoft.Extensions.Options;
using Shelfspace.Server.DTOs.Books;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Options;

namespace Shelfspace.Server.Services.Implementations;

/// <summary>
/// Searches books through the Google Books API.
/// </summary>
public sealed class GoogleBooksService(HttpClient httpClient, IOptions<BooksOptions> options, ILogger<GoogleBooksService> logger) : IBooksService
{
	private readonly BooksOptions _options = options.Value;

	/// <inheritdoc/>
	public async Task<IReadOnlyList<BookDto>> SearchBooksAsync(BookSearchQuery query, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(query);
		if (!query.HasAnyCriteria)
		{
			throw new ArgumentException("At least one search parameter (author, title, isbn) must be provided.", nameof(query));
		}

		var requestUri = BuildRequestUri(query);

		GoogleVolumesResponse? response;
		try
		{
			using var httpResponse = await httpClient.GetAsync(requestUri, cancellationToken);
			if (!httpResponse.IsSuccessStatusCode)
			{
				logger.LogWarning("Google Books API answered {StatusCode}.", (int)httpResponse.StatusCode);
				throw new BooksSourceException("Failed to fetch books from the Google Books API.");
			}

			response = await httpResponse.Content.ReadFromJsonAsync<GoogleVolumesResponse>(cancellationToken);
		}
		catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException
			|| (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
		{
			throw new BooksSourceException("Failed to fetch books from the Google Books API.", ex);
		}

		return SelectBestMatches(response?.Items ?? []);
	}

	/// <inheritdoc/>
	public async Task<BookDto?> GetBookAsync(string id, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(id);

		GoogleVolume? volume;
		try
		{
			using var httpResponse = await httpClient.GetAsync(BuildVolumeUri(id), cancellationToken);
			if (httpResponse.StatusCode == HttpStatusCode.NotFound)
			{
				return null;
			}
			if (!httpResponse.IsSuccessStatusCode)
			{
				logger.LogWarning("Google Books API answered {StatusCode}.", (int)httpResponse.StatusCode);
				throw new BooksSourceException("Failed to fetch the book from the Google Books API.");
			}

			volume = await httpResponse.Content.ReadFromJsonAsync<GoogleVolume>(cancellationToken);
		}
		catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException
			|| (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
		{
			throw new BooksSourceException("Failed to fetch the book from the Google Books API.", ex);
		}

		return volume is { Id: { Length: > 0 }, VolumeInfo: not null } ? ToBook(volume) : null;
	}

	/// <summary>
	/// Builds the Google Books API URI of a single volume.
	/// </summary>
	/// <param name="id">The volume identifier.</param>
	/// <returns>The escaped volume URI with the API key.</returns>
	internal string BuildVolumeUri(string id) =>
		$"{_options.GoogleBooksApiUrl!.AbsoluteUri.TrimEnd('/')}/{Uri.EscapeDataString(id.Trim())}"
			+ $"?key={Uri.EscapeDataString(_options.GoogleBooksApiKey!)}";

	/// <summary>
	/// Builds the Google Books API URI for a book search.
	/// </summary>
	/// <param name="query">The book search criteria used to build the URI.</param>
	/// <returns>The escaped Google Books API URI containing the search terms and configured request parameters.</returns>
	internal string BuildRequestUri(BookSearchQuery query)
	{
		var terms = new List<string>(3);
		if (!string.IsNullOrWhiteSpace(query.Author))
		{
			terms.Add($"inauthor:\"{Sanitize(query.Author)}\"");
		}
		if (!string.IsNullOrWhiteSpace(query.Title))
		{
			terms.Add($"intitle:\"{Sanitize(query.Title)}\"");
		}
		if (!string.IsNullOrWhiteSpace(query.Isbn))
		{
			// Google matches ISBNs without separators.
			terms.Add($"isbn:{Sanitize(query.Isbn).Replace("-", "").Replace(" ", "")}");
		}

		// AddBooks validates on start that the URL and key are set when the source is Google.
		return $"{_options.GoogleBooksApiUrl!.AbsoluteUri}?q={Uri.EscapeDataString(string.Join(' ', terms))}"
			+ $"&maxResults={_options.MaxResults}"
			+ $"&langRestrict={Uri.EscapeDataString(_options.Language)}"
			+ "&printType=books"
			+ $"&key={Uri.EscapeDataString(_options.GoogleBooksApiKey!)}";
	}

	/// <summary>
	/// Selects the best available books that match the configured language and have a positive page count.
	/// </summary>
	/// <param name="volumes">The Google Books volumes to filter and convert.</param>
	/// <returns>A read-only list of matching books, ordered by descending page count. Volumes without an id are left out.</returns>
	internal IReadOnlyList<BookDto> SelectBestMatches(IEnumerable<GoogleVolume> volumes) =>
		[.. volumes
			.Where(volume => !string.IsNullOrEmpty(volume.Id)
				&& volume.VolumeInfo is { } info
				&& string.Equals(info.Language, _options.Language, StringComparison.OrdinalIgnoreCase)
				&& info.PageCount > 0)
			.OrderByDescending(volume => volume.VolumeInfo!.PageCount)
			.Take(_options.MaxResults)
			.Select(ToBook)];

	/// <summary>
	/// Creates a book DTO from a Google Books volume that has an id and volume information.
	/// </summary>
	/// <param name="volume">The Google Books volume.</param>
	/// <returns>A book DTO populated with the volume's metadata and identifiers.</returns>
	private static BookDto ToBook(GoogleVolume volume) => ToBook(volume.Id!, volume.VolumeInfo!);

	/// <summary>
	/// Creates a book DTO from Google Books volume information.
	/// </summary>
	/// <param name="id">The volume identifier.</param>
	/// <param name="info">The Google Books volume information.</param>
	/// <returns>A book DTO populated with the volume's metadata and identifiers.</returns>
	private static BookDto ToBook(string id, GoogleVolumeInfo info) => new()
	{
		Id = id,
		Title = info.Title,
		Subtitle = info.Subtitle,
		Authors = info.Authors ?? [],
		Categories = info.Categories ?? [],
		Description = info.Description,
		PageCount = info.PageCount,
		Language = info.Language,
		Isbn10 = FindIdentifier(info, "ISBN_10"),
		Isbn13 = FindIdentifier(info, "ISBN_13"),
		Publisher = info.Publisher,
		PublishedDate = info.PublishedDate,
		SmallThumbnail = info.ImageLinks?.SmallThumbnail,
		Thumbnail = info.ImageLinks?.Thumbnail,
	};

	/// <summary>
	/// Finds the identifier that matches the specified industry identifier type.
	/// </summary>
	/// <param name="info">The Google volume information to search.</param>
	/// <param name="type">The industry identifier type to match.</param>
	/// <returns>The matching identifier, or <see langword="null"/> when no match is found.</returns>
	private static string? FindIdentifier(GoogleVolumeInfo info, string type) => info.IndustryIdentifiers?.FirstOrDefault(id => id.Type == type)?.Identifier;

	/// <summary>
	/// Removes surrounding whitespace and double quotation marks.
	/// </summary>
	/// <param name="value">The string to sanitize.</param>
	/// <returns>The trimmed string without double quotation marks.</returns>
	private static string Sanitize(string value) => value.Trim().Replace("\"", "");
}
