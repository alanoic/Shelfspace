namespace Shelfspace.Server.Services;

/// <summary>
/// The image types Shelfspace accepts, recognised by their first bytes rather than by a file name or header the client sends.
/// </summary>
internal static class ImageContentTypes
{
	public const string Png = "image/png";
	public const string Jpeg = "image/jpeg";
	public const string Webp = "image/webp";

	/// <summary>
	/// The number of leading bytes <see cref="Detect"/> needs.
	/// </summary>
	public const int HeaderLength = 12;

	private static ReadOnlySpan<byte> PngSignature => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
	private static ReadOnlySpan<byte> JpegSignature => [0xFF, 0xD8, 0xFF];
	private static ReadOnlySpan<byte> Riff => "RIFF"u8;
	private static ReadOnlySpan<byte> WebpMarker => "WEBP"u8;

	/// <summary>
	/// Recognises a PNG, JPEG or WebP image from its first bytes.
	/// </summary>
	/// <param name="header">At least the first <see cref="HeaderLength"/> bytes of the file, or the whole file if shorter.</param>
	/// <returns>The media type, or <see langword="null"/> when the bytes are none of the accepted types.</returns>
	public static string? Detect(ReadOnlySpan<byte> header)
	{
		if (header.StartsWith(PngSignature))
		{
			return Png;
		}
		if (header.StartsWith(JpegSignature))
		{
			return Jpeg;
		}
		if (header.Length >= HeaderLength && header.StartsWith(Riff) && header[8..12].SequenceEqual(WebpMarker))
		{
			return Webp;
		}
		return null;
	}

	/// <summary>
	/// Gets the file extension for an accepted media type.
	/// </summary>
	/// <returns>The extension with its dot, or <see langword="null"/> for any other media type.</returns>
	public static string? ToExtension(string contentType) => contentType switch
	{
		Png => ".png",
		Jpeg => ".jpg",
		Webp => ".webp",
		_ => null,
	};

	/// <summary>
	/// Gets the media type for the extension of an accepted image file.
	/// </summary>
	/// <returns>The media type, or <see langword="null"/> for any other extension.</returns>
	public static string? FromExtension(string extension) => extension switch
	{
		".png" => Png,
		".jpg" => Jpeg,
		".webp" => Webp,
		_ => null,
	};
}
