using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shelfspace.Server.Context;
using Testcontainers.PostgreSql;

namespace Shelfspace.Server.Tests;

/// <summary>
/// One PostgreSQL container for the whole test run, started by the first test that needs it (so Docker is only
/// needed for database tests). Each test gets its own freshly migrated database, so tests can run in parallel.
/// </summary>
[TestClass]
public sealed class PostgresDatabase
{
	/// <summary>
	/// The image Aspire runs locally, so tests see the same PostgreSQL version.
	/// </summary>
	private const string Image = "postgres:18.6";

	private static readonly Lazy<Task<PostgreSqlContainer>> Container = new(StartContainerAsync);

	/// <summary>
	/// Creates a new database with every migration applied.
	/// </summary>
	/// <returns>The connection string of the new database.</returns>
	public static async Task<string> CreateAsync()
	{
		var container = await Container.Value;
		var connectionString = new NpgsqlConnectionStringBuilder(container.GetConnectionString())
		{
			Database = $"test_{Guid.NewGuid():N}",
		}.ConnectionString;

		await using var context = CreateContext(connectionString);
		await context.Database.MigrateAsync();
		return connectionString;
	}

	/// <summary>
	/// Creates a context on a database made by <see cref="CreateAsync"/>.
	/// </summary>
	public static ApplicationDbContext CreateContext(string connectionString) =>
		new(new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(connectionString).Options);

	/// <summary>
	/// Adds an Identity user, which profiles and shelf items need as their owner.
	/// </summary>
	/// <returns>The user's id.</returns>
	public static async Task<string> AddUserAsync(ApplicationDbContext context, string name)
	{
		var user = new IdentityUser(name) { Email = $"{name}@example.test", NormalizedUserName = name.ToUpperInvariant() };
		context.Users.Add(user);
		await context.SaveChangesAsync();
		return user.Id;
	}

	[AssemblyCleanup]
	public static async Task StopContainerAsync()
	{
		if (Container.IsValueCreated)
		{
			await (await Container.Value).DisposeAsync();
		}
	}

	private static async Task<PostgreSqlContainer> StartContainerAsync()
	{
		var container = new PostgreSqlBuilder(Image).Build();
		await container.StartAsync();
		return container;
	}
}
