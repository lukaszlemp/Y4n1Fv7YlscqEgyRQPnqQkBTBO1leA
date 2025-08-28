# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/Insert.CurrencyWallet/Insert.CurrencyWallet.csproj", "src/Insert.CurrencyWallet/"]
RUN dotnet restore "./src/Insert.CurrencyWallet/Insert.CurrencyWallet.csproj"

COPY ["src/Insert.CurrencyWallet.Infrastructure.SchemaMigrations/Insert.CurrencyWallet.Infrastructure.SchemaMigrations.csproj", "src/Insert.CurrencyWallet.Infrastructure.SchemaMigrations/"]
RUN dotnet restore "./src/Insert.CurrencyWallet.Infrastructure.SchemaMigrations/Insert.CurrencyWallet.Infrastructure.SchemaMigrations.csproj"

COPY src ./src
COPY tests /tests

WORKDIR "/src/src/Insert.CurrencyWallet"
RUN dotnet build "./Insert.CurrencyWallet.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS test
RUN find /tests -name "*.csproj" -print0 | xargs -0 -n1 dotnet test -c $BUILD_CONFIGURATION

FROM build AS publish
WORKDIR /src/src/Insert.CurrencyWallet
RUN dotnet publish "./Insert.CurrencyWallet.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM build AS migrations_build
WORKDIR "/src/src/Insert.CurrencyWallet.Infrastructure.SchemaMigrations"
RUN dotnet publish "./Insert.CurrencyWallet.Infrastructure.SchemaMigrations.csproj" -c $BUILD_CONFIGURATION -o /app/migrations


FROM base AS final
WORKDIR /app

USER root

COPY --from=publish /app/publish .
COPY --from=migrations_build /app/migrations ./migrations
COPY entrypoint.sh /app/entrypoint.sh
RUN chmod +x /app/entrypoint.sh
RUN apt-get update && apt-get install -y postgresql-client && rm -rf /var/lib/apt/lists/* #need to install pgclient to proper handle migrations

USER $APP_UID

ENTRYPOINT ["/app/entrypoint.sh"]
#ENTRYPOINT ["dotnet", "Insert.CurrencyWallet.dll"]