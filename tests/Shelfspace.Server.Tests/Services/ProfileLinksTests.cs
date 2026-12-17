using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.Services;

namespace Shelfspace.Server.Tests.Services;

[TestClass]
public sealed class ProfileLinksTests
{
	[TestMethod]
	[DataRow(LinkPlatform.Instagram, "@alice.reads", "alice.reads", "https://www.instagram.com/alice.reads/")]
	[DataRow(LinkPlatform.Instagram, "https://instagram.com/alice.reads?igsh=x", "alice.reads", "https://www.instagram.com/alice.reads/")]
	[DataRow(LinkPlatform.Twitch, "https://www.twitch.tv/alice_live", "alice_live", "https://www.twitch.tv/alice_live")]
	[DataRow(LinkPlatform.Reddit, "u/alice", "alice", "https://www.reddit.com/user/alice")]
	[DataRow(LinkPlatform.Reddit, "https://old.reddit.com/user/alice/comments", "alice", "https://www.reddit.com/user/alice")]
	[DataRow(LinkPlatform.YouTube, "https://www.youtube.com/@AliceReads", "AliceReads", "https://www.youtube.com/@AliceReads")]
	[DataRow(LinkPlatform.TikTok, "@alice", "alice", "https://www.tiktok.com/@alice")]
	[DataRow(LinkPlatform.X, "https://twitter.com/alice", "alice", "https://x.com/alice")]
	[DataRow(LinkPlatform.Bluesky, "@Alice.bsky.social", "alice.bsky.social", "https://bsky.app/profile/alice.bsky.social")]
	[DataRow(LinkPlatform.Bluesky, "https://bsky.app/profile/alice.dev", "alice.dev", "https://bsky.app/profile/alice.dev")]
	[DataRow(LinkPlatform.Mastodon, "@alice@Mastodon.Social", "alice@mastodon.social", "https://mastodon.social/@alice")]
	[DataRow(LinkPlatform.Mastodon, "https://fosstodon.org/@alice", "alice@fosstodon.org", "https://fosstodon.org/@alice")]
	[DataRow(LinkPlatform.GitHub, "alanoic", "alanoic", "https://github.com/alanoic")]
	[DataRow(LinkPlatform.Discord, "@Alice.R", "alice.r", null)]
	[DataRow(LinkPlatform.Steam, "alice", "alice", "https://steamcommunity.com/id/alice")]
	[DataRow(LinkPlatform.Steam, "https://steamcommunity.com/profiles/76561197960287930/", "76561197960287930", "https://steamcommunity.com/profiles/76561197960287930")]
	[DataRow(LinkPlatform.Goodreads, "https://www.goodreads.com/user/show/12345678-alice", "12345678-alice", "https://www.goodreads.com/user/show/12345678-alice")]
	[DataRow(LinkPlatform.StoryGraph, "alice", "alice", "https://app.thestorygraph.com/profile/alice")]
	[DataRow(LinkPlatform.Letterboxd, "https://letterboxd.com/alice/films/", "alice", "https://letterboxd.com/alice/")]
	[DataRow(LinkPlatform.Trakt, "https://trakt.tv/users/alice", "alice", "https://trakt.tv/users/alice")]
	[DataRow(LinkPlatform.Imdb, "https://www.imdb.com/user/ur12345678/", "ur12345678", "https://www.imdb.com/user/ur12345678/")]
	[DataRow(LinkPlatform.Website, "https://alice.example/blog", "https://alice.example/blog", "https://alice.example/blog")]
	public void TryNormalize_ValidInput_StoresHandleAndBuildsUrl(LinkPlatform platform, string input, string handle, string? url)
	{
		Assert.IsTrue(ProfileLinks.TryNormalize(platform, input, out var normalized));
		Assert.AreEqual(handle, normalized);
		Assert.AreEqual(url, ProfileLinks.ToUrl(platform, normalized));
	}

	[TestMethod]
	[DataRow(LinkPlatform.Instagram, "")]
	[DataRow(LinkPlatform.Instagram, "has space")]
	[DataRow(LinkPlatform.Instagram, "https://evil.example/alice")]
	[DataRow(LinkPlatform.Twitch, "ab")]
	[DataRow(LinkPlatform.X, "much_too_long_for_x")]
	[DataRow(LinkPlatform.Reddit, "https://www.reddit.com/r/books")]
	[DataRow(LinkPlatform.Mastodon, "alice")]
	[DataRow(LinkPlatform.Discord, "https://discord.com/users/123")]
	[DataRow(LinkPlatform.Imdb, "12345678")]
	[DataRow(LinkPlatform.Website, "javascript:alert(1)")]
	[DataRow(LinkPlatform.Website, "alice.example")]
	[DataRow(LinkPlatform.GitHub, "alice/../repo")]
	public void TryNormalize_InvalidInput_ReturnsFalse(LinkPlatform platform, string input)
	{
		Assert.IsFalse(ProfileLinks.TryNormalize(platform, input, out _));
	}
}
