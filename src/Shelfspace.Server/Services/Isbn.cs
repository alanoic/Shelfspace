namespace Shelfspace.Server.Services;

/// <summary>
/// Normalizes ISBNs so the same edition matches whichever source or form it came from.
/// </summary>
internal static class Isbn
{
	/// <summary>
	/// Gets the ISBN-13 of an edition from its ISBN-13 or, failing that, its ISBN-10.
	/// </summary>
	/// <param name="isbn13">The ISBN-13, with or without hyphens and spaces.</param>
	/// <param name="isbn10">The ISBN-10, with or without hyphens and spaces.</param>
	/// <returns>The 13 digits, or <see langword="null"/> when neither value is a well-formed ISBN.</returns>
	public static string? ToIsbn13(string? isbn13, string? isbn10)
	{
		var digits13 = Clean(isbn13);
		if (digits13 is { Length: 13 } && digits13.All(char.IsAsciiDigit)
			&& (digits13.StartsWith("978", StringComparison.Ordinal) || digits13.StartsWith("979", StringComparison.Ordinal)))
		{
			return digits13;
		}

		var digits10 = Clean(isbn10)?.ToUpperInvariant();
		if (digits10 is { Length: 10 } && digits10[..9].All(char.IsAsciiDigit) && (char.IsAsciiDigit(digits10[9]) || digits10[9] == 'X'))
		{
			// An ISBN-10 becomes an ISBN-13 with the 978 prefix and a new check digit.
			var body = "978" + digits10[..9];
			var sum = 0;
			for (var i = 0; i < body.Length; i++)
			{
				sum += (body[i] - '0') * (i % 2 == 0 ? 1 : 3);
			}
			return body + (char)('0' + ((10 - (sum % 10)) % 10));
		}
		return null;
	}

	private static string? Clean(string? isbn) => isbn?.Replace("-", "").Replace(" ", "").Trim();
}
