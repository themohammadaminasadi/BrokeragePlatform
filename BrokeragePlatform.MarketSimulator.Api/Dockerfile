# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Packages.props", "."]
COPY ["BrokeragePlatform.MarketSimulator.Api/BrokeragePlatform.MarketSimulator.Api.csproj", "BrokeragePlatform.MarketSimulator.Api/"]
COPY ["BrokeragePlatform.MarketSimulator.Infrastructure/BrokeragePlatform.MarketSimulator.Infrastructure.csproj", "BrokeragePlatform.MarketSimulator.Infrastructure/"]
COPY ["BrokeragePlatform.MarketSimulator.Application/BrokeragePlatform.MarketSimulator.Application.csproj", "BrokeragePlatform.MarketSimulator.Application/"]
COPY ["BrokeragePlatform.MarketSimulator.Domain/BrokeragePlatform.MarketSimulator.Domain.csproj", "BrokeragePlatform.MarketSimulator.Domain/"]
COPY ["BrokeragePlatform.OMS.Infrastructure/BrokeragePlatform.OMS.Infrastructure.csproj", "BrokeragePlatform.OMS.Infrastructure/"]
COPY ["BrokeragePlatform.Domain/BrokeragePlatform.Domain.csproj", "BrokeragePlatform.Domain/"]
COPY ["BrokeragePlatform.OMS.Application/BrokeragePlatform.OMS.Application.csproj", "BrokeragePlatform.OMS.Application/"]
COPY ["BrokeragePlatform.OMS.Domain/BrokeragePlatform.OMS.Domain.csproj", "BrokeragePlatform.OMS.Domain/"]
COPY ["BrokeragePlatform.ServiceDefaults/BrokeragePlatform.ServiceDefaults.csproj", "BrokeragePlatform.ServiceDefaults/"]
RUN dotnet restore "./BrokeragePlatform.MarketSimulator.Api/BrokeragePlatform.MarketSimulator.Api.csproj"
COPY . .
WORKDIR "/src/BrokeragePlatform.MarketSimulator.Api"
RUN dotnet build "./BrokeragePlatform.MarketSimulator.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BrokeragePlatform.MarketSimulator.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BrokeragePlatform.MarketSimulator.Api.dll"]