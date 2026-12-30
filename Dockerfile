# Estagio 1: compilar e publicar, na arquitetura da maquina da esteira
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/CatalogoApi/CatalogoApi.csproj CatalogoApi/
RUN dotnet restore CatalogoApi/CatalogoApi.csproj
COPY src/ .
RUN dotnet publish CatalogoApi/CatalogoApi.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Estagio 2: imagem final, so com o runtime e sem usuario root
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "CatalogoApi.dll"]