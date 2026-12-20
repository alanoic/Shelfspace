# The migrations image: an EF Core migration bundle that updates the database once and exits.
# Same image as the one `aspire publish` generates (PublishAsMigrationBundle). Build from the repository root:
#   docker build -f deploy/migrations.Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
# Keep in step with the EF Core version in Directory.Packages.props.
ARG DOTNET_EF_VERSION=10.0.16
RUN dotnet tool install --global dotnet-ef --version ${DOTNET_EF_VERSION}
ENV PATH="${PATH}:/root/.dotnet/tools" \
	DOTNET_CLI_TELEMETRY_OPTOUT=1 \
	DOTNET_NOLOGO=1
WORKDIR /src
# Restore first, so the package layer is cached until a project or package version changes.
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/Shelfspace.Server/Shelfspace.Server.csproj src/Shelfspace.Server/
RUN dotnet restore src/Shelfspace.Server/Shelfspace.Server.csproj --runtime linux-x64
COPY src/Shelfspace.Server/ src/Shelfspace.Server/
RUN dotnet ef migrations bundle \
	--project src/Shelfspace.Server/Shelfspace.Server.csproj \
	--configuration Release \
	--runtime linux-x64 \
	--self-contained \
	--output /out/efbundle

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build --chmod=0755 /out/efbundle /app/efbundle
ENTRYPOINT ["/bin/sh", "-c", "/app/efbundle -v --connection \"$ConnectionStrings__ShelfspaceDb\""]
