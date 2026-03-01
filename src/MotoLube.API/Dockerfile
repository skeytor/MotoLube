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
WORKDIR /app
COPY ["src/MotoLube.API/MotoLube.API.csproj", "src/MotoLube.API/"]
COPY ["src/Core/MotoLube.Application/MotoLube.Application.csproj", "src/Core/MotoLube.Application/"]
COPY ["src/SharedKernel/SharedKernel.csproj", "src/SharedKernel/"]
COPY ["src/Core/MotoLube.Domain/MotoLube.Domain.csproj", "src/Core/MotoLube.Domain/"]
COPY ["src/Core/MotoLube.Persistence/MotoLube.Persistence.csproj", "src/Core/MotoLube.Persistence/"]
RUN dotnet restore "./src/MotoLube.API/MotoLube.API.csproj"
COPY . .
WORKDIR "/app/src/MotoLube.API"
RUN dotnet build "./MotoLube.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MotoLube.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MotoLube.API.dll"]