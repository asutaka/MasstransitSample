# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["MassTransitSample.API/MassTransitSample.API.csproj", "MassTransitSample.API/"]
COPY ["MassTransitSample.Services.Contracts/MassTransitSample.Services.Contracts.csproj", "MassTransitSample.Services.Contracts/"]
COPY ["MassTransitSample.Saga/MassTransitSample.Saga.csproj", "MassTransitSample.Saga/"]

RUN dotnet restore "MassTransitSample.API/MassTransitSample.API.csproj"

# Copy all source files
COPY . .

# Build the application
WORKDIR "/src/MassTransitSample.API"
RUN dotnet build "MassTransitSample.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "MassTransitSample.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 5000

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MassTransitSample.API.dll"]
