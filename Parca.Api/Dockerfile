FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Parca.Api/Parca.Api.csproj", "Parca.Api/"]
COPY ["Parca.Application/Parca.Application.csproj", "Parca.Application/"]
COPY ["Parca.Domain/Parca.Domain.csproj", "Parca.Domain/"]
COPY ["Parca.Infrastructure/Parca.Infrastructure.csproj", "Parca.Infrastructure/"]
RUN dotnet restore "Parca.Api/Parca.Api.csproj"
COPY . .
WORKDIR "/src/Parca.Api"
RUN dotnet build "./Parca.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Parca.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Parca.Api.dll"]
