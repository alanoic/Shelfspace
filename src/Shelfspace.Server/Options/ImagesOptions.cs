namespace Shelfspace.Server.Options;

/// <summary>
/// Settings for stored images such as profile pictures, bound from the "Images" configuration section.
/// </summary>
public sealed class ImagesOptions
{
	/// <summary>
	/// The name of the configuration section for images.
	/// </summary>
	public const string SectionName = "Images";

	/// <summary>
	/// Gets or sets the folder images are stored in. A relative path is resolved against the content root.
	/// In Docker Compose it points into the server's data volume.
	/// </summary>
	public string RootPath { get; set; } = "data/images";

	/// <summary>
	/// Gets or sets the largest image accepted, in bytes.
	/// </summary>
	public long MaxBytes { get; set; } = 2 * 1024 * 1024;
}
