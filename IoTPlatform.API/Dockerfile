# Stage 1: Build the API
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

# Copy the project files needed by the API.
COPY IoTPlatform.Domain/IoTPlatform.Domain.csproj IoTPlatform.Domain/
COPY IoTPlatform.Application/IoTPlatform.Application.csproj IoTPlatform.Application/
COPY IoTPlatform.Infrastructure/IoTPlatform.Infrastructure.csproj IoTPlatform.Infrastructure/
COPY IoTPlatform.API/IoTPlatform.API.csproj IoTPlatform.API/

# Restore NuGet dependencies.
RUN dotnet restore IoTPlatform.API/IoTPlatform.API.csproj

# Copy the application source code.
COPY . .

# Publish the API.
RUN dotnet publish IoTPlatform.API/IoTPlatform.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Stage 2: Run the API
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "IoTPlatform.API.dll"]