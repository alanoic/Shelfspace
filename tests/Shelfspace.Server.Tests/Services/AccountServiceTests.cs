using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Shelfspace.Server.Context;
using Shelfspace.Server.DTOs.Profiles;
using Shelfspace.Server.DTOs.Shelves;
using Shelfspace.Server.Options;
using Shelfspace.Server.Services;
using Shelfspace.Server.Services.Fake;
using Shelfspace.Server.Services.Implementations;
using MsOptions = Microsoft.Extensions.Options.Options;

namespace Shelfspace.Server.Tests.Services;

[TestClass]
public sealed class AccountServiceTests
{
	private const string Password = "Correct-horse-1";

	private string _connectionString = null!;
	private string _imagesPath = null!;
	private ServiceProvider _provider = null!;
	private AsyncServiceScope _scope;
	private string _userId = null!;

	[TestInitialize]
	public async Task InitializeAsync()
	{
		_connectionString = await PostgresDatabase.CreateAsync();
		_imagesPath = Path.Combine(Path.GetTempPath(), "shelfspace-tests", Guid.NewGuid().ToString("N"));

		var services = new ServiceCollection();
		services.AddLogging();
		services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(_connectionString));
		services.AddIdentityCore<IdentityUser>().AddEntityFrameworkStores<ApplicationDbContext>();
		_provider = services.BuildServiceProvider();
		_scope = _provider.CreateAsyncScope();

		var userManager = _scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
		var user = new IdentityUser("alice@example.test") { Email = "alice@example.test" };
		var created = await userManager.CreateAsync(user, Password);
		Assert.IsTrue(created.Succeeded, string.Join(" ", created.Errors.Select(e => e.Description)));
		_userId = user.Id;
	}

	[TestCleanup]
	public async Task CleanupAsync()
	{
		await _scope.DisposeAsync();
		await _provider.DisposeAsync();
		if (Directory.Exists(_imagesPath))
		{
			Directory.Delete(_imagesPath, recursive: true);
		}
	}

	[TestMethod]
	public async Task DeleteAccountAsync_RightPassword_DeletesUserProfileShelvesAndImage()
	{
		var context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
		var profiles = ProfilesServiceTests.CreateService(context, _imagesPath);
		await profiles.SaveProfileAsync(_userId, new SaveProfileRequest { Username = "alice" });
		await profiles.SetAvatarAsync(_userId, new MemoryStream(ProfilesServiceTests.Png));
		var shelf = new ShelfBooksService(context, new FakeBooksService(), MsOptions.Create(new BooksOptions()), TimeProvider.System);
		await shelf.AddBookAsync(_userId, new AddShelfBookRequest { BookId = "fake-1" });

		var result = await CreateService().DeleteAccountAsync(_userId, Password);

		Assert.AreEqual(DeleteAccountResult.Deleted, result);
		await using var check = PostgresDatabase.CreateContext(_connectionString);
		Assert.AreEqual(0, await check.Users.CountAsync());
		Assert.AreEqual(0, await check.Profiles.CountAsync());
		Assert.AreEqual(0, await check.UserBooks.CountAsync());
		Assert.AreEqual(1, await check.Books.CountAsync(), "The shared catalogue keeps the book.");
		Assert.IsEmpty(Directory.GetFiles(Path.Combine(_imagesPath, ProfilesService.AvatarFolder)));
	}

	[TestMethod]
	public async Task DeleteAccountAsync_WrongPassword_KeepsTheAccount()
	{
		var result = await CreateService().DeleteAccountAsync(_userId, "wrong");

		Assert.AreEqual(DeleteAccountResult.WrongPassword, result);
		await using var check = PostgresDatabase.CreateContext(_connectionString);
		Assert.AreEqual(1, await check.Users.CountAsync());
	}

	[TestMethod]
	public async Task DeleteAccountAsync_UnknownUser_ReturnsNotFound()
	{
		Assert.AreEqual(DeleteAccountResult.NotFound, await CreateService().DeleteAccountAsync("no-such-user", Password));
	}

	private AccountService CreateService()
	{
		var options = MsOptions.Create(new ImagesOptions { RootPath = _imagesPath });
		var store = new FileSystemImageStore(options, new Microsoft.Extensions.Hosting.Internal.HostingEnvironment { ContentRootPath = Path.GetTempPath() });
		return new AccountService(
			_scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>(),
			_scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(),
			store,
			NullLogger<AccountService>.Instance);
	}
}
