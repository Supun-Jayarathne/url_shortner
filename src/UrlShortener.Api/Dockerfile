# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore as distinct layers
COPY ["UrlShortener.Api.csproj", "."]
RUN dotnet restore "./UrlShortener.Api.csproj"

# Copy everything else and build
COPY . .
RUN dotnet build "./UrlShortener.Api.csproj" -c Release -o /app/build

# Publish Stage
FROM build AS publish
RUN dotnet publish "./UrlShortener.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:5433
EXPOSE 5433
ENTRYPOINT ["dotnet", "UrlShortener.Api.dll"]
