namespace Shelfspace.Server.Services;

/// <summary>
/// An image read back from an <see cref="IImageStore"/>. The caller disposes <see cref="Content"/>.
/// </summary>
/// <param name="Content">The image bytes.</param>
/// <param name="ContentType">The media type, such as image/png.</param>
public sealed record StoredImage(Stream Content, string ContentType);

/// <summary>
/// Stores images such as profile pictures by key, so the storage (a folder, an S3 bucket) can change without touching callers.
/// </summary>
public interface IImageStore
{
	/// <summary>
	/// Saves an image under a new key in a folder such as "avatars".
	/// </summary>
	/// <param name="folder">The folder to put the image in.</param>
	/// <param name="content">The image bytes.</param>
	/// <param name="contentType">The media type: image/png, image/jpeg or image/webp.</param>
	/// <param name="cancellationToken">Cancels the save.</param>
	/// <returns>The key to read or delete the image with.</returns>
	/// <exception cref="ArgumentException">The folder or media type is not supported.</exception>
	Task<string> SaveAsync(string folder, Stream content, string contentType, CancellationToken cancellationToken = default);

	/// <summary>
	/// Opens a stored image.
	/// </summary>
	/// <returns>The image, or <see langword="null"/> when nothing is stored under the key.</returns>
	Task<StoredImage?> OpenAsync(string key, CancellationToken cancellationToken = default);

	/// <summary>
	/// Deletes a stored image. Deleting a key that holds nothing does nothing.
	/// </summary>
	Task DeleteAsync(string key, CancellationToken cancellationToken = default);
}
