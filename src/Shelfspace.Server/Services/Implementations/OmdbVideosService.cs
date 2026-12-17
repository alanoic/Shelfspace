using System.Globalization;
using Microsoft.Extensions.Options;
using Shelfspace.Server.DTOs.Videos;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Options;

namespace Shelfspace.Server.Services.Implementations;

/// <summary>
/// Searches films and shows through the OMDb API.
/// </summary>
public sealed class OmdbVideosService(HttpClient httpClient, IOptions<VideosOptions> options, ILogger<OmdbVideosService> logger) : IVideosService
{
	private const string NotAvailable = "N/A";

	private readonly VideosOptions _options = options.Value;

	/// <inheritdoc/>
	public async Task<IReadOnlyList<VideoSummaryDto>> SearchVideosAsync(VideoSearchQuery query, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(query);
		if (!query.HasTitle)
		{
			throw new ArgumentException("The search parameter title must be provided.", nameof(query));
		}

		var response = await GetAsync<OmdbSearchResponse>(BuildSearchUri(query), cancellationToken);
		if (!IsTrue(response?.Response))
		{
			// "Movie not found!" or "Too many results." both mean nothing to show.
			logger.LogDebug("OMDb search found nothing: {Error}", response?.Error);
			return [];
		}

		return [.. (response!.Search ?? [])
			.Select(ToSummary)
			.OfType<VideoSummaryDto>()];
	}

	/// <inheritdoc/>
	public async Task<VideoDto?> GetVideoAsync(string imdbId, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(imdbId);

		var response = await GetAsync<OmdbTitleResponse>(BuildTitleUri(imdbId.Trim()), cancellationToken);
		if (response is null || !IsTrue(response.Response))
		{
			logger.LogDebug("OMDb lookup found nothing: {Error}", response?.Error);
			return null;
		}

		return ToVideo(response);
	}

	/// <summary>
	/// Builds the OMDb API URI for a title search.
	/// </summary>
	/// <param name="query">The search criteria used to build the URI.</param>
	/// <returns>The escaped OMDb API URI with the search terms and API key.</returns>
	internal string BuildSearchUri(VideoSearchQuery query)
	{
		var uri = $"{BaseUri()}?s={Uri.EscapeDataString(query.Title!.Trim())}&page={query.Page}";
		if (query.Type is { } type)
		{
			uri += $"&type={ToOmdbType(type)}";
		}
		if (query.Year is { } year)
		{
			uri += $"&y={year}";
		}
		return uri + ApiKeyParameter();
	}

	/// <summary>
	/// Builds the OMDb API URI for looking up one title by IMDb identifier.
	/// </summary>
	/// <param name="imdbId">The IMDb identifier.</param>
	/// <returns>The escaped OMDb API URI with the identifier and API key.</returns>
	internal string BuildTitleUri(string imdbId) =>
		$"{BaseUri()}?i={Uri.EscapeDataString(imdbId)}&plot=full" + ApiKeyParameter();

	/// <summary>
	/// Sends a GET request to OMDb and reads the JSON answer, turning transport and format errors into a <see cref="VideosSourceException"/>.
	/// </summary>
	private async Task<T?> GetAsync<T>(string requestUri, CancellationToken cancellationToken)
	{
		try
		{
			using var httpResponse = await httpClient.GetAsync(requestUri, cancellationToken);
			if (!httpResponse.IsSuccessStatusCode)
			{
				// OMDb answers 401 for a bad key and when the daily request limit is reached.
				logger.LogWarning("OMDb API answered {StatusCode}.", (int)httpResponse.StatusCode);
				throw new VideosSourceException("Failed to fetch videos from the OMDb API.");
			}

			return await httpResponse.Content.ReadFromJsonAsync<T>(cancellationToken);
		}
		catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException
			|| (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
		{
			throw new VideosSourceException("Failed to fetch videos from the OMDb API.", ex);
		}
	}

	// AddVideos validates on start that the URL and key are set when the source is OMDb.
	private string BaseUri() => _options.OmdbApiUrl!.AbsoluteUri;

	private string ApiKeyParameter() => $"&apikey={Uri.EscapeDataString(_options.OmdbApiKey!)}";

	/// <summary>
	/// Maps an OMDb search result, or returns <see langword="null"/> for episodes, games and results without an IMDb identifier.
	/// </summary>
	private static VideoSummaryDto? ToSummary(OmdbSearchResult result) =>
		ParseType(result.Type) is { } type && Value(result.ImdbId) is { } imdbId
			? new()
			{
				ImdbId = imdbId,
				Title = Value(result.Title),
				Type = type,
				Year = Value(result.Year),
				Poster = Value(result.Poster),
			}
			: null;

	/// <summary>
	/// Maps an OMDb title, or returns <see langword="null"/> when it is not a film or show.
	/// </summary>
	internal static VideoDto? ToVideo(OmdbTitleResponse title) =>
		ParseType(title.Type) is { } type && Value(title.ImdbId) is { } imdbId
			? new()
			{
				ImdbId = imdbId,
				Title = Value(title.Title),
				Type = type,
				Year = Value(title.Year),
				Released = ParseDate(title.Released),
				RuntimeMinutes = ParseLeadingInt(title.Runtime),
				TotalSeasons = type == VideoType.Series ? ParseLeadingInt(title.TotalSeasons) : null,
				Genres = SplitList(title.Genre),
				Directors = SplitList(title.Director),
				Writers = SplitList(title.Writer),
				Actors = SplitList(title.Actors),
				Plot = Value(title.Plot),
				Languages = SplitList(title.Language),
				Poster = Value(title.Poster),
			}
			: null;

	private static bool IsTrue(string? value) => string.Equals(value, "True", StringComparison.OrdinalIgnoreCase);

	private static string ToOmdbType(VideoType type) => type switch
	{
		VideoType.Series => "series",
		_ => "movie",
	};

	private static VideoType? ParseType(string? type) => type?.ToLowerInvariant() switch
	{
		"movie" => VideoType.Movie,
		"series" => VideoType.Series,
		_ => null,
	};

	/// <summary>
	/// Returns the trimmed value, or <see langword="null"/> when it is empty or OMDb's "N/A".
	/// </summary>
	private static string? Value(string? value) =>
		string.IsNullOrWhiteSpace(value) || value.Trim() == NotAvailable ? null : value.Trim();

	/// <summary>
	/// Splits a comma-separated OMDb list such as "Action, Adventure", dropping empty entries.
	/// </summary>
	private static IReadOnlyList<string> SplitList(string? value) =>
		Value(value) is { } list
			? list.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			: [];

	/// <summary>
	/// Parses an OMDb date such as "25 May 1977".
	/// </summary>
	private static DateOnly? ParseDate(string? value) =>
		DateOnly.TryParseExact(Value(value), "dd MMM yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
			? date
			: null;

	/// <summary>
	/// Parses the number at the start of a value such as "121 min" or "1,234".
	/// </summary>
	private static int? ParseLeadingInt(string? value)
	{
		var text = Value(value)?.Split(' ')[0].Replace(",", "");
		return int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : null;
	}
}
