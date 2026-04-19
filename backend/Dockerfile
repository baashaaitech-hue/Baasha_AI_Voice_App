# ── Base runtime ─────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000

# ── Build stage ───────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/BaashaAI.API/BaashaAI.API.csproj", "src/BaashaAI.API/"]
COPY ["src/BaashaAI.Application/BaashaAI.Application.csproj", "src/BaashaAI.Application/"]
COPY ["src/BaashaAI.Domain/BaashaAI.Domain.csproj", "src/BaashaAI.Domain/"]
COPY ["src/BaashaAI.Infrastructure/BaashaAI.Infrastructure.csproj", "src/BaashaAI.Infrastructure/"]

RUN dotnet restore "src/BaashaAI.API/BaashaAI.API.csproj"

COPY . .

WORKDIR "/src/src/BaashaAI.API"
RUN dotnet build "BaashaAI.API.csproj" -c Release -o /app/build

# ── Publish stage ─────────────────────────────────────────────────────────────
FROM build AS publish
RUN dotnet publish "BaashaAI.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ── Development stage (hot reload) ────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS development
WORKDIR /app
ENV DOTNET_USE_POLLING_FILE_WATCHER=true
ENTRYPOINT ["dotnet", "watch", "run", "--project", "src/BaashaAI.API/BaashaAI.API.csproj", "--no-launch-profile"]

# ── Production stage ──────────────────────────────────────────────────────────
FROM base AS production
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BaashaAI.API.dll"]
