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

# Estágio 3: Rodar testes (se falhar, build para aqui)
FROM build AS test
WORKDIR /src
COPY ["tests/CatalogoApi.Tests/CatalogoApi.Tests.csproj", "CatalogoApi.Tests/"]
RUN dotnet restore "CatalogoApi.Tests/CatalogoApi.Tests.csproj"
COPY tests/ .
RUN dotnet test "CatalogoApi.Tests/CatalogoApi.Tests.csproj" -c Release --no-restore

# Estágio 4: Publicação dos arquivos
FROM test AS publish
RUN dotnet publish "CatalogoApi/CatalogoApi.csproj" -c Release -o /app/publish /p:UseAppHost=false --no-build

# Estágio 5: Imagem final limpa
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CatalogoApi.dll"]