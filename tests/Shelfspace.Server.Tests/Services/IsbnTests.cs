using Shelfspace.Server.Services;

namespace Shelfspace.Server.Tests.Services;

[TestClass]
public sealed class IsbnTests
{
	[TestMethod]
	[DataRow("9780141439518", null, "9780141439518")]
	[DataRow("978-0-14-143951-8", null, "9780141439518")]
	[DataRow(null, "0141439513", "9780141439518")]
	[DataRow(null, "054792822X", "9780547928227")]
	[DataRow(null, "0-451-52493-4", "9780451524935")]
	[DataRow("not an isbn", "0141439513", "9780141439518")]
	[DataRow("1234567890123", null, null)]
	[DataRow(null, "12345", null)]
	[DataRow(null, null, null)]
	public void ToIsbn13_NormalizesOrConverts(string? isbn13, string? isbn10, string? expected)
	{
		Assert.AreEqual(expected, Isbn.ToIsbn13(isbn13, isbn10));
	}
}
