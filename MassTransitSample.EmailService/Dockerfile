# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["MassTransitSample.EmailService/MassTransitSample.EmailService.csproj", "MassTransitSample.EmailService/"]
COPY ["MassTransitSample.Services.Contracts/MassTransitSample.Services.Contracts.csproj", "MassTransitSample.Services.Contracts/"]

RUN dotnet restore "MassTransitSample.EmailService/MassTransitSample.EmailService.csproj"

# Copy all source files
COPY . .

# Build the application
WORKDIR "/src/MassTransitSample.EmailService"
RUN dotnet build "MassTransitSample.EmailService.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "MassTransitSample.EmailService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MassTransitSample.EmailService.dll"]
