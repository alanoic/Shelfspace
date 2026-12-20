using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.DTOs.Videos;
using Shelfspace.Server.Entities;
using Shelfspace.Server.Options;

namespace Shelfspace.Server.Context;

/// <summary>
/// Provides Entity Framework Core access to Shelfspace application and Identity data.
/// </summary>
/// <param name="options">The options used to configure the database context.</param>
public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
	/// <summary>
	/// The schema of the app's own tables; Identity's tables stay in the default schema, Identity.
	/// </summary>
	public const string ApplicationSchema = "Application";

	/// <summary>
	/// Gets the user profiles.
	/// </summary>
	public DbSet<UserProfile> Profiles => Set<UserProfile>();

	/// <summary>
	/// Gets the shared book catalogue.
	/// </summary>
	public DbSet<Book> Books => Set<Book>();

	/// <summary>
	/// Gets the shared film and show catalogue.
	/// </summary>
	public DbSet<Video> Videos => Set<Video>();

	/// <summary>
	/// Gets the books users own.
	/// </summary>
	public DbSet<UserBook> UserBooks => Set<UserBook>();

	/// <summary>
	/// Gets the films and shows users own.
	/// </summary>
	public DbSet<UserVideo> UserVideos => Set<UserVideo>();

	/// <inheritdoc />
	protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
	{
		base.ConfigureConventions(configurationBuilder);

		// Enums are stored by name, so reordering or adding members never changes what a row means.
		configurationBuilder.Properties<BooksSource>().HaveConversion<string>().HaveMaxLength(20);
		configurationBuilder.Properties<VideoType>().HaveConversion<string>().HaveMaxLength(20);
		configurationBuilder.Properties<ProgressStatus>().HaveConversion<string>().HaveMaxLength(20);
		configurationBuilder.Properties<CopyFormat>().HaveConversion<string>().HaveMaxLength(20);
		configurationBuilder.Properties<LinkPlatform>().HaveConversion<string>().HaveMaxLength(20);
	}

	/// <inheritdoc />
	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);
		builder.HasDefaultSchema("Identity");

		builder.Entity<UserProfile>(profile =>
		{
			profile.ToTable("Profiles", ApplicationSchema);
			profile.HasKey(p => p.UserId);
			profile.HasOne<IdentityUser>()
				.WithOne()
				.HasForeignKey<UserProfile>(p => p.UserId)
				.OnDelete(DeleteBehavior.Cascade);
			profile.Property(p => p.Username).HasMaxLength(UserProfile.UsernameMaxLength);
			profile.Property(p => p.NormalizedUsername).HasMaxLength(UserProfile.UsernameMaxLength);
			profile.HasIndex(p => p.NormalizedUsername).IsUnique();
			profile.Property(p => p.DisplayName).HasMaxLength(UserProfile.DisplayNameMaxLength);
			profile.Property(p => p.Bio).HasMaxLength(UserProfile.BioMaxLength);
			profile.Property(p => p.AvatarKey).HasMaxLength(200);
			profile.ComplexCollection(p => p.Links, links => links.ToJson());
		});

		builder.Entity<Book>(book =>
		{
			book.ToTable("Books", ApplicationSchema);
			book.Property(b => b.SourceId).HasMaxLength(64);
			book.HasIndex(b => new { b.Source, b.SourceId }).IsUnique();
			book.Property(b => b.Isbn13).HasMaxLength(13);
			book.Property(b => b.Isbn10).HasMaxLength(10);
			book.HasIndex(b => b.Isbn13).IsUnique();
		});

		builder.Entity<Video>(video =>
		{
			video.ToTable("Videos", ApplicationSchema);
			video.Property(v => v.ImdbId).HasMaxLength(12);
			video.HasIndex(v => v.ImdbId).IsUnique();
		});

		builder.Entity<UserBook>(userBook =>
		{
			ConfigureShelfItem(userBook, "UserBooks");
			userBook.HasOne(ub => ub.Book)
				.WithMany()
				.HasForeignKey(ub => ub.BookId)
				.OnDelete(DeleteBehavior.Restrict);
			userBook.HasIndex(ub => new { ub.UserId, ub.BookId }).IsUnique();
		});

		builder.Entity<UserVideo>(userVideo =>
		{
			ConfigureShelfItem(userVideo, "UserVideos");
			userVideo.HasOne(uv => uv.Video)
				.WithMany()
				.HasForeignKey(uv => uv.VideoId)
				.OnDelete(DeleteBehavior.Restrict);
			userVideo.HasIndex(uv => new { uv.UserId, uv.VideoId }).IsUnique();
		});
	}

	/// <summary>
	/// Maps the fields every shelf item shares: its table, owner, notes length, and the rating range.
	/// </summary>
	private static void ConfigureShelfItem<TItem>(EntityTypeBuilder<TItem> item, string tableName)
		where TItem : ShelfItem
	{
		item.ToTable(tableName, ApplicationSchema, table => table.HasCheckConstraint(
			$"CK_{tableName}_Rating",
			$"\"{nameof(ShelfItem.Rating)}\" BETWEEN {ShelfItem.MinRating} AND {ShelfItem.MaxRating}"));
		item.HasOne<IdentityUser>()
			.WithMany()
			.HasForeignKey(i => i.UserId)
			.OnDelete(DeleteBehavior.Cascade);
		item.Property(i => i.Notes).HasMaxLength(ShelfItem.NotesMaxLength);
		// Lists show the newest items first.
		item.HasIndex(i => new { i.UserId, i.AddedAt });
	}
}
