using System.Text.Json.Serialization;

namespace Shelfspace.Server.DTOs.Shelves;

/// <summary>
/// The kind of copy a user owns.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<CopyFormat>))]
public enum CopyFormat
{
	/// <summary>
	/// A physical copy, such as a printed book or a disc.
	/// </summary>
	Physical,

	/// <summary>
	/// A digital copy, such as an ebook, an audiobook or a purchased download.
	/// </summary>
	Digital,
}
