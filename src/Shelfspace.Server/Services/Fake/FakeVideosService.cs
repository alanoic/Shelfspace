using Shelfspace.Server.DTOs.Videos;

namespace Shelfspace.Server.Services.Fake;

/// <summary>
/// Searches a small built-in catalogue of films and shows, for development and tests without an OMDb API key.
/// </summary>
public sealed class FakeVideosService : IVideosService
{
	/// <summary>
	/// Gets the collection of sample videos.
	/// </summary>
	private static readonly IReadOnlyList<VideoDto> Videos =
	[
		new()
		{
			ImdbId = "tt0076759",
			Title = "Star Wars: Episode IV - A New Hope",
			Type = VideoType.Movie,
			Year = "1977",
			Released = new DateOnly(1977, 5, 25),
			RuntimeMinutes = 121,
			Genres = ["Action", "Adventure", "Fantasy"],
			Directors = ["George Lucas"],
			Writers = ["George Lucas"],
			Actors = ["Mark Hamill", "Harrison Ford", "Carrie Fisher"],
			Plot = "A farm boy joins a rebellion against a galactic empire.",
			Languages = ["English"],
		},
		new()
		{
			ImdbId = "tt8111088",
			Title = "The Mandalorian",
			Type = VideoType.Series,
			Year = "2019–2023",
			Released = new DateOnly(2019, 11, 12),
			RuntimeMinutes = 40,
			TotalSeasons = 3,
			Genres = ["Action", "Adventure", "Fantasy"],
			Writers = ["Jon Favreau"],
			Actors = ["Pedro Pascal", "Katee Sackhoff", "Carl Weathers"],
			Plot = "A lone bounty hunter protects a mysterious child.",
			Languages = ["English"],
		},
		new()
		{
			ImdbId = "tt0796366",
			Title = "Star Trek",
			Type = VideoType.Movie,
			Year = "2009",
			Released = new DateOnly(2009, 5, 8),
			RuntimeMinutes = 127,
			Genres = ["Action", "Adventure", "Sci-Fi"],
			Directors = ["J.J. Abrams"],
			Writers = ["Roberto Orci", "Alex Kurtzman"],
			Actors = ["Chris Pine", "Zachary Quinto", "Simon Pegg"],
			Plot = "Aboard the USS Enterprise, the crew encounters a Romulan threat.",
			Languages = ["English"],
		},
		new()
		{
			ImdbId = "tt0092455",
			Title = "Star Trek: The Next Generation",
			Type = VideoType.Series,
			Year = "1987–1994",
			Released = new DateOnly(1987, 9, 28),
			RuntimeMinutes = 44,
			TotalSeasons = 7,
			Genres = ["Action", "Adventure", "Drama"],
			Writers = ["Gene Roddenberry"],
			Actors = ["Patrick Stewart", "Jonathan Frakes", "Brent Spiner"],
			Plot = "The crew of the Enterprise-D explores the galaxy a century after Kirk.",
			Languages = ["English"],
		},
	];

	/// <inheritdoc/>
	public Task<IReadOnlyList<VideoSummaryDto>> SearchVideosAsync(VideoSearchQuery query, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(query);
		if (!query.HasTitle)
		{
			throw new ArgumentException("The search parameter title must be provided.", nameof(query));
		}

		var title = query.Title!.Trim();
		var year = query.Year?.ToString(System.Globalization.CultureInfo.InvariantCulture);

		IReadOnlyList<VideoSummaryDto> matches = [.. Videos
			.Where(video => video.Title?.Contains(title, StringComparison.OrdinalIgnoreCase) ?? false)
			.Where(video => query.Type is null || video.Type == query.Type)
			.Where(video => year is null || (video.Year?.StartsWith(year, StringComparison.Ordinal) ?? false))
			.Skip((query.Page - 1) * 10)
			.Take(10)
			.Select(video => new VideoSummaryDto
			{
				ImdbId = video.ImdbId,
				Title = video.Title,
				Type = video.Type,
				Year = video.Year,
				Poster = video.Poster,
			})];

		return Task.FromResult(matches);
	}

	/// <inheritdoc/>
	public Task<VideoDto?> GetVideoAsync(string imdbId, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(imdbId);

		var id = imdbId.Trim();
		return Task.FromResult(Videos.FirstOrDefault(video => string.Equals(video.ImdbId, id, StringComparison.OrdinalIgnoreCase)));
	}
}
