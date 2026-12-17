using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Shelfspace.Server.DTOs.Profiles;

namespace Shelfspace.Server.Services;

/// <summary>
/// The rules of each <see cref="LinkPlatform"/>: what a valid handle looks like, how to read one out of a pasted
/// profile URL, and how to build the profile URL from it.
/// </summary>
internal static class ProfileLinks
{
	/// <summary>
	/// The most characters in a handle (a website URL is the longest).
	/// </summary>
	public const int HandleMaxLength = 500;

	private const RegexOptions Options = RegexOptions.CultureInvariant;

	private static readonly Regex DomainPattern = new(@"^([A-Za-z0-9]([A-Za-z0-9-]{0,61}[A-Za-z0-9])?\.)+[A-Za-z]{2,63}\z", Options);
	private static readonly Regex MastodonUserPattern = new(@"^[A-Za-z0-9_]{1,30}\z", Options);
	private static readonly Regex SteamIdPattern = new(@"^7656[0-9]{13}\z", Options);

	private static readonly Dictionary<LinkPlatform, Rule> Rules = new()
	{
		[LinkPlatform.Instagram] = new(@"^[A-Za-z0-9._]{1,30}\z", "https://www.instagram.com/{0}/", ["instagram.com"]),
		[LinkPlatform.Twitch] = new(@"^[A-Za-z0-9_]{3,25}\z", "https://www.twitch.tv/{0}", ["twitch.tv"]),
		[LinkPlatform.Reddit] = new(@"^[A-Za-z0-9_-]{3,20}\z", "https://www.reddit.com/user/{0}", ["reddit.com"], ["user"], ["u"]),
		[LinkPlatform.YouTube] = new(@"^[A-Za-z0-9._-]{3,30}\z", "https://www.youtube.com/@{0}", ["youtube.com"]),
		[LinkPlatform.TikTok] = new(@"^[A-Za-z0-9._]{2,24}\z", "https://www.tiktok.com/@{0}", ["tiktok.com"]),
		[LinkPlatform.X] = new(@"^[A-Za-z0-9_]{1,15}\z", "https://x.com/{0}", ["x.com", "twitter.com"]),
		[LinkPlatform.GitHub] = new(@"^[A-Za-z0-9]([A-Za-z0-9-]{0,38})\z", "https://github.com/{0}", ["github.com"]),
		[LinkPlatform.Discord] = new(@"^[a-z0-9_.]{2,32}\z", null, []),
		[LinkPlatform.Steam] = new(@"^[A-Za-z0-9_-]{2,32}\z", "https://steamcommunity.com/id/{0}", ["steamcommunity.com"], ["id"], ["profiles"]),
		[LinkPlatform.Goodreads] = new(@"^[0-9]{1,12}(-[A-Za-z0-9_-]{1,80})?\z", "https://www.goodreads.com/user/show/{0}", ["goodreads.com"], ["user", "show"]),
		[LinkPlatform.StoryGraph] = new(@"^[A-Za-z0-9_-]{1,40}\z", "https://app.thestorygraph.com/profile/{0}", ["thestorygraph.com"], ["profile"]),
		[LinkPlatform.Letterboxd] = new(@"^[A-Za-z0-9_]{2,15}\z", "https://letterboxd.com/{0}/", ["letterboxd.com"]),
		[LinkPlatform.Trakt] = new(@"^[A-Za-z0-9_.-]{1,40}\z", "https://trakt.tv/users/{0}", ["trakt.tv"], ["users"]),
		[LinkPlatform.Imdb] = new(@"^ur[0-9]{4,10}\z", "https://www.imdb.com/user/{0}/", ["imdb.com"], ["user"]),
	};

	/// <summary>
	/// Turns what a user typed for a platform into its stored handle: drops a leading @ (or u/ for Reddit),
	/// reads the handle out of a pasted profile URL, and checks it against the platform's format.
	/// </summary>
	/// <param name="platform">The platform.</param>
	/// <param name="input">A handle, or a profile URL on the platform.</param>
	/// <param name="handle">The handle to store.</param>
	/// <returns><see langword="false"/> when the input is no valid handle for the platform.</returns>
	public static bool TryNormalize(LinkPlatform platform, string? input, [NotNullWhen(true)] out string? handle)
	{
		handle = null;
		var value = input?.Trim();
		if (string.IsNullOrEmpty(value) || value.Length > HandleMaxLength)
		{
			return false;
		}

		switch (platform)
		{
			case LinkPlatform.Website:
				if (IsWebUrl(value))
				{
					handle = value;
				}
				return handle is not null;

			case LinkPlatform.Bluesky:
				value = FromUrl(value, ["bsky.app"], [["profile"]]) ?? value.TrimStart('@');
				if (value.Length <= 253 && DomainPattern.IsMatch(value))
				{
					handle = value.ToLowerInvariant();
				}
				return handle is not null;

			case LinkPlatform.Mastodon:
				return TryNormalizeMastodon(value, out handle);

			case LinkPlatform.Discord:
				value = value.TrimStart('@').ToLowerInvariant();
				break;

			case LinkPlatform.Reddit when value.StartsWith("u/", StringComparison.OrdinalIgnoreCase)
				|| value.StartsWith("/u/", StringComparison.OrdinalIgnoreCase):
				value = value[(value.IndexOf('/', 1) + 1)..];
				break;
		}

		if (!Rules.TryGetValue(platform, out var rule))
		{
			return false;
		}
		if (IsWebUrl(value))
		{
			value = FromUrl(value, rule.Hosts, rule.PathPrefixes);
			if (value is null)
			{
				return false;
			}
		}
		value = value.TrimStart('@');

		if (platform == LinkPlatform.Steam && SteamIdPattern.IsMatch(value) || rule.Handle.IsMatch(value))
		{
			handle = value;
		}
		return handle is not null;
	}

	/// <summary>
	/// Builds the profile URL of a stored handle.
	/// </summary>
	/// <returns>The URL, or <see langword="null"/> for platforms without public profile pages (Discord).</returns>
	public static string? ToUrl(LinkPlatform platform, string handle) => platform switch
	{
		LinkPlatform.Website => handle,
		LinkPlatform.Bluesky => $"https://bsky.app/profile/{handle}",
		LinkPlatform.Mastodon when handle.Split('@') is [var user, var server] => $"https://{server}/@{user}",
		LinkPlatform.Steam when SteamIdPattern.IsMatch(handle) => $"https://steamcommunity.com/profiles/{handle}",
		_ when Rules.TryGetValue(platform, out var rule) && rule.UrlTemplate is { } template =>
			string.Format(System.Globalization.CultureInfo.InvariantCulture, template, Uri.EscapeDataString(handle)),
		_ => null,
	};

	/// <summary>
	/// Gets whether a value is an absolute http or https URL.
	/// </summary>
	public static bool IsWebUrl(string? value) =>
		Uri.TryCreate(value, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);

	/// <summary>
	/// Accepts alice@mastodon.social, @alice@mastodon.social, or https://mastodon.social/@alice.
	/// </summary>
	private static bool TryNormalizeMastodon(string value, [NotNullWhen(true)] out string? handle)
	{
		handle = null;
		string user;
		string server;
		if (IsWebUrl(value))
		{
			var uri = new Uri(value);
			var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
			if (segments is not [var first, ..] || !first.StartsWith('@'))
			{
				return false;
			}
			user = first[1..];
			server = uri.Host;
		}
		else if (value.TrimStart('@').Split('@') is [var name, var host])
		{
			user = name;
			server = host;
		}
		else
		{
			return false;
		}

		if (MastodonUserPattern.IsMatch(user) && server.Length <= 253 && DomainPattern.IsMatch(server))
		{
			handle = $"{user}@{server.ToLowerInvariant()}";
		}
		return handle is not null;
	}

	/// <summary>
	/// Reads the handle out of a profile URL on one of the hosts: the first path segment after one of the prefixes,
	/// or the first segment when there are no prefixes.
	/// </summary>
	/// <returns>The handle, or <see langword="null"/> when the URL is not a profile URL on those hosts.</returns>
	private static string? FromUrl(string value, string[] hosts, string[][] pathPrefixes)
	{
		if (!IsWebUrl(value))
		{
			return null;
		}
		var uri = new Uri(value);
		var host = uri.Host.ToLowerInvariant();
		if (!hosts.Any(allowed => host == allowed || host.EndsWith("." + allowed, StringComparison.Ordinal)))
		{
			return null;
		}

		var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
		if (pathPrefixes.Length == 0)
		{
			return segments.FirstOrDefault();
		}
		foreach (var prefix in pathPrefixes)
		{
			if (segments.Length > prefix.Length
				&& segments.Take(prefix.Length).SequenceEqual(prefix, StringComparer.OrdinalIgnoreCase))
			{
				return segments[prefix.Length];
			}
		}
		return null;
	}

	/// <summary>
	/// A platform's handle format, URL template ({0} is the handle), hosts, and the path segments before the handle in its URLs.
	/// </summary>
	private sealed class Rule(string handlePattern, string? urlTemplate, string[] hosts, params string[][] pathPrefixes)
	{
		public Regex Handle { get; } = new(handlePattern, Options);
		public string? UrlTemplate { get; } = urlTemplate;
		public string[] Hosts { get; } = hosts;
		public string[][] PathPrefixes { get; } = pathPrefixes;
	}
}
