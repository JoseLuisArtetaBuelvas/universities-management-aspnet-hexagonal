# ---------- Etapa 1: compilar y publicar ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restaurar primero (capa en caché mientras no cambien los .csproj)
COPY Directory.Build.props UniversitiesManagement.sln ./
COPY src/UniversitiesManagement.Common/*.csproj src/UniversitiesManagement.Common/
COPY src/UniversitiesManagement.Domain/*.csproj src/UniversitiesManagement.Domain/
COPY src/UniversitiesManagement.Application/*.csproj src/UniversitiesManagement.Application/
COPY src/UniversitiesManagement.Infrastructure/*.csproj src/UniversitiesManagement.Infrastructure/
COPY src/UniversitiesManagement.Api/*.csproj src/UniversitiesManagement.Api/
RUN dotnet restore src/UniversitiesManagement.Api/UniversitiesManagement.Api.csproj

COPY src/ src/
RUN dotnet publish src/UniversitiesManagement.Api/UniversitiesManagement.Api.csproj \
    -c Release -o /app/publish --no-restore

# ---------- Etapa 2: imagen de ejecución ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production \
    PORT=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "UniversitiesManagement.Api.dll"]
