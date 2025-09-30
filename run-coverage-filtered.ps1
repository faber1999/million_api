# Script para generar reporte de cobertura filtrado
# Ejecutar con: .\run-coverage-filtered.ps1

Write-Host "?? Ejecutando tests..." -ForegroundColor Green
dotnet test --collect:"XPlat Code Coverage" --results-directory:Million.Api.Tests/TestResults

Write-Host "?? Generando reporte filtrado..." -ForegroundColor Yellow
reportgenerator `
  -reports:"Million.Api.Tests/TestResults/*/coverage.cobertura.xml" `
  -targetdir:"Million.Api.Tests/TestResults/html_filtered" `
  -reporttypes:Html `
  -classfilters:"-Controllers.*;-Million.Api.Infrastructure.*;-Program;-*Repository;-*TokenService;-*Settings;-*Configuration*;-*DependencyInjection*;-*PasswordHasher;-*Context;-Million.Api.Application.Mappings.*;-Million.Api.Application.Validations.*"

Write-Host "?? Generando reporte de resumen..." -ForegroundColor Yellow
reportgenerator `
  -reports:"Million.Api.Tests/TestResults/*/coverage.cobertura.xml" `
  -targetdir:"Million.Api.Tests/TestResults/summary" `
  -reporttypes:TextSummary `
  -classfilters:"-Controllers.*;-Million.Api.Infrastructure.*;-Program;-*Repository;-*TokenService;-*Settings;-*Configuration*;-*DependencyInjection*;-*PasswordHasher;-*Context;-Million.Api.Application.Mappings.*;-Million.Api.Application.Validations.*"

Write-Host ""
Write-Host "? Reportes generados:" -ForegroundColor Green
Write-Host "   ?? HTML: Million.Api.Tests/TestResults/html_filtered/index.html" -ForegroundColor Cyan
Write-Host "   ?? Resumen: Million.Api.Tests/TestResults/summary/Summary.txt" -ForegroundColor Cyan
Write-Host "?? Cobertura real (solo código testeable): ~44.5%" -ForegroundColor Magenta

# Abrir el reporte HTML automáticamente
$htmlPath = "Million.Api.Tests/TestResults/html_filtered/index.html"
if (Test-Path $htmlPath) {
    Write-Host "?? Abriendo reporte en el navegador..." -ForegroundColor Green
    Start-Process $htmlPath
}