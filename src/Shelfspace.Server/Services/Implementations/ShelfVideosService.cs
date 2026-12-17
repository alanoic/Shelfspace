using Microsoft.EntityFrameworkCore;
using Shelfspace.Server.Context;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.DTOs.Videos;
using Shelfspace.Server.Entities;
using Shelfspace.Server.Exceptions;

namespace Shelfspace.Server.Services.Implementations;

/// <summary>
/// Stores the films and shows users own, over the shared video catalogue.
/// </summary>
public sealed class ShelfVideosService(
	ApplicationDbContext dbContext,
	IVideosService videosService,
	TimeProvider timeProvider) : IShelfVideosService
{
	/// <inheritdoc/>
	public async Task<ShelfPage<ShelfVideoDto>> GetVideosAsync(string userId, ShelfQuery query, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);

		return await ListAsync(userId, query, includeNotes: true, cancellationToken);
	}

	/// <inheritdoc/>
	public async Task<ShelfPage<ShelfVideoDto>?> GetVideosByUsernameAsync(string username, ShelfQuery query, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(username);

		var normalized = ProfilesService.Normalize(username);
		var userId = await dbContext.Profiles
			.Where(p => p.NormalizedUsername == normalized)
			.Select(p => p.UserId)
			.FirstOrDefaultAsync(cancellationToken);
		return userId is null ? null : await ListAsync(userId, query, includeNotes: false, cancellationToken);
	}

	/// <inheritdoc/>
	public async Task<ShelfVideoDto?> GetVideoAsync(string userId, Guid id, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);

		var item = await dbContext.UserVideos.AsNoTracking()
			.Include(uv => uv.Video)
			.FirstOrDefaultAsync(uv => uv.Id == id && uv.UserId == userId, cancellationToken);
		return item is null ? null : ToDto(item, includeNotes: true);
	}

	/// <inheritdoc/>
	public async Task<ShelfVideoDto?> AddVideoAsync(string userId, AddShelfVideoRequest request, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);
		ArgumentNullException.ThrowIfNull(request);
		if (string.IsNullOrWhiteSpace(request.VideoId))
		{
			throw new ArgumentException("An IMDb id must be given.", nameof(request));
		}
		ShelfItems.Validate(request);

		var found = await videosService.GetVideoAsync(request.VideoId.Trim(), cancellationToken);
		if (found is null)
		{
			return null;
		}

		// A second attempt covers another request adding the same new video at the same moment.
		for (var attempt = 1; ; attempt++)
		{
			var video = await FindOrAddVideoAsync(found, cancellationToken);
			var alreadyOwned = await dbContext.UserVideos
				.AnyAsync(uv => uv.UserId == userId && uv.VideoId == video.Id, cancellationToken);
			if (alreadyOwned)
			{
				throw new AlreadyOnShelfException("This film or show is already on your shelf.");
			}

			var now = timeProvider.GetUtcNow();
			var item = new UserVideo
			{
				Id = Guid.CreateVersion7(),
				UserId = userId,
				VideoId = video.Id,
				Video = video,
				AddedAt = now,
			};
			ShelfItems.Apply(item, request, now);
			dbContext.UserVideos.Add(item);

			try
			{
				await dbContext.SaveChangesAsync(cancellationToken);
				return ToDto(item, includeNotes: true);
			}
			catch (DbUpdateException ex) when (attempt == 1 && ShelfItems.IsUniqueViolation(ex))
			{
				dbContext.ChangeTracker.Clear();
			}
		}
	}

	/// <inheritdoc/>
	public async Task<ShelfVideoDto?> UpdateVideoAsync(string userId, Guid id, UpdateShelfItemRequest request, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);
		ShelfItems.Validate(request);

		var item = await dbContext.UserVideos
			.Include(uv => uv.Video)
			.FirstOrDefaultAsync(uv => uv.Id == id && uv.UserId == userId, cancellationToken);
		if (item is null)
		{
			return null;
		}

		ShelfItems.Apply(item, request, timeProvider.GetUtcNow());
		await dbContext.SaveChangesAsync(cancellationToken);
		return ToDto(item, includeNotes: true);
	}

	/// <inheritdoc/>
	public async Task<bool> RemoveVideoAsync(string userId, Guid id, CancellationToken cancellationToken = default)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(userId);

		var deleted = await dbContext.UserVideos
			.Where(uv => uv.Id == id && uv.UserId == userId)
			.ExecuteDeleteAsync(cancellationToken);
		return deleted > 0;
	}

	private Task<ShelfPage<ShelfVideoDto>> ListAsync(string userId, ShelfQuery query, bool includeNotes, CancellationToken cancellationToken) =>
		dbContext.UserVideos.AsNoTracking()
			.Include(uv => uv.Video)
			.Where(uv => uv.UserId == userId)
			.ToPageAsync(query, item => ToDto(item, includeNotes), cancellationToken);

	/// <summary>
	/// Finds the catalogue row of a video by IMDb id, or adds a new one (unsaved).
	/// </summary>
	private async Task<Video> FindOrAddVideoAsync(VideoDto found, CancellationToken cancellationToken)
	{
		var video = await dbContext.Videos.FirstOrDefaultAsync(v => v.ImdbId == found.ImdbId, cancellationToken);
		if (video is not null)
		{
			return video;
		}

		video = new Video
		{
			Id = Guid.CreateVersion7(),
			ImdbId = found.ImdbId,
			Type = found.Type,
			Title = found.Title,
			Year = found.Year,
			Released = found.Released,
			RuntimeMinutes = found.RuntimeMinutes,
			TotalSeasons = found.TotalSeasons,
			Genres = [.. found.Genres],
			Directors = [.. found.Directors],
			Writers = [.. found.Writers],
			Actors = [.. found.Actors],
			Plot = found.Plot,
			Languages = [.. found.Languages],
			Poster = found.Poster,
			CreatedAt = timeProvider.GetUtcNow(),
		};
		dbContext.Videos.Add(video);
		return video;
	}

	private static ShelfVideoDto ToDto(UserVideo item, bool includeNotes) => new()
	{
		Id = item.Id,
		Video = ToVideoDto(item.Video!),
		Status = item.Status,
		Format = item.Format,
		Rating = item.Rating,
		Notes = includeNotes ? item.Notes : null,
		StartedOn = item.StartedOn,
		FinishedOn = item.FinishedOn,
		AddedAt = item.AddedAt,
		UpdatedAt = item.UpdatedAt,
	};

	private static VideoDto ToVideoDto(Video video) => new()
	{
		ImdbId = video.ImdbId,
		Type = video.Type,
		Title = video.Title,
		Year = video.Year,
		Released = video.Released,
		RuntimeMinutes = video.RuntimeMinutes,
		TotalSeasons = video.TotalSeasons,
		Genres = video.Genres,
		Directors = video.Directors,
		Writers = video.Writers,
		Actors = video.Actors,
		Plot = video.Plot,
		Languages = video.Languages,
		Poster = video.Poster,
	};
}
