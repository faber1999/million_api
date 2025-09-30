FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# Environment variables for security
ENV MONGODB_CONNECTION_STRING=""
ENV JWT_SECRET=""
ENV ASPNETCORE_ENVIRONMENT=Production

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Instalar ReportGenerator globalmente para generar reportes de cobertura
RUN dotnet tool install -g dotnet-reportgenerator-globaltool
ENV PATH="$PATH:/root/.dotnet/tools"

# Copiar archivos de proyecto (rutas corregidas)
COPY ["million_api.csproj", "./"]
COPY ["Million.Api.Application/Million.Api.Application.csproj", "Million.Api.Application/"]
COPY ["Million.Api.Domain/Million.Api.Domain.csproj", "Million.Api.Domain/"]
COPY ["Million.Api.Infrastructure/Million.Api.Infrastructure.csproj", "Million.Api.Infrastructure/"]
COPY ["Million.Api.Tests/Million.Api.Tests.csproj", "Million.Api.Tests/"]

# Restore dependencies para todos los proyectos
RUN dotnet restore "million_api.csproj"
RUN dotnet restore "Million.Api.Tests/Million.Api.Tests.csproj"

# Copiar todo el código fuente
COPY . .
WORKDIR "/src"

# Build del proyecto principal
RUN dotnet build "million_api.csproj" -c Release -o /app/build

# ?? EJECUTAR TESTS Y GENERAR REPORTES
# Ejecutar tests con cobertura de código
RUN echo "?? Ejecutando tests con cobertura..." && \
    dotnet test "Million.Api.Tests/Million.Api.Tests.csproj" \
    --collect:"XPlat Code Coverage" \
    --results-directory:Million.Api.Tests/TestResults \
    --logger "console;verbosity=detailed" \
    --configuration Release

# Generar reporte HTML filtrado de cobertura
RUN echo "?? Generando reporte de cobertura..." && \
    reportgenerator \
    -reports:"Million.Api.Tests/TestResults/*/coverage.cobertura.xml" \
    -targetdir:"/app/test-results" \
    -reporttypes:Html \
    -classfilters:"-Controllers.*;-Million.Api.Infrastructure.*;-Program;-*Repository;-*TokenService;-*Settings;-*Configuration*;-*DependencyInjection*;-*PasswordHasher;-*Context;-Million.Api.Application.Mappings.*;-Million.Api.Application.Validations.*" && \
    echo "? Reporte de cobertura generado exitosamente"

# Publish
FROM build AS publish
RUN dotnet publish "million_api.csproj" -c Release -o /app/publish

# Final stage
FROM base AS final
WORKDIR /app

# Crear directorio wwwroot si no existe
RUN mkdir -p wwwroot

# Copiar la aplicación publicada
COPY --from=publish /app/publish .

# Copiar los reportes de test al directorio wwwroot para servir como archivos estáticos
COPY --from=build /app/test-results ./wwwroot/test-results

# Mostrar información sobre los reportes generados
RUN echo "?? Reportes de tests disponibles en /test-results/" && \
    ls -la wwwroot/test-results/ || echo "Directorio de reportes no encontrado"

# Security note about environment variables
RUN echo "?? Security: Using environment variables for sensitive configuration"

ENTRYPOINT ["dotnet", "million_api.dll"]