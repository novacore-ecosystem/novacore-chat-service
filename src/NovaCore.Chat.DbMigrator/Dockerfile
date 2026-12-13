# Build from the repository root:
#   docker build -f src/NovaCore.Chat.DbMigrator/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.Chat.Application/NovaCore.Chat.Application.csproj", "src/NovaCore.Chat.Application/"]
COPY ["src/NovaCore.Chat.Domain/NovaCore.Chat.Domain.csproj", "src/NovaCore.Chat.Domain/"]
COPY ["src/NovaCore.Chat.Infrastructure/NovaCore.Chat.Infrastructure.csproj", "src/NovaCore.Chat.Infrastructure/"]
COPY ["src/NovaCore.Chat.Persistence/NovaCore.Chat.Persistence.csproj", "src/NovaCore.Chat.Persistence/"]
COPY ["src/NovaCore.Chat.DbMigrator/NovaCore.Chat.DbMigrator.csproj", "src/NovaCore.Chat.DbMigrator/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token     env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)"     dotnet restore "src/NovaCore.Chat.DbMigrator/NovaCore.Chat.DbMigrator.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.Chat.DbMigrator/NovaCore.Chat.DbMigrator.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "NovaCore.Chat.DbMigrator.dll"]
