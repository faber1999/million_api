# ?? Test Coverage - Organización de Resultados

## ?? Estructura de Directorios

### ? **CORRECTO - Organización Actual:**
```
Million.Api.Tests/
??? TestResults/                 ? ? Los resultados están aquí
?   ??? {guid}/
?   ?   ??? coverage.cobertura.xml
?   ??? html_filtered/
?   ?   ??? index.html          ? ? Reporte HTML filtrado
?   ??? summary/
?       ??? Summary.txt         ? ? Resumen de texto
??? Application/
?   ??? Services/
?       ??? UserServiceTests.cs
?       ??? OwnerServiceTests.cs
?       ??? PropertyServiceTests.cs
??? Million.Api.Tests.csproj
```

### ? **INCORRECTO - Lo que se evitó:**
```
million_api/                    ? ? NO poner resultados aquí
??? TestResults/                ? ? Contamina el proyecto principal
??? Controllers/
??? Services/
??? million_api.csproj
```

## ?? **Razones de esta Organización**

### **1. Separación de Responsabilidades**
- Los tests y sus resultados pertenecen al proyecto de tests
- El proyecto principal solo contiene código de producción

### **2. Control de Versiones (.gitignore)**
- Más fácil excluir: `Million.Api.Tests/TestResults/`
- Evita contaminar el repositorio con archivos temporales

### **3. CI/CD y Automatización**
- Los pipelines esperan encontrar resultados en el proyecto de tests
- Herramientas como SonarQube, Azure DevOps, etc. buscan en esta ubicación

### **4. Limpieza y Mantenimiento**
- `dotnet clean` limpia automáticamente los resultados
- No hay archivos temporales mezclados con código fuente

## ?? **Comandos de Uso**

### **Ejecutar tests con cobertura:**
```bash
dotnet test --collect:"XPlat Code Coverage" --results-directory:Million.Api.Tests/TestResults
```

### **Generar reporte filtrado:**
```bash
.\run-coverage-filtered.ps1
```

### **Solo generar reporte HTML:**
```bash
reportgenerator -reports:"Million.Api.Tests/TestResults/*/coverage.cobertura.xml" -targetdir:"Million.Api.Tests/TestResults/html_filtered" -reporttypes:Html -classfilters:"-Controllers.*;-Million.Api.Infrastructure.*;-Program;-*Repository;-*TokenService;-*Settings;-*Configuration*;-*DependencyInjection*;-*PasswordHasher;-*Context;-Million.Api.Application.Mappings.*;-Million.Api.Application.Validations.*"
```

## ?? **Métricas Actuales**

- **Tests**: 26/26 ?
- **Cobertura Filtrada**: ~44.5%
- **Servicios Principales**:
  - PropertyService: 100%
  - OwnerService: 97.8%
  - UserService: 37.9%

## ?? **Archivos de Configuración**

- `Million.Api.Tests.csproj`: Configuración de coverlet
- `.gitignore`: Exclusión de TestResults
- `run-coverage-filtered.ps1`: Script automatizado
- `coverlet.runsettings`: ?? No funciona (usar ReportGenerator en su lugar)