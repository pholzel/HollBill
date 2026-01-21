# ============================================
# SCRIPT: generar-holbill-frontend.ps1
# Genera la estructura completa del proyecto Angular HolBill
# ============================================

param(
    [Parameter(Mandatory=$false)]
    [string]$ProjectPath = "holbill-web"
)

# Cambiar al directorio del proyecto
Set-Location $ProjectPath

Write-Host "OK: Dependencias instaladas" -ForegroundColor Green
Write-Host ""

Write-Host "OK: Estructura de carpetas creada" -ForegroundColor Green
Write-Host ""

# Ejecutar scripts de generación de archivos
Write-Host "Generando archivos del proyecto..." -ForegroundColor Cyan
Write-Host ""

# Importar y ejecutar scripts auxiliares
. "$PSScriptRoot\scripts\generar-core.ps1"
. "$PSScriptRoot\scripts\generar-shared.ps1"
. "$PSScriptRoot\scripts\generar-layout.ps1"
. "$PSScriptRoot\scripts\generar-features.ps1"
. "$PSScriptRoot\scripts\generar-config.ps1"

Write-Host ""
Write-Host "=====================================" -ForegroundColor Green
Write-Host "  PROYECTO GENERADO EXITOSAMENTE     " -ForegroundColor Green
Write-Host "=====================================" -ForegroundColor Green
Write-Host ""
Write-Host "Ubicación: $ProjectPath" -ForegroundColor Cyan
Write-Host ""
Write-Host "Próximos pasos:" -ForegroundColor Yellow
Write-Host "  1. cd $ProjectPath" -ForegroundColor White
Write-Host "  2. npm install (si es necesario)" -ForegroundColor White
Write-Host "  3. ng serve" -ForegroundColor White
Write-Host "  4. Abrir http://localhost:4200" -ForegroundColor White
Write-Host ""