using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting.Internal;
using Shelfspace.Server.Context;
using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Options;
using Shelfspace.Server.Services.Implementations;
using MsOptions = Microsoft.Extensions.Options.Options;

namespace Shelfspace.Server.Tests.Services;

[TestClass]
public sealed class ProfilesServiceTests
{
	internal static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13, 1, 2, 3];
	internal static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0, 16, 1, 2, 3, 4, 5, 6];

	private string _imagesPath = null!;
	private ApplicationDbContext _context = null!;
	private ProfilesService _service = null!;
	private string _userId = null!;

	[TestInitialize]
	public async Task InitializeAsync()
	{
		_imagesPath = Path.Combine(Path.GetTempPath(), "shelfspace-tests", Guid.NewGuid().ToString("N"));
		_context = PostgresDatabase.CreateContext(await PostgresDatabase.CreateAsync());
		_userId = await PostgresDatabase.AddUserAsync(_context, "alice");
		_service = CreateService(_context, _imagesPath, maxBytes: 100);
	}

	[TestCleanup]
	public async Task CleanupAsync()
	{
		await _context.DisposeAsync();
		if (Directory.Exists(_imagesPath))
		{
			Directory.Delete(_imagesPath, recursive: true);
		}
	}

	[TestMethod]
	public async Task GetProfileAsync_NoProfile_ReturnsNull()
	{
		Assert.IsNull(await _service.GetProfileAsync(_userId));
	}

	[TestMethod]
	public async Task SaveProfileAsync_NewProfile_CreatesItWithLinks()
	{
		var saved = await _service.SaveProfileAsync(_userId, new SaveProfileRequest
		{
			Username = " Alice_Reads ",
			DisplayName = "Alice",
			Bio = "  ",
			Links =
			[
				new SaveProfileLinkRequest { Platform = LinkPlatform.Twitch, Handle = "@alice_live" },
				new SaveProfileLinkRequest { Platform = LinkPlatform.Reddit, Handle = "https://www.reddit.com/u/alice_reads/" },
				new SaveProfileLinkRequest { Platform = LinkPlatform.Discord, Handle = "Alice.R" },
			],
		});

		Assert.AreEqual("Alice_Reads", saved.Username);
		Assert.IsNull(saved.Bio);
		Assert.IsNull(saved.AvatarUrl);

		var reloaded = await _service.GetProfileAsync(_userId);
		Assert.IsNotNull(reloaded);
		Assert.AreEqual("Alice", reloaded.DisplayName);
		CollectionAssert.AreEqual(
			new[] { LinkPlatform.Twitch, LinkPlatform.Reddit, LinkPlatform.Discord },
			reloaded.Links.Select(link => link.Platform).ToArray());
		Assert.AreEqual("alice_live", reloaded.Links[0].Handle);
		Assert.AreEqual("https://www.twitch.tv/alice_live", reloaded.Links[0].Url);
		Assert.AreEqual("alice_reads", reloaded.Links[1].Handle);
		Assert.AreEqual("https://www.reddit.com/user/alice_reads", reloaded.Links[1].Url);
		Assert.AreEqual("alice.r", reloaded.Links[2].Handle);
		Assert.IsNull(reloaded.Links[2].Url);
	}

	[TestMethod]
	public async Task SaveProfileAsync_Again_ReplacesFieldsAndLinks()
	{
		await _service.SaveProfileAsync(_userId, new SaveProfileRequest
		{
			Username = "alice",
			Bio = "Old",
			Links = [new SaveProfileLinkRequest { Platform = LinkPlatform.Steam, Handle = "alice" }],
		});

		var saved = await _service.SaveProfileAsync(_userId, new SaveProfileRequest { Bio = "New" });

		Assert.AreEqual("alice", saved.Username);
		Assert.AreEqual("New", saved.Bio);
		Assert.IsEmpty(saved.Links);
		Assert.AreEqual(1, await _context.Profiles.CountAsync());
	}

	[TestMethod]
	public async Task SaveProfileAsync_SameUsernameAgain_Saves()
	{
		await _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = "Alice" });

		var saved = await _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = " Alice ", Bio = "Hi" });

		Assert.AreEqual("Alice", saved.Username);
		Assert.AreEqual("Hi", saved.Bio);
	}

	[TestMethod]
	[DataRow("bob")]
	[DataRow("ALICE")]
	public async Task SaveProfileAsync_DifferentUsername_ThrowsAndKeepsProfile(string username)
	{
		await _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = "alice", Bio = "Old" });

		await Assert.ThrowsExactlyAsync<UsernameChangeException>(
			() => _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = username, Bio = "New" }));

		_context.ChangeTracker.Clear();
		var profile = await _context.Profiles.SingleAsync();
		Assert.AreEqual("alice", profile.Username);
		Assert.AreEqual("Old", profile.Bio);
	}

	[TestMethod]
	public async Task SaveProfileAsync_NewProfileWithoutUsername_Throws()
	{
		await Assert.ThrowsExactlyAsync<ArgumentException>(
			() => _service.SaveProfileAsync(_userId, new SaveProfileRequest { Bio = "Hi" }));
	}

	[TestMethod]
	public async Task SaveProfileAsync_UsernameTakenIgnoringCase_Throws()
	{
		var bobId = await PostgresDatabase.AddUserAsync(_context, "bob");
		await _service.SaveProfileAsync(bobId, new SaveProfileRequest { Username = "Reader" });

		await Assert.ThrowsExactlyAsync<UsernameTakenException>(
			() => _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = "reader" }));
	}

	[TestMethod]
	[DataRow("ab")]
	[DataRow("has space")]
	[DataRow("emoji😀")]
	public async Task SaveProfileAsync_InvalidUsername_Throws(string username)
	{
		await Assert.ThrowsExactlyAsync<ArgumentException>(
			() => _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = username }));
	}

	[TestMethod]
	public async Task SaveProfileAsync_InvalidHandle_Throws()
	{
		await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.SaveProfileAsync(_userId, new SaveProfileRequest
		{
			Username = "alice",
			Links = [new SaveProfileLinkRequest { Platform = LinkPlatform.Website, Handle = "javascript:alert(1)" }],
		}));
	}

	[TestMethod]
	public async Task SaveProfileAsync_SamePlatformTwice_Throws()
	{
		await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.SaveProfileAsync(_userId, new SaveProfileRequest
		{
			Username = "alice",
			Links =
			[
				new SaveProfileLinkRequest { Platform = LinkPlatform.Instagram, Handle = "alice" },
				new SaveProfileLinkRequest { Platform = LinkPlatform.Instagram, Handle = "alice2" },
			],
		}));
	}

	[TestMethod]
	public async Task GetProfileByUsernameAsync_IgnoresCase()
	{
		await _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = "Alice" });

		var profile = await _service.GetProfileByUsernameAsync("aLiCe");

		Assert.IsNotNull(profile);
		Assert.AreEqual("Alice", profile.Username);
		Assert.IsNull(await _service.GetProfileByUsernameAsync("nobody"));
	}

	[TestMethod]
	public async Task SetAvatarAsync_NoProfile_ReturnsNull()
	{
		Assert.IsNull(await _service.SetAvatarAsync(_userId, new MemoryStream(Png)));
	}

	[TestMethod]
	public async Task SetAvatarAsync_ReplacesImageAndDeletesTheOldFile()
	{
		await _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = "alice" });

		var first = await _service.SetAvatarAsync(_userId, new MemoryStream(Png));
		var firstFiles = Directory.GetFiles(Path.Combine(_imagesPath, ProfilesService.AvatarFolder));
		var second = await _service.SetAvatarAsync(_userId, new MemoryStream(Jpeg));
		var files = Directory.GetFiles(Path.Combine(_imagesPath, ProfilesService.AvatarFolder));

		Assert.IsNotNull(first);
		Assert.IsNotNull(second);
		StringAssert.StartsWith(second.AvatarUrl, "/api/v1/profiles/alice/avatar?v=");
		Assert.AreNotEqual(first.AvatarUrl, second.AvatarUrl);
		Assert.HasCount(1, firstFiles);
		Assert.HasCount(1, files);
		Assert.AreEqual(".jpg", Path.GetExtension(files[0]));

		var image = await _service.GetAvatarAsync("ALICE");
		Assert.IsNotNull(image);
		await using (image.Content)
		{
			Assert.AreEqual("image/jpeg", image.ContentType);
			Assert.AreEqual(Jpeg.Length, image.Content.Length);
		}
	}

	[TestMethod]
	public async Task SetAvatarAsync_NotAnImage_Throws()
	{
		await _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = "alice" });

		await Assert.ThrowsExactlyAsync<ArgumentException>(
			() => _service.SetAvatarAsync(_userId, new MemoryStream("<svg></svg>"u8.ToArray())));
	}

	[TestMethod]
	public async Task SetAvatarAsync_TooLarge_Throws()
	{
		await _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = "alice" });
		var large = Png.Concat(new byte[200]).ToArray();

		await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.SetAvatarAsync(_userId, new MemoryStream(large)));
		Assert.IsFalse(Directory.Exists(Path.Combine(_imagesPath, ProfilesService.AvatarFolder)));
	}

	[TestMethod]
	public async Task RemoveAvatarAsync_DeletesImage()
	{
		await _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = "alice" });
		await _service.SetAvatarAsync(_userId, new MemoryStream(Png));

		Assert.IsTrue(await _service.RemoveAvatarAsync(_userId));

		Assert.IsEmpty(Directory.GetFiles(Path.Combine(_imagesPath, ProfilesService.AvatarFolder)));
		Assert.IsNull(await _service.GetAvatarAsync("alice"));
		Assert.IsNull((await _service.GetProfileAsync(_userId))!.AvatarUrl);
	}

	[TestMethod]
	public async Task SearchProfilesAsync_RanksExactThenPrefixThenContains()
	{
		await AddProfileAsync("bob_alice", null);
		await AddProfileAsync("alicette", null);
		await _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = "Alice" });

		var page = await _service.SearchProfilesAsync(new ProfileSearchQuery { Query = "ALICE" });

		CollectionAssert.AreEqual(
			new[] { "Alice", "alicette", "bob_alice" },
			page.Items.Select(profile => profile.Username).ToArray());
		Assert.AreEqual(3, page.TotalCount);
	}

	[TestMethod]
	public async Task SearchProfilesAsync_MatchesDisplayNameIgnoringCase()
	{
		await AddProfileAsync("reader42", "Carol Danvers");

		var page = await _service.SearchProfilesAsync(new ProfileSearchQuery { Query = "danv" });

		Assert.HasCount(1, page.Items);
		Assert.AreEqual("reader42", page.Items[0].Username);
		Assert.AreEqual("Carol Danvers", page.Items[0].DisplayName);
	}

	[TestMethod]
	public async Task SearchProfilesAsync_UnderscoreIsNotAWildcard()
	{
		await AddProfileAsync("a_b", null);
		await AddProfileAsync("axb", null);

		var page = await _service.SearchProfilesAsync(new ProfileSearchQuery { Query = "a_b" });

		Assert.HasCount(1, page.Items);
		Assert.AreEqual("a_b", page.Items[0].Username);
	}

	[TestMethod]
	public async Task SearchProfilesAsync_CountsShelfItems()
	{
		await _service.SaveProfileAsync(_userId, new SaveProfileRequest { Username = "alice" });
		var books = ShelfBooksServiceTests.CreateService(_context);
		await books.AddBookAsync(_userId, new AddShelfBookRequest { BookId = "fake-1" });
		await books.AddBookAsync(_userId, new AddShelfBookRequest { BookId = "fake-2" });

		var page = await _service.SearchProfilesAsync(new ProfileSearchQuery { Query = "alice" });

		Assert.AreEqual(2, page.Items[0].BookCount);
		Assert.AreEqual(0, page.Items[0].VideoCount);
	}

	[TestMethod]
	public async Task SearchProfilesAsync_PagesResults()
	{
		await AddProfileAsync("reader1", null);
		await AddProfileAsync("reader2", null);
		await AddProfileAsync("reader3", null);

		var page = await _service.SearchProfilesAsync(new ProfileSearchQuery { Query = "reader", Page = 2, PageSize = 2 });

		Assert.HasCount(1, page.Items);
		Assert.AreEqual("reader3", page.Items[0].Username);
		Assert.AreEqual(3, page.TotalCount);
	}

	[TestMethod]
	public async Task SearchProfilesAsync_NoMatch_ReturnsEmptyPage()
	{
		var page = await _service.SearchProfilesAsync(new ProfileSearchQuery { Query = "nobody" });

		Assert.IsEmpty(page.Items);
		Assert.AreEqual(0, page.TotalCount);
	}

	[TestMethod]
	public async Task SearchProfilesAsync_BlankQuery_Throws()
	{
		await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.SearchProfilesAsync(new ProfileSearchQuery { Query = "  " }));
	}

	private async Task AddProfileAsync(string username, string? displayName)
	{
		var userId = await PostgresDatabase.AddUserAsync(_context, username);
		await _service.SaveProfileAsync(userId, new SaveProfileRequest { Username = username, DisplayName = displayName });
	}

	internal static ProfilesService CreateService(ApplicationDbContext context, string imagesPath, long maxBytes = 2 * 1024 * 1024)
	{
		var options = MsOptions.Create(new ImagesOptions { RootPath = imagesPath, MaxBytes = maxBytes });
		var store = new FileSystemImageStore(options, new HostingEnvironment { ContentRootPath = Path.GetTempPath() });
		return new ProfilesService(context, store, options, TimeProvider.System);
	}
}
