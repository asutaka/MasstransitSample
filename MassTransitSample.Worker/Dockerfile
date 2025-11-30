# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["MassTransitSample.Worker/MassTransitSample.Worker.csproj", "MassTransitSample.Worker/"]
COPY ["MassTransitSample.Services.Contracts/MassTransitSample.Services.Contracts.csproj", "MassTransitSample.Services.Contracts/"]
COPY ["MassTransitSample.Saga/MassTransitSample.Saga.csproj", "MassTransitSample.Saga/"]

RUN dotnet restore "MassTransitSample.Worker/MassTransitSample.Worker.csproj"

# Copy all source files
COPY . .

# Build the application
WORKDIR "/src/MassTransitSample.Worker"
RUN dotnet build "MassTransitSample.Worker.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "MassTransitSample.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 5002

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MassTransitSample.Worker.dll"]
