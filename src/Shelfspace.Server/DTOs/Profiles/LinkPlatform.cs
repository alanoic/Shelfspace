using System.Text.Json.Serialization;

namespace Shelfspace.Server.DTOs.Profiles;

/// <summary>
/// The site a profile link points to. A link stores the platform and the user's handle there; the server builds the URL.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<LinkPlatform>))]
public enum LinkPlatform
{
	/// <summary>
	/// A personal website or blog; the handle is the full http or https URL.
	/// </summary>
	Website,

	/// <summary>
	/// Instagram username.
	/// </summary>
	Instagram,

	/// <summary>
	/// Twitch username.
	/// </summary>
	Twitch,

	/// <summary>
	/// Reddit username, without u/.
	/// </summary>
	Reddit,

	/// <summary>
	/// YouTube handle, without the @.
	/// </summary>
	YouTube,

	/// <summary>
	/// TikTok username, without the @.
	/// </summary>
	TikTok,

	/// <summary>
	/// X (Twitter) username, without the @.
	/// </summary>
	X,

	/// <summary>
	/// Bluesky handle, such as alice.bsky.social.
	/// </summary>
	Bluesky,

	/// <summary>
	/// Mastodon account as user@server, such as alice@mastodon.social.
	/// </summary>
	Mastodon,

	/// <summary>
	/// GitHub username.
	/// </summary>
	GitHub,

	/// <summary>
	/// Discord username. Discord has no public profile pages, so this link has no URL.
	/// </summary>
	Discord,

	/// <summary>
	/// Steam custom profile id, or the 17-digit SteamID64.
	/// </summary>
	Steam,

	/// <summary>
	/// Goodreads user id, such as 12345678 or 12345678-alice.
	/// </summary>
	Goodreads,

	/// <summary>
	/// The StoryGraph username.
	/// </summary>
	StoryGraph,

	/// <summary>
	/// Letterboxd username.
	/// </summary>
	Letterboxd,

	/// <summary>
	/// Trakt username.
	/// </summary>
	Trakt,

	/// <summary>
	/// IMDb user id, such as ur12345678.
	/// </summary>
	Imdb,
}
