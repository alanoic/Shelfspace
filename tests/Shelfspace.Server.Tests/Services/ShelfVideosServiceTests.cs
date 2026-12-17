using Microsoft.EntityFrameworkCore;
using Shelfspace.Server.Context;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.DTOs.Videos;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Services.Fake;
using Shelfspace.Server.Services.Implementations;

namespace Shelfspace.Server.Tests.Services;

[TestClass]
public sealed class ShelfVideosServiceTests
{
	// IMDb ids of FakeVideosService's catalogue.
	private const string StarWars = "tt0076759";
	private const string Mandalorian = "tt8111088";

	private ApplicationDbContext _context = null!;
	private ShelfVideosService _service = null!;
	private string _aliceId = null!;
	private string _bobId = null!;

	[TestInitialize]
	public async Task InitializeAsync()
	{
		_context = PostgresDatabase.CreateContext(await PostgresDatabase.CreateAsync());
		_aliceId = await PostgresDatabase.AddUserAsync(_context, "alice");
		_bobId = await PostgresDatabase.AddUserAsync(_context, "bob");
		_service = new ShelfVideosService(_context, new FakeVideosService(), TimeProvider.System);
	}

	[TestCleanup]
	public async Task CleanupAsync() => await _context.DisposeAsync();

	[TestMethod]
	public async Task AddVideoAsync_NewVideo_CopiesMetadata()
	{
		var added = await _service.AddVideoAsync(_aliceId, new AddShelfVideoRequest
		{
			VideoId = Mandalorian,
			Status = ProgressStatus.InProgress,
			Format = CopyFormat.Digital,
		});

		Assert.IsNotNull(added);
		Assert.AreEqual(Mandalorian, added.Video.ImdbId);
		Assert.AreEqual(VideoType.Series, added.Video.Type);
		Assert.AreEqual(ProgressStatus.InProgress, added.Status);
		Assert.AreEqual(1, await _context.Videos.CountAsync());
	}

	[TestMethod]
	public async Task AddVideoAsync_TwoUsersSameVideo_ShareOneCatalogueRow()
	{
		await _service.AddVideoAsync(_aliceId, new AddShelfVideoRequest { VideoId = StarWars });
		await _service.AddVideoAsync(_bobId, new AddShelfVideoRequest { VideoId = StarWars });

		Assert.AreEqual(1, await _context.Videos.CountAsync());
		Assert.AreEqual(2, await _context.UserVideos.CountAsync());
	}

	[TestMethod]
	public async Task AddVideoAsync_AlreadyOnShelf_Throws()
	{
		await _service.AddVideoAsync(_aliceId, new AddShelfVideoRequest { VideoId = StarWars });

		await Assert.ThrowsExactlyAsync<AlreadyOnShelfException>(
			() => _service.AddVideoAsync(_aliceId, new AddShelfVideoRequest { VideoId = StarWars }));
	}

	[TestMethod]
	public async Task AddVideoAsync_UnknownVideo_ReturnsNull()
	{
		Assert.IsNull(await _service.AddVideoAsync(_aliceId, new AddShelfVideoRequest { VideoId = "tt9999999" }));
	}

	[TestMethod]
	public async Task GetVideosAsync_OnlyTheUsersOwn()
	{
		await _service.AddVideoAsync(_aliceId, new AddShelfVideoRequest { VideoId = StarWars });
		await _service.AddVideoAsync(_bobId, new AddShelfVideoRequest { VideoId = Mandalorian });

		var videos = await _service.GetVideosAsync(_aliceId, new ShelfQuery());

		Assert.HasCount(1, videos.Items);
		Assert.AreEqual(1, videos.TotalCount);
		Assert.AreEqual(StarWars, videos.Items[0].Video.ImdbId);
	}

	[TestMethod]
	public async Task RemoveVideoAsync_OtherUsersItem_ReturnsFalse()
	{
		var added = await _service.AddVideoAsync(_aliceId, new AddShelfVideoRequest { VideoId = StarWars });

		Assert.IsFalse(await _service.RemoveVideoAsync(_bobId, added!.Id));
		Assert.IsNotNull(await _service.GetVideoAsync(_aliceId, added.Id));
	}
}
