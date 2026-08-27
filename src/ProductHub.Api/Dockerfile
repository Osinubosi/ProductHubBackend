FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

WORKDIR /app

RUN mkdir -p /app/logs

EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["src/ProductHub.Api/ProductHub.Api.csproj", "src/ProductHub.Api/"]
COPY ["src/ProductHub.Application/ProductHub.Application.csproj", "src/ProductHub.Application/"]
COPY ["src/ProductHub.Contracts/ProductHub.Contracts.csproj", "src/ProductHub.Contracts/"]
COPY ["src/ProductHub.Domain/ProductHub.Domain.csproj", "src/ProductHub.Domain/"]
COPY ["src/ProductHub.Infrastructure/ProductHub.Infrastructure.csproj", "src/ProductHub.Infrastructure/"]

RUN dotnet restore "src/ProductHub.Api/ProductHub.Api.csproj"

COPY . .

WORKDIR "/src/src/ProductHub.Api"

RUN dotnet build "ProductHub.Api.csproj" \
    -c Release \
    -o /app/build

FROM build AS publish

RUN dotnet publish "ProductHub.Api.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM base AS final

WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "ProductHub.Api.dll"]