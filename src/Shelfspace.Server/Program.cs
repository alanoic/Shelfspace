using Microsoft.AspNetCore.Identity;
using Scalar.AspNetCore;
using Shelfspace.Server.Context;
using Shelfspace.Server.OpenApi;
using Shelfspace.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
	options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
	options.AddOperationTransformer<BearerSecuritySchemeTransformer>();
});

builder.AddNpgsqlDbContext<ApplicationDbContext>(connectionName: "ShelfspaceDb");
builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<IdentityUser>()
	.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddBooks(builder.Configuration);
builder.Services.AddVideos(builder.Configuration);
builder.Services.AddProfiles(builder.Configuration);
builder.Services.AddShelves();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

// OpenAPI + Scalar: always in development, elsewhere only when ApiReference:Enabled is true.
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("ApiReference:Enabled"))
{
	app.MapOpenApi();
	app.MapScalarApiReference("/scalar");
}

app.MapDefaultEndpoints();
var auth = app.MapGroup("/api/v1/auth")
	.WithTags("Authentication");
auth.MapIdentityApi<IdentityUser>();
// MapIdentityApi has no logout. Signing out clears the cookie of /login?useCookies=true; bearer clients just drop their tokens.
auth.MapPost("/logout", async (SignInManager<IdentityUser> signInManager) =>
	{
		await signInManager.SignOutAsync();
		return TypedResults.NoContent();
	})
	.WithSummary("Signs out the caller by clearing the sign-in cookie.")
	.WithDescription("Always answers 204, also when the caller was not signed in.");
app.MapControllers();

app.UseFileServer();

app.Run();
