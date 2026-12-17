using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using Shelfspace.Server.Context;
using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.Entities;
using Shelfspace.Server.Exceptions;
using Shelfspace.Server.Options;

namespace Shelfspace.Server.Services.Implementations;

/// <summary>
/// Stores profiles in the database and their images in the <see cref="IImageStore"/>.
/// </summary>
public sealed partial class ProfilesService(
	ApplicationDbContext dbContext,
	IImageStore imageStore,
	IOptions<ImagesOptions> options,
	TimeProvider timeProvider) : IProfilesService
{
	/// <summary>
	/// The image store folder of profile images.
	/// </summary>
	internal const string AvatarFolder = "avatars";

	private readonly ImagesOptions _options = options.Value;

	/// <inheritdoc/>
	public async Task<ProfileDto?> GetProfileAsync(string userId, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);

		var profile = await dbContext.Profiles.AsNoTracking()
			.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
		return profile is null ? null : ToDto(profile);
	}

	/// <inheritdoc/>
	public async Task<ProfileDto?> GetProfileByUsernameAsync(string username, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(username);

		var profile = await FindByUsernameAsync(username, cancellationToken);
		return profile is null ? null : ToDto(profile);
	}

	/// <inheritdoc/>
	public async Task<ProfilePage> SearchProfilesAsync(ProfileSearchQuery query, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(query);
		var text = query.Query?.Trim() ?? "";
		ArgumentException.ThrowIfNullOrWhiteSpace(text, nameof(query));
		ArgumentOutOfRangeException.ThrowIfLessThan(query.Page, 1, nameof(query));
		ArgumentOutOfRangeException.ThrowIfLessThan(query.PageSize, 1, nameof(query));
		ArgumentOutOfRangeException.ThrowIfGreaterThan(query.PageSize, ProfileSearchQuery.MaxPageSize, nameof(query));

		var normalized = Normalize(text);
		var contains = $"%{EscapeLike(normalized)}%";
		var startsWith = $"{EscapeLike(normalized)}%";
		var matches = dbContext.Profiles.AsNoTracking()
			.Where(p => EF.Functions.Like(p.NormalizedUsername, contains, LikeEscape)
				|| (p.DisplayName != null && EF.Functions.ILike(p.DisplayName, contains, LikeEscape)));

		var totalCount = await matches.CountAsync(cancellationToken);
		var rows = await matches
			.OrderBy(p => p.NormalizedUsername == normalized ? 0 : EF.Functions.Like(p.NormalizedUsername, startsWith, LikeEscape) ? 1 : 2)
			.ThenBy(p => p.NormalizedUsername)
			.Skip((query.Page - 1) * query.PageSize)
			.Take(query.PageSize)
			.Select(p => new
			{
				p.Username,
				p.DisplayName,
				p.AvatarKey,
				BookCount = dbContext.UserBooks.Count(b => b.UserId == p.UserId),
				VideoCount = dbContext.UserVideos.Count(v => v.UserId == p.UserId),
			})
			.ToListAsync(cancellationToken);

		return new ProfilePage
		{
			Items = [.. rows.Select(row => new ProfileSummaryDto
			{
				Username = row.Username,
				DisplayName = row.DisplayName,
				AvatarUrl = row.AvatarKey is { } key ? AvatarUrl(row.Username, key) : null,
				BookCount = row.BookCount,
				VideoCount = row.VideoCount,
			})],
			Page = query.Page,
			PageSize = query.PageSize,
			TotalCount = totalCount,
		};
	}

	/// <inheritdoc/>
	public async Task<ProfileDto> SaveProfileAsync(string userId, SaveProfileRequest request, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);
		ArgumentNullException.ThrowIfNull(request);
		var username = request.Username?.Trim();
		var links = NormalizeLinks(request.Links);

		var now = timeProvider.GetUtcNow();
		var profile = await dbContext.Profiles.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
		if (profile is null)
		{
			if (username is null || !UsernamePattern().IsMatch(username))
			{
				throw new ArgumentException(
					"A new profile needs a username of 3 to 30 letters, digits, dots, dashes or underscores.",
					nameof(SaveProfileRequest.Username));
			}
			var normalized = Normalize(username);
			var taken = await dbContext.Profiles.AnyAsync(p => p.NormalizedUsername == normalized, cancellationToken);
			if (taken)
			{
				throw new UsernameTakenException(username);
			}
			profile = new UserProfile
			{
				UserId = userId,
				Username = username,
				NormalizedUsername = normalized,
				CreatedAt = now,
			};
			dbContext.Profiles.Add(profile);
		}
		else if (username is not null && !string.Equals(username, profile.Username, StringComparison.Ordinal))
		{
			// The username is permanent, letter case included: profile links and mentions rely on it.
			throw new UsernameChangeException(profile.Username);
		}

		profile.DisplayName = NullIfBlank(request.DisplayName);
		profile.Bio = NullIfBlank(request.Bio);
		profile.Links = links;
		profile.UpdatedAt = now;

		try
		{
			await dbContext.SaveChangesAsync(cancellationToken);
		}
		catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
		{
			// Another user took the username between the check above and the save.
			throw new UsernameTakenException(profile.Username, ex);
		}
		return ToDto(profile);
	}

	/// <inheritdoc/>
	public async Task<ProfileDto?> SetAvatarAsync(string userId, Stream content, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);
		ArgumentNullException.ThrowIfNull(content);

		var profile = await dbContext.Profiles.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
		if (profile is null)
		{
			return null;
		}

		using var image = await ReadLimitedAsync(content, _options.MaxBytes, cancellationToken);
		if (image.Length == 0)
		{
			throw new ArgumentException("The image is empty.", nameof(content));
		}
		var contentType = ImageContentTypes.Detect(image.GetBuffer().AsSpan(0, (int)Math.Min(image.Length, ImageContentTypes.HeaderLength)))
			?? throw new ArgumentException("The image must be a PNG, JPEG or WebP image.", nameof(content));

		var newKey = await imageStore.SaveAsync(AvatarFolder, image, contentType, cancellationToken);
		var oldKey = profile.AvatarKey;
		profile.AvatarKey = newKey;
		profile.UpdatedAt = timeProvider.GetUtcNow();
		try
		{
			await dbContext.SaveChangesAsync(cancellationToken);
		}
		catch
		{
			await imageStore.DeleteAsync(newKey, CancellationToken.None);
			throw;
		}

		if (oldKey is not null)
		{
			await imageStore.DeleteAsync(oldKey, CancellationToken.None);
		}
		return ToDto(profile);
	}

	/// <inheritdoc/>
	public async Task<bool> RemoveAvatarAsync(string userId, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);

		var profile = await dbContext.Profiles.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
		if (profile is null)
		{
			return false;
		}

		if (profile.AvatarKey is { } key)
		{
			profile.AvatarKey = null;
			profile.UpdatedAt = timeProvider.GetUtcNow();
			await dbContext.SaveChangesAsync(cancellationToken);
			await imageStore.DeleteAsync(key, CancellationToken.None);
		}
		return true;
	}

	/// <inheritdoc/>
	public async Task<StoredImage?> GetAvatarAsync(string username, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(username);

		var profile = await FindByUsernameAsync(username, cancellationToken);
		return profile?.AvatarKey is { } key ? await imageStore.OpenAsync(key, cancellationToken) : null;
	}

	/// <summary>
	/// Normalizes a username for the unique, case-insensitive comparison.
	/// </summary>
	internal static string Normalize(string username) => username.Trim().ToUpperInvariant();

	/// <summary>
	/// Builds the public URL of a profile image. The key changes with every upload, so its file name works as a cache-busting version.
	/// </summary>
	internal static string AvatarUrl(string username, string avatarKey) =>
		$"/api/v1/profiles/{Uri.EscapeDataString(username)}/avatar?v={Path.GetFileNameWithoutExtension(avatarKey)}";

	private const string LikeEscape = "\\";

	/// <summary>
	/// Escapes the LIKE wildcards in user input, so an underscore in a username matches only an underscore.
	/// </summary>
	private static string EscapeLike(string value) =>
		value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

	private Task<UserProfile?> FindByUsernameAsync(string username, CancellationToken cancellationToken)
	{
		var normalized = Normalize(username);
		return dbContext.Profiles.AsNoTracking()
			.FirstOrDefaultAsync(p => p.NormalizedUsername == normalized, cancellationToken);
	}

	/// <summary>
	/// Copies a stream into memory, refusing it once it passes <paramref name="maxBytes"/>.
	/// </summary>
	private static async Task<MemoryStream> ReadLimitedAsync(Stream content, long maxBytes, CancellationToken cancellationToken)
	{
		var buffer = new MemoryStream();
		var chunk = new byte[81920];
		int read;
		while ((read = await content.ReadAsync(chunk, cancellationToken)) > 0)
		{
			if (buffer.Length + read > maxBytes)
			{
				await buffer.DisposeAsync();
				throw new ArgumentException($"The image must be at most {maxBytes / 1024} KB.", nameof(content));
			}
			buffer.Write(chunk, 0, read);
		}
		buffer.Position = 0;
		return buffer;
	}

	/// <summary>
	/// Checks the links against the platform rules and turns each into its stored handle.
	/// </summary>
	/// <exception cref="ArgumentException">There are too many links, a platform repeats, or a handle is invalid.</exception>
	private static List<ProfileLink> NormalizeLinks(IReadOnlyList<SaveProfileLinkRequest> requested)
	{
		if (requested.Count > SaveProfileRequest.MaxLinks)
		{
			throw new ArgumentException($"A profile has at most {SaveProfileRequest.MaxLinks} links.", nameof(requested));
		}
		if (requested.Select(link => link.Platform).Distinct().Count() != requested.Count)
		{
			throw new ArgumentException("Each platform can be linked once.", nameof(requested));
		}

		var links = new List<ProfileLink>(requested.Count);
		foreach (var link in requested)
		{
			if (!Enum.IsDefined(link.Platform) || !ProfileLinks.TryNormalize(link.Platform, link.Handle, out var handle))
			{
				throw new ArgumentException($"This is not a valid {link.Platform} username or profile URL.", nameof(requested));
			}
			links.Add(new ProfileLink { Platform = link.Platform, Handle = handle });
		}
		return links;
	}

	private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

	private static ProfileDto ToDto(UserProfile profile) => new()
	{
		Username = profile.Username,
		DisplayName = profile.DisplayName,
		Bio = profile.Bio,
		AvatarUrl = profile.AvatarKey is { } key ? AvatarUrl(profile.Username, key) : null,
		Links = [.. profile.Links.Select(link => new ProfileLinkDto
		{
			Platform = link.Platform,
			Handle = link.Handle,
			Url = ProfileLinks.ToUrl(link.Platform, link.Handle),
		})],
		CreatedAt = profile.CreatedAt,
	};

	[GeneratedRegex(@"^[A-Za-z0-9._-]{3,30}\z")]
	private static partial Regex UsernamePattern();
}
