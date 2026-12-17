using System.Text.Json.Serialization;

namespace Shelfspace.Server.DTOs.Shelves;

/// <summary>
/// How far a user has got with a book or video on their shelf.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<ProgressStatus>))]
public enum ProgressStatus
{
	/// <summary>
	/// Not started yet.
	/// </summary>
	NotStarted,

	/// <summary>
	/// Being read or watched.
	/// </summary>
	InProgress,

	/// <summary>
	/// Paused, to be picked up again.
	/// </summary>
	OnHold,

	/// <summary>
	/// Read or watched to the end.
	/// </summary>
	Finished,

	/// <summary>
	/// Given up on.
	/// </summary>
	Abandoned,
}
