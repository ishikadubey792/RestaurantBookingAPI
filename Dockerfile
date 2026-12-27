# Stage 1: Build and publish the ASP.NET Core 10 API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore dependencies first for better Docker layer caching
COPY ["RestaurantBookingAPI.csproj", "./"]
RUN dotnet restore "RestaurantBookingAPI.csproj"

# Copy remaining backend source and publish
COPY . .
RUN dotnet publish "RestaurantBookingAPI.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Stage 2: Minimal ASP.NET Core runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Copy published application
COPY --from=build /app/publish .

# Ensure upload directories exist and are writable by the non-root app user
RUN mkdir -p /app/wwwroot/uploads/restaurants /app/wwwroot/uploads/menus \
    && chown -R $APP_UID:$APP_UID /app/wwwroot/uploads

USER $APP_UID

# Default Render port (overridden automatically if Render sets PORT)
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

# Honor Render's dynamically injected PORT env var (fallback to 10000)
ENTRYPOINT ["sh", "-c", "exec dotnet RestaurantBookingAPI.dll --urls http://0.0.0.0:${PORT:-10000}"]
