using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using Shelfspace.Server.Options;

namespace Shelfspace.Server.Services.Implementations;

/// <summary>
/// Stores images as files in a folder: a Docker volume in Compose, a folder under the content root in development.
/// </summary>
/// <remarks>Keys look like avatars/0f8fad5bd9cb469fa165708d2b5fb9a2.png. Keys of any other shape are refused,
/// so a key can never point outside the root folder.</remarks>
public sealed partial class FileSystemImageStore(IOptions<ImagesOptions> options, IHostEnvironment environment) : IImageStore
{
	private readonly string _rootPath = Path.GetFullPath(options.Value.RootPath, environment.ContentRootPath);

	/// <inheritdoc/>
	public async Task<string> SaveAsync(string folder, Stream content, string contentType, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(content);
		if (!FolderPattern().IsMatch(folder ?? ""))
		{
			throw new ArgumentException("The folder must be lower-case letters only.", nameof(folder));
		}
		var extension = ImageContentTypes.ToExtension(contentType)
			?? throw new ArgumentException($"Images of type {contentType} are not supported.", nameof(contentType));

		var key = $"{folder}/{Guid.NewGuid():N}{extension}";
		var path = ToPath(key);
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);

		try
		{
			await using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
			await content.CopyToAsync(file, cancellationToken);
		}
		catch
		{
			File.Delete(path);
			throw;
		}
		return key;
	}

	/// <inheritdoc/>
	public Task<StoredImage?> OpenAsync(string key, CancellationToken cancellationToken = default)
	{
		if (!IsValidKey(key))
		{
			return Task.FromResult<StoredImage?>(null);
		}

		try
		{
			var stream = new FileStream(ToPath(key), FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);
			var contentType = ImageContentTypes.FromExtension(Path.GetExtension(key))!;
			return Task.FromResult<StoredImage?>(new StoredImage(stream, contentType));
		}
		catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
		{
			return Task.FromResult<StoredImage?>(null);
		}
	}

	/// <inheritdoc/>
	public Task DeleteAsync(string key, CancellationToken cancellationToken = default)
	{
		if (IsValidKey(key))
		{
			// File.Delete does nothing when the file does not exist.
			File.Delete(ToPath(key));
		}
		return Task.CompletedTask;
	}

	/// <summary>
	/// Gets whether a key has the shape <see cref="SaveAsync"/> gives keys.
	/// </summary>
	internal static bool IsValidKey(string? key) => key is not null && KeyPattern().IsMatch(key);

	private string ToPath(string key) => Path.Combine(_rootPath, key.Replace('/', Path.DirectorySeparatorChar));

	[GeneratedRegex(@"^[a-z]{1,30}\z")]
	private static partial Regex FolderPattern();

	[GeneratedRegex(@"^[a-z]{1,30}/[0-9a-f]{32}\.(png|jpg|webp)\z")]
	private static partial Regex KeyPattern();
}
