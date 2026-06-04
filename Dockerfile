# Estágio 1: Base de execução (runtime)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

# Estágio 2: SDK para restaurar e compilar
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/CatalogoApi/CatalogoApi.csproj", "CatalogoApi/"]
RUN dotnet restore "CatalogoApi/CatalogoApi.csproj"
COPY src/ .
RUN dotnet build "CatalogoApi/CatalogoApi.csproj" -c Release --no-restore

# Estágio 3: Publicação dos arquivos
FROM build AS publish
RUN dotnet publish "CatalogoApi/CatalogoApi.csproj" -c Release -o /app/publish /p:UseAppHost=false --no-build

# Estágio 4: Imagem final limpa
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CatalogoApi.dll"]