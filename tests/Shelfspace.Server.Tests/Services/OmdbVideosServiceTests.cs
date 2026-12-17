using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Shelfspace.Server.DTOs.Videos;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Options;
using Shelfspace.Server.Services.Implementations;
using MsOptions = Microsoft.Extensions.Options.Options;

namespace Shelfspace.Server.Tests.Services;

[TestClass]
public sealed class OmdbVideosServiceTests
{
	private const string SearchJson = """
		{
		  "Search": [
			{ "Title": "Star Wars", "Year": "1977", "imdbID": "tt0076759", "Type": "movie", "Poster": "http://img/sw.jpg" },
			{ "Title": "Star Wars: Andor", "Year": "2022–2025", "imdbID": "tt9253284", "Type": "series", "Poster": "N/A" },
			{ "Title": "Star Wars Battlefront", "Year": "2015", "imdbID": "tt4934374", "Type": "game", "Poster": "N/A" },
			{ "Title": "No Id", "Year": "2000", "Type": "movie" }
		  ],
		  "totalResults": "4",
		  "Response": "True"
		}
		""";

	private const string SeriesJson = """
		{
		  "Title": "The Mandalorian", "Year": "2019–2023", "Released": "12 Nov 2019", "Runtime": "40 min",
		  "Genre": "Action, Adventure, Fantasy", "Director": "N/A", "Writer": "Jon Favreau",
		  "Actors": "Pedro Pascal, Katee Sackhoff", "Plot": "A lone bounty hunter.", "Language": "English",
		  "Poster": "http://img/mando.jpg", "imdbID": "tt8111088", "Type": "series", "totalSeasons": "3", "Response": "True"
		}
		""";

	[TestMethod]
	public async Task SearchVideosAsync_MapsFilmsAndShows_DropsOtherTypes()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, SearchJson));

		var videos = await service.SearchVideosAsync(new VideoSearchQuery { Title = "star wars" });

		Assert.HasCount(2, videos);
		Assert.AreEqual("tt0076759", videos[0].ImdbId);
		Assert.AreEqual(VideoType.Movie, videos[0].Type);
		Assert.AreEqual("http://img/sw.jpg", videos[0].Poster);
		Assert.AreEqual(VideoType.Series, videos[1].Type);
		Assert.AreEqual("2022–2025", videos[1].Year);
		Assert.IsNull(videos[1].Poster);
	}

	[TestMethod]
	public async Task SearchVideosAsync_BuildsEscapedQueryWithFiltersAndKey()
	{
		var handler = new StubHandler(HttpStatusCode.OK, """{ "Response": "False", "Error": "Movie not found!" }""");
		var service = CreateService(handler, apiKey: "test-key");

		var videos = await service.SearchVideosAsync(new VideoSearchQuery { Title = " Fast & Furious ", Type = VideoType.Series, Year = 2001, Page = 2 });

		Assert.IsEmpty(videos);
		var uri = handler.LastRequestUri!;
		Assert.AreEqual("www.omdbapi.com", uri.Host);
		StringAssert.Contains(uri.Query, "s=Fast%20%26%20Furious&");
		StringAssert.Contains(uri.Query, "&page=2");
		StringAssert.Contains(uri.Query, "&type=series");
		StringAssert.Contains(uri.Query, "&y=2001");
		StringAssert.Contains(uri.Query, "&apikey=test-key");
	}

	[TestMethod]
	public async Task SearchVideosAsync_NoTitle_Throws()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, "{}"));

		await Assert.ThrowsExactlyAsync<ArgumentException>(
			() => service.SearchVideosAsync(new VideoSearchQuery { Title = "  " }));
	}

	[TestMethod]
	public async Task SearchVideosAsync_ErrorStatus_ThrowsVideosSourceException()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.Unauthorized, """{ "Response": "False", "Error": "Invalid API key!" }"""));

		await Assert.ThrowsExactlyAsync<VideosSourceException>(
			() => service.SearchVideosAsync(new VideoSearchQuery { Title = "Alien" }));
	}

	[TestMethod]
	public async Task SearchVideosAsync_InvalidJson_ThrowsVideosSourceException()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, "not json"));

		await Assert.ThrowsExactlyAsync<VideosSourceException>(
			() => service.SearchVideosAsync(new VideoSearchQuery { Title = "Alien" }));
	}

	[TestMethod]
	public async Task GetVideoAsync_Series_MapsDetails()
	{
		var handler = new StubHandler(HttpStatusCode.OK, SeriesJson);
		var service = CreateService(handler);

		var video = await service.GetVideoAsync("tt8111088");

		Assert.IsNotNull(video);
		StringAssert.Contains(handler.LastRequestUri!.Query, "i=tt8111088&plot=full");
		Assert.AreEqual(VideoType.Series, video.Type);
		Assert.AreEqual(new DateOnly(2019, 11, 12), video.Released);
		Assert.AreEqual(40, video.RuntimeMinutes);
		Assert.AreEqual(3, video.TotalSeasons);
		Assert.IsEmpty(video.Directors);
		CollectionAssert.AreEqual(new[] { "Action", "Adventure", "Fantasy" }, video.Genres.ToArray());
		CollectionAssert.AreEqual(new[] { "Pedro Pascal", "Katee Sackhoff" }, video.Actors.ToArray());
	}

	[TestMethod]
	public async Task GetVideoAsync_UnknownId_ReturnsNull()
	{
		var service = CreateService(new StubHandler(HttpStatusCode.OK, """{ "Response": "False", "Error": "Incorrect IMDb ID." }"""));

		var video = await service.GetVideoAsync("tt0000000");

		Assert.IsNull(video);
	}

	[TestMethod]
	public void ToVideo_Episode_ReturnsNull()
	{
		var video = OmdbVideosService.ToVideo(new OmdbTitleResponse { ImdbId = "tt1", Type = "episode", Response = "True" });

		Assert.IsNull(video);
	}

	[TestMethod]
	public void ToVideo_Movie_IgnoresTotalSeasonsAndUnknownValues()
	{
		var video = OmdbVideosService.ToVideo(new OmdbTitleResponse
		{
			ImdbId = "tt0076759",
			Type = "movie",
			Released = "N/A",
			Runtime = "N/A",
			TotalSeasons = "2",
			Language = "N/A",
		});

		Assert.IsNotNull(video);
		Assert.IsNull(video.Released);
		Assert.IsNull(video.RuntimeMinutes);
		Assert.IsNull(video.TotalSeasons);
		Assert.IsEmpty(video.Languages);
	}

	private static OmdbVideosService CreateService(StubHandler handler, string apiKey = "unused-key")
	{
		var options = MsOptions.Create(new VideosOptions
		{
			Source = VideosSource.Omdb,
			OmdbApiUrl = new Uri("https://www.omdbapi.com/"),
			OmdbApiKey = apiKey,
		});
		return new OmdbVideosService(new HttpClient(handler), options, NullLogger<OmdbVideosService>.Instance);
	}

	private sealed class StubHandler(HttpStatusCode statusCode, string body) : HttpMessageHandler
	{
		public Uri? LastRequestUri { get; private set; }

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			LastRequestUri = request.RequestUri;
			return Task.FromResult(new HttpResponseMessage(statusCode)
			{
				Content = new StringContent(body, Encoding.UTF8, "application/json"),
			});
		}
	}
}
