using Microsoft.Extensions.Hosting.Internal;
using Shelfspace.Server.Options;
using Shelfspace.Server.Services;
using Shelfspace.Server.Services.Implementations;
using MsOptions = Microsoft.Extensions.Options.Options;

namespace Shelfspace.Server.Tests.Services;

[TestClass]
public sealed class FileSystemImageStoreTests
{
	private string _root = null!;
	private FileSystemImageStore _store = null!;

	[TestInitialize]
	public void Initialize()
	{
		_root = Path.Combine(Path.GetTempPath(), "shelfspace-tests", Guid.NewGuid().ToString("N"));
		_store = new FileSystemImageStore(
			MsOptions.Create(new ImagesOptions { RootPath = _root }),
			new HostingEnvironment { ContentRootPath = Path.GetTempPath() });
	}

	[TestCleanup]
	public void Cleanup()
	{
		if (Directory.Exists(_root))
		{
			Directory.Delete(_root, recursive: true);
		}
	}

	[TestMethod]
	public async Task SaveAsync_ThenOpenAsync_RoundTrips()
	{
		var key = await _store.SaveAsync("avatars", new MemoryStream([1, 2, 3]), ImageContentTypes.Webp);

		StringAssert.StartsWith(key, "avatars/");
		StringAssert.EndsWith(key, ".webp");
		var image = await _store.OpenAsync(key);
		Assert.IsNotNull(image);
		await using (image.Content)
		{
			Assert.AreEqual(ImageContentTypes.Webp, image.ContentType);
			Assert.AreEqual(3, image.Content.Length);
		}
	}

	[TestMethod]
	public async Task DeleteAsync_RemovesFile_AndIgnoresMissingKeys()
	{
		var key = await _store.SaveAsync("avatars", new MemoryStream([1]), ImageContentTypes.Png);

		await _store.DeleteAsync(key);
		await _store.DeleteAsync(key);

		Assert.IsNull(await _store.OpenAsync(key));
	}

	[TestMethod]
	[DataRow("../secrets.png")]
	[DataRow("avatars/../../x.png")]
	[DataRow("avatars/0f8fad5bd9cb469fa165708d2b5fb9a2.exe")]
	[DataRow("avatars/0f8fad5bd9cb469fa165708d2b5fb9a2.png\n")]
	public async Task OpenAsync_KeyOfAnotherShape_ReturnsNull(string key)
	{
		Assert.IsNull(await _store.OpenAsync(key));
	}

	[TestMethod]
	public async Task SaveAsync_UnsupportedType_Throws()
	{
		await Assert.ThrowsExactlyAsync<ArgumentException>(
			() => _store.SaveAsync("avatars", new MemoryStream([1]), "image/svg+xml"));
	}

	[TestMethod]
	[DataRow(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, ImageContentTypes.Png)]
	[DataRow(new byte[] { 0xFF, 0xD8, 0xFF, 0xDB }, ImageContentTypes.Jpeg)]
	[DataRow(new byte[] { 0x52, 0x49, 0x46, 0x46, 1, 2, 3, 4, 0x57, 0x45, 0x42, 0x50 }, ImageContentTypes.Webp)]
	[DataRow(new byte[] { 0x52, 0x49, 0x46, 0x46, 1, 2, 3, 4, 0x57, 0x41, 0x56, 0x45 }, null)]
	[DataRow(new byte[] { 0x3C, 0x73, 0x76, 0x67 }, null)]
	public void Detect_RecognisesAcceptedTypes(byte[] header, string? expected)
	{
		Assert.AreEqual(expected, ImageContentTypes.Detect(header));
	}
}
