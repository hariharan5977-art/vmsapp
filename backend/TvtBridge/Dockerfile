# Use the official .NET 9.0 SDK on Windows Server Core as build image
FROM mcr.microsoft.com/dotnet/sdk:9.0-windowsservercore-ltsc2022 AS build
WORKDIR /src

# Copy project files
COPY ["backend/TvtBridge/TvtBridge.csproj", "backend/TvtBridge/"]
COPY ["backend/TvtVms/TvtVms.Video/TvtVms.Video.csproj", "backend/TvtVms/TvtVms.Video/"]
COPY ["backend/TvtVms/TvtVms.Core/TvtVms.Core.csproj", "backend/TvtVms/TvtVms.Core/"]

# Restore dependencies
RUN dotnet restore "backend/TvtBridge/TvtBridge.csproj" --runtime win-x64

# Copy entire source
COPY . .

# Publish self-contained win-x64 release build
WORKDIR "/src/backend/TvtBridge"
RUN dotnet publish "TvtBridge.csproj" -c Release -o /app/publish -r win-x64 --self-contained true

# Final stage - using Windows Server Core with runtime dependencies
FROM mcr.microsoft.com/dotnet/runtime:9.0-windowsservercore-ltsc2022 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Install FFmpeg inside the container
USER ContainerAdministrator
RUN powershell -Command \
    $ErrorActionPreference = 'Stop'; \
    Invoke-WebRequest -Uri "https://github.com/GyanD/codexffmpeg/releases/download/2024-04-25-git-9e5c3e070b/ffmpeg-2024-04-25-git-9e5c3e070b-essentials_build.zip" -OutFile ffmpeg.zip; \
    Expand-Archive ffmpeg.zip -DestinationPath C:\; \
    Move-Item C:\ffmpeg-2024-04-25-git-9e5c3e070b-essentials_build\bin\ffmpeg.exe C:\app\ffmpeg.exe; \
    Remove-Item -Recurse -Force C:\ffmpeg-2024-04-25-git-9e5c3e070b-essentials_build, ffmpeg.zip

# Expose bridge port
EXPOSE 5001

# Run TvtBridge.exe
ENTRYPOINT ["TvtBridge.exe"]
