using Shelfspace.Server.DTOs.Profiles;

namespace Shelfspace.Server.Entities;

/// <summary>
/// A profile's account on another site, stored as the platform and the handle there. The URL is built when read,
/// so it is never stored.
/// </summary>
public sealed class ProfileLink
{
	/// <summary>
	/// Gets or sets the site.
	/// </summary>
	public LinkPlatform Platform { get; set; }

	/// <summary>
	/// Gets or sets the username or id on the site; for <see cref="LinkPlatform.Website"/>, the full URL.
	/// </summary>
	public required string Handle { get; set; }
}
