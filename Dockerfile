# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy the solution source and publish the API
COPY . .

RUN dotnet publish TechnicalTest.API/TechnicalTest.API.csproj \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

# Create a directory for the persistent SQLite database
RUN mkdir -p /app/data && chown app:app /app/data

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=5250

EXPOSE 5250

USER app

ENTRYPOINT ["dotnet", "TechnicalTest.API.dll"]
