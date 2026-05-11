FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Api/Wap.Api.csproj", "src/Api/"]
COPY ["src/Application/Wap.Application.csproj", "src/Application/"]
COPY ["src/Core/Wap.Core.csproj", "src/Core/"]
COPY ["src/Infrastructure/Wap.Infrastructure.csproj", "src/Infrastructure/"]
RUN dotnet restore "src/Api/Wap.Api.csproj"
COPY . .
WORKDIR "/src/src/Api"
RUN dotnet build "Wap.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Wap.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Wap.Api.dll"]
