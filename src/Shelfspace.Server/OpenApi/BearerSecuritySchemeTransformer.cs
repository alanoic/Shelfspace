using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Shelfspace.Server.OpenApi;

/// <summary>
/// Declares the Identity bearer token in the OpenAPI document and marks endpoints that require
/// authorization with it, so Scalar shows an Authentication panel and sends the token.
/// </summary>
internal sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer, IOpenApiOperationTransformer
{
	public const string SchemeName = "Bearer";

	public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
	{
		document.Components ??= new OpenApiComponents();
		document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
		document.Components.SecuritySchemes[SchemeName] = new OpenApiSecurityScheme
		{
			Type = SecuritySchemeType.Http,
			Scheme = "bearer",
			In = ParameterLocation.Header,
			Description = "The accessToken returned by POST /api/v1/auth/login.",
		};
		return Task.CompletedTask;
	}

	public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
	{
		var metadata = context.Description.ActionDescriptor.EndpointMetadata;
		var requiresAuthorization = metadata.OfType<IAuthorizeData>().Any() && !metadata.OfType<IAllowAnonymous>().Any();
		if (requiresAuthorization)
		{
			operation.Security ??= [];
			operation.Security.Add(new OpenApiSecurityRequirement
			{
				[new OpenApiSecuritySchemeReference(SchemeName, context.Document)] = [],
			});
		}
		return Task.CompletedTask;
	}
}
