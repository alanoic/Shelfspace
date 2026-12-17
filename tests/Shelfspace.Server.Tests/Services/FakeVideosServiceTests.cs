using Shelfspace.Server.DTOs.Videos;
using Shelfspace.Server.Services.Fake;

namespace Shelfspace.Server.Tests.Services;

[TestClass]
public sealed class FakeVideosServiceTests
{
	private readonly FakeVideosService _service = new();

	[TestMethod]
	public async Task SearchVideosAsync_ByTitle_ReturnsFilmsAndShows()
	{
		var videos = await _service.SearchVideosAsync(new VideoSearchQuery { Title = "  star trek " });

		Assert.HasCount(2, videos);
		CollectionAssert.AreEquivalent(new[] { VideoType.Movie, VideoType.Series }, videos.Select(v => v.Type).ToArray());
	}

	[TestMethod]
	public async Task SearchVideosAsync_TypeSeries_ReturnsOnlyShows()
	{
		var videos = await _service.SearchVideosAsync(new VideoSearchQuery { Title = "star", Type = VideoType.Series });

		Assert.HasCount(1, videos);
		Assert.AreEqual("Star Trek: The Next Generation", videos[0].Title);
	}

	[TestMethod]
	public async Task SearchVideosAsync_Year_MatchesStartYear()
	{
		var videos = await _service.SearchVideosAsync(new VideoSearchQuery { Title = "star", Year = 2009 });

		Assert.HasCount(1, videos);
		Assert.AreEqual("tt0796366", videos[0].ImdbId);
	}

	[TestMethod]
	public async Task SearchVideosAsync_NoTitle_Throws()
	{
		await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.SearchVideosAsync(new VideoSearchQuery()));
	}

	[TestMethod]
	public async Task GetVideoAsync_KnownId_ReturnsDetails()
	{
		var video = await _service.GetVideoAsync("TT8111088");

		Assert.IsNotNull(video);
		Assert.AreEqual("The Mandalorian", video.Title);
		Assert.AreEqual(3, video.TotalSeasons);
	}

	[TestMethod]
	public async Task GetVideoAsync_UnknownId_ReturnsNull()
	{
		Assert.IsNull(await _service.GetVideoAsync("tt0000000"));
	}
}
