# Stage 1: Build the MVC application
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

# Copy the required project files.
COPY IoTPlatform.Domain/IoTPlatform.Domain.csproj IoTPlatform.Domain/
COPY IoTPlatform.Application/IoTPlatform.Application.csproj IoTPlatform.Application/
COPY IoTPlatform.Web/IoTPlatform.Web.csproj IoTPlatform.Web/

# Restore NuGet dependencies.
RUN dotnet restore IoTPlatform.Web/IoTPlatform.Web.csproj

# Copy the application source code.
COPY . .

# Publish the MVC application.
RUN dotnet publish IoTPlatform.Web/IoTPlatform.Web.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Stage 2: Run the MVC application
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "IoTPlatform.Web.dll"]