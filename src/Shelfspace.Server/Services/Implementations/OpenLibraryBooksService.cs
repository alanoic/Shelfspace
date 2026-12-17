using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using Shelfspace.Server.DTOs.Books;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Options;

namespace Shelfspace.Server.Services.Implementations;

/// <summary>
/// Searches books through the Open Library search API. Needs no API key.
/// </summary>
/// <remarks>Each result is a work with the edition Open Library picks as the best match for the query and language;
/// the ISBNs, publisher and date come from that edition. Search results carry no description.</remarks>
public sealed partial class OpenLibraryBooksService(HttpClient httpClient, IOptions<BooksOptions> options, ILogger<OpenLibraryBooksService> logger) : IBooksService
{
	/// <summary>
	/// The prefix of an edition key in search results, as in /books/OL7353617M. <see cref="BookDto.Id"/> leaves it out.
	/// </summary>
	private const string EditionKeyPrefix = "/books/";
	/// <summary>
	/// The most subjects copied into <see cref="BookDto.Categories"/>; Open Library lists dozens per work.
	/// </summary>
	internal const int MaxCategories = 5;

	/// <summary>
	/// The search fields Shelfspace reads, so Open Library does not send every field it has.
	/// </summary>
	private const string Fields = "key,title,subtitle,author_name,subject,number_of_pages_median,first_publish_year,cover_i,"
		+ "editions,editions.key,editions.title,editions.subtitle,editions.isbn,editions.language,editions.publisher,editions.publish_date,editions.cover_i";

	/// <summary>
	/// Open Library's MARC language codes (ISO 639-2/B) mapped to two-letter codes. A fixed table, so it works
	/// without ICU data (invariant globalization in slim containers). Extend it when a language is missing.
	/// </summary>
	private static readonly Dictionary<string, string> MarcLanguageCodes = new(StringComparer.OrdinalIgnoreCase)
	{
		["alb"] = "sq",
		["ara"] = "ar",
		["arm"] = "hy",
		["baq"] = "eu",
		["bul"] = "bg",
		["cat"] = "ca",
		["chi"] = "zh",
		["cze"] = "cs",
		["dan"] = "da",
		["dut"] = "nl",
		["eng"] = "en",
		["est"] = "et",
		["fin"] = "fi",
		["fre"] = "fr",
		["geo"] = "ka",
		["ger"] = "de",
		["gle"] = "ga",
		["gre"] = "el",
		["heb"] = "he",
		["hin"] = "hi",
		["hrv"] = "hr",
		["hun"] = "hu",
		["ice"] = "is",
		["ind"] = "id",
		["ita"] = "it",
		["jpn"] = "ja",
		["kor"] = "ko",
		["lat"] = "la",
		["lav"] = "lv",
		["lit"] = "lt",
		["mac"] = "mk",
		["may"] = "ms",
		["nor"] = "no",
		["per"] = "fa",
		["pol"] = "pl",
		["por"] = "pt",
		["rum"] = "ro",
		["rus"] = "ru",
		["slo"] = "sk",
		["slv"] = "sl",
		["spa"] = "es",
		["srp"] = "sr",
		["swe"] = "sv",
		["tha"] = "th",
		["tur"] = "tr",
		["ukr"] = "uk",
		["vie"] = "vi",
		["wel"] = "cy",
	};

	private readonly BooksOptions _options = options.Value;

	/// <inheritdoc/>
	public async Task<IReadOnlyList<BookDto>> SearchBooksAsync(BookSearchQuery query, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(query);
		if (!query.HasAnyCriteria)
		{
			throw new ArgumentException("At least one search parameter (author, title, isbn) must be provided.", nameof(query));
		}

		OpenLibrarySearchResponse? response;
		try
		{
			using var httpResponse = await httpClient.GetAsync(BuildRequestUri(query), cancellationToken);
			if (!httpResponse.IsSuccessStatusCode)
			{
				logger.LogWarning("Open Library API answered {StatusCode}.", (int)httpResponse.StatusCode);
				throw new BooksSourceException("Failed to fetch books from the Open Library API.");
			}

			response = await httpResponse.Content.ReadFromJsonAsync<OpenLibrarySearchResponse>(cancellationToken);
		}
		catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException
			|| (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
		{
			throw new BooksSourceException("Failed to fetch books from the Open Library API.", ex);
		}

		return SelectMatches(response?.Docs ?? []);
	}

	/// <inheritdoc/>
	/// <remarks>The identifier is an edition key such as OL7353617M; anything else matches no book.</remarks>
	public async Task<BookDto?> GetBookAsync(string id, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(id);
		id = id.Trim();
		if (!EditionKeyPattern().IsMatch(id))
		{
			return null;
		}

		OpenLibrarySearchResponse? response;
		try
		{
			using var httpResponse = await httpClient.GetAsync(BuildEditionUri(id), cancellationToken);
			if (!httpResponse.IsSuccessStatusCode)
			{
				logger.LogWarning("Open Library API answered {StatusCode}.", (int)httpResponse.StatusCode);
				throw new BooksSourceException("Failed to fetch the book from the Open Library API.");
			}

			response = await httpResponse.Content.ReadFromJsonAsync<OpenLibrarySearchResponse>(cancellationToken);
		}
		catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException
			|| (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
		{
			throw new BooksSourceException("Failed to fetch the book from the Open Library API.", ex);
		}

		var editionKey = EditionKeyPrefix + id;
		foreach (var work in response?.Docs ?? [])
		{
			var edition = work.Editions?.Docs?.FirstOrDefault(edition => edition.Key == editionKey);
			if (edition is not null)
			{
				var language = edition.Language?.Select(ToTwoLetterLanguage).FirstOrDefault(code => code is not null);
				return ToBook(work, edition, language);
			}
		}
		return null;
	}

	/// <summary>
	/// Builds the Open Library search URI that finds the work of one edition, with that edition as its match.
	/// </summary>
	/// <param name="editionKey">The edition key, such as OL7353617M.</param>
	/// <returns>The escaped Open Library search URI.</returns>
	internal string BuildEditionUri(string editionKey) =>
		_options.OpenLibraryApiUrl!.AbsoluteUri
			+ $"?q={Uri.EscapeDataString($"edition_key:{editionKey}")}"
			+ "&limit=1"
			+ $"&fields={Fields}";

	/// <summary>
	/// Builds the Open Library search URI for a book search.
	/// </summary>
	/// <param name="query">The book search criteria used to build the URI.</param>
	/// <returns>The escaped Open Library search URI.</returns>
	internal string BuildRequestUri(BookSearchQuery query)
	{
		// AddBooks validates on start that the URL is set when the source is Open Library.
		var uri = _options.OpenLibraryApiUrl!.AbsoluteUri + "?";
		if (!string.IsNullOrWhiteSpace(query.Author))
		{
			uri += $"author={Uri.EscapeDataString(query.Author.Trim())}&";
		}
		if (!string.IsNullOrWhiteSpace(query.Title))
		{
			uri += $"title={Uri.EscapeDataString(query.Title.Trim())}&";
		}
		if (!string.IsNullOrWhiteSpace(query.Isbn))
		{
			uri += $"isbn={Uri.EscapeDataString(query.Isbn.Trim().Replace("-", "").Replace(" ", ""))}&";
		}
		else
		{
			// Only match editions that have an ISBN. Otherwise Open Library often picks an audiobook
			// or a century-old printing as the matched edition, which leaves the ISBNs empty.
			uri += $"q={Uri.EscapeDataString("isbn:*")}&";
		}

		return uri
			+ $"lang={Uri.EscapeDataString(_options.Language)}"
			+ $"&limit={_options.MaxResults}"
			+ $"&fields={Fields}";
	}

	/// <summary>
	/// Converts the works whose matched edition is in the configured language, keeping Open Library's ranking.
	/// </summary>
	/// <param name="works">The Open Library works to filter and convert.</param>
	/// <returns>At most <see cref="BooksOptions.MaxResults"/> books.</returns>
	internal IReadOnlyList<BookDto> SelectMatches(IEnumerable<OpenLibraryWork> works) =>
		[.. works
			.Select(work => (Work: work, Edition: work.Editions?.Docs?.FirstOrDefault()))
			.Where(match => match.Edition?.Key?.StartsWith(EditionKeyPrefix, StringComparison.Ordinal) == true
				&& (match.Edition.Language?.Any(code =>
					string.Equals(ToTwoLetterLanguage(code), _options.Language, StringComparison.OrdinalIgnoreCase)) ?? false))
			.Take(_options.MaxResults)
			.Select(match => ToBook(match.Work, match.Edition!, _options.Language))];

	/// <summary>
	/// Creates a book DTO from an Open Library work and its matched edition, whose key must start with <see cref="EditionKeyPrefix"/>.
	/// </summary>
	private BookDto ToBook(OpenLibraryWork work, OpenLibraryEdition edition, string? language)
	{
		var coverId = edition.CoverId ?? work.CoverId;
		return new()
		{
			Id = edition.Key![EditionKeyPrefix.Length..],
			Title = edition.Title ?? work.Title,
			Subtitle = edition.Subtitle ?? work.Subtitle,
			Authors = work.AuthorName ?? [],
			Categories = [.. (work.Subject ?? []).Take(MaxCategories)],
			PageCount = work.NumberOfPagesMedian,
			Language = language,
			Isbn10 = edition.Isbn?.FirstOrDefault(isbn => isbn.Length == 10),
			Isbn13 = edition.Isbn?.FirstOrDefault(isbn => isbn.Length == 13),
			Publisher = edition.Publisher?.FirstOrDefault(),
			// Open Library writes "xxxx" for unknown dates.
			PublishedDate = edition.PublishDate?.FirstOrDefault(date => date.Any(char.IsAsciiDigit))
				?? work.FirstPublishYear?.ToString(CultureInfo.InvariantCulture),
			SmallThumbnail = CoverUrl(coverId, "S"),
			Thumbnail = CoverUrl(coverId, "M"),
		};
	}

	/// <summary>
	/// Builds an Open Library cover URL, such as https://covers.openlibrary.org/b/id/123-M.jpg.
	/// </summary>
	private string? CoverUrl(long? coverId, string size) =>
		coverId is { } id && _options.OpenLibraryCoversUrl is { } baseUrl
			? $"{baseUrl.AbsoluteUri.TrimEnd('/')}/{id}-{size}.jpg"
			: null;

	/// <summary>
	/// Converts an Open Library (MARC) language code such as "eng" or "fre" to a two-letter code such as "en" or "fr".
	/// </summary>
	internal static string? ToTwoLetterLanguage(string code) =>
		MarcLanguageCodes.TryGetValue(code, out var twoLetter) ? twoLetter : null;

	/// <summary>
	/// Matches an Open Library edition key, such as OL7353617M.
	/// </summary>
	[GeneratedRegex("^OL[0-9]{1,12}M$")]
	private static partial Regex EditionKeyPattern();
}
