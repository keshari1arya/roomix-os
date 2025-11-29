# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-env
WORKDIR /app

# Copy csproj files and restore dependencies
COPY ["src/RoomixOS.Api/RoomixOS.Api.csproj", "src/RoomixOS.Api/"]
COPY ["src/RoomixOS.Application/RoomixOS.Application.csproj", "src/RoomixOS.Application/"]
COPY ["src/RoomixOS.Domain/RoomixOS.Domain.csproj", "src/RoomixOS.Domain/"]
COPY ["src/RoomixOS.Infrastructure/RoomixOS.Infrastructure.csproj", "src/RoomixOS.Infrastructure/"]
COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]

RUN dotnet restore "src/RoomixOS.Api/RoomixOS.Api.csproj"

# Copy source code and build
COPY src/ src/
WORKDIR /app/src/RoomixOS.Api
RUN dotnet build "RoomixOS.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build-env AS publish
RUN dotnet publish "RoomixOS.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Install curl for health checks
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

# Create logs directory
RUN mkdir -p /app/logs

# Copy published application
COPY --from=publish /app/publish .

# Create non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser:appuser /app
USER appuser

# Expose port
EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=10s --retries=3 --start-period=60s \
    CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "RoomixOS.Api.dll"]