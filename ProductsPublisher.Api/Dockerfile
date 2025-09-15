#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ProductsPublisher.Api/ProductsPublisher.Api.csproj", "src/ProductsPublisher.Api/"]
COPY ["src/ProductsPublisher.Application/ProductsPublisher.Application.csproj", "src/ProductsPublisher.Application/"]
COPY ["src/ProductsPublisher.Domain/ProductsPublisher.Domain.csproj", "src/ProductsPublisher.Domain/"]
COPY ["src/Shared.Contracts/Shared.Contracts.csproj", "src/Shared.Contracts/"]
COPY ["src/ProductsPublisher.Infrastructure/ProductsPublisher.Infrastructure.csproj", "src/ProductsPublisher.Infrastructure/"]
RUN dotnet restore "./src/ProductsPublisher.Api/ProductsPublisher.Api.csproj"
COPY . .
WORKDIR "/src/src/ProductsPublisher.Api"
RUN dotnet build "./ProductsPublisher.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ProductsPublisher.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProductsPublisher.Api.dll"]