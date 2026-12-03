# Use the official .NET 8.0 SDK as build image (Linux-based)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["backend/VmsWanGateway/VmsWanGateway.csproj", "backend/VmsWanGateway/"]

# Restore dependencies
RUN dotnet restore "backend/VmsWanGateway/VmsWanGateway.csproj"

# Copy entire source
COPY . .

# Publish release build
WORKDIR "/src/backend/VmsWanGateway"
RUN dotnet publish "VmsWanGateway.csproj" -c Release -o /app/publish

# Final stage - using lightweight Linux ASP.NET Core runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Expose gateway port (Render automatically maps $PORT to external HTTPS)
ENV ASPNETCORE_HTTP_PORTS=5002
EXPOSE 5002

# Run VmsWanGateway
ENTRYPOINT ["dotnet", "VmsWanGateway.dll"]
