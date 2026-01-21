# ============================================
# Script: Ejecutar Seed de Datos
# Proyecto: HolBill
# Fecha: 2026-01-10
# ============================================

param(
    [switch]$UseSQL,
    [string]$DbPassword = "holbill_dev_password",
    [string]$DbUser = "holbill_user",
    [string]$DbName = "holbill"
)

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "HolBill - Seed de Datos" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

if ($UseSQL) {
    # ============================================
    # OPCIÓN 1: Ejecutar script SQL directamente
    # ============================================
    
    Write-Host "Método: Script SQL directo" -ForegroundColor Yellow
    Write-Host ""
    
    $scriptPath = Join-Path $PSScriptRoot "seed-data.sql"
    
    if (-not (Test-Path $scriptPath)) {
        Write-Host "✗ No se encontró el archivo seed-data.sql" -ForegroundColor Red
        Write-Host "  Ruta esperada: $scriptPath" -ForegroundColor Yellow
        exit 1
    }
    
    Write-Host "Ejecutando script SQL..." -ForegroundColor Yellow
    Write-Host "Ingresa la contraseña de PostgreSQL cuando se solicite" -ForegroundColor Yellow
    Write-Host ""
    
    try {
        psql -U $DbUser -d $DbName -f $scriptPath
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host ""
            Write-Host "✓ Datos semilla cargados exitosamente" -ForegroundColor Green
        } else {
            Write-Host ""
            Write-Host "✗ Error al ejecutar el script SQL" -ForegroundColor Red
            exit 1
        }
    } catch {
        Write-Host ""
        Write-Host "✗ Error al ejecutar psql" -ForegroundColor Red
        Write-Host "Detalles: $($_.Exception.Message)" -ForegroundColor Red
        exit 1
    }
}
else {
    # ============================================
    # OPCIÓN 2: Ejecutar mediante código C#
    # ============================================
    
    Write-Host "Método: Ejecutar desde la aplicación" -ForegroundColor Yellow
    Write-Host ""
    
    Write-Host "Este método requiere modificaciones en Program.cs" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Pasos:" -ForegroundColor White
    Write-Host "1. Agregar DataSeeder.cs a src/HolBill.Infrastructure/Data/Seed/" -ForegroundColor White
    Write-Host "2. Agregar DatabaseExtensions.cs a src/HolBill.Api/Extensions/" -ForegroundColor White
    Write-Host "3. Modificar Program.cs (ver instrucciones en SEED_DATA_GUIDE.md)" -ForegroundColor White
    Write-Host "4. Ejecutar: dotnet run" -ForegroundColor White
    Write-Host ""
    Write-Host "¿Quieres ejecutar el script SQL en su lugar? Ejecuta:" -ForegroundColor Yellow
    Write-Host "  .\seed-database.ps1 -UseSQL" -ForegroundColor Cyan
}

Write-Host ""
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "Verificación de datos" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Ejecuta estas consultas para verificar:" -ForegroundColor Yellow
Write-Host ""
Write-Host "psql -U $DbUser -d $DbName" -ForegroundColor Cyan
Write-Host ""
Write-Host "-- Ver monedas cargadas" -ForegroundColor Gray
Write-Host 'SELECT "Codigo", "Nombre", "Simbolo" FROM "Monedas";' -ForegroundColor Cyan
Write-Host ""
Write-Host "-- Ver planes cargados" -ForegroundColor Gray
Write-Host 'SELECT "Codigo", "Nombre", "MaxClientes", "MaxFacturasMes", "Precio" FROM "PlanLimits";' -ForegroundColor Cyan
Write-Host ""

<#
.SYNOPSIS
    Ejecuta el seed de datos en la base de datos de HolBill

.DESCRIPTION
    Este script permite cargar los datos iniciales (monedas y planes) en la base de datos
    de dos formas:
    1. Ejecutando un script SQL directamente (-UseSQL)
    2. Mediante código C# en la aplicación (por defecto)

.PARAMETER UseSQL
    Si se especifica, ejecuta el script SQL directamente en PostgreSQL

.PARAMETER DbPassword
    Contraseña de la base de datos (default: holbill_dev_password)

.PARAMETER DbUser
    Usuario de PostgreSQL (default: holbill_user)

.PARAMETER DbName
    Nombre de la base de datos (default: holbill)

.EXAMPLE
    .\seed-database.ps1 -UseSQL
    Ejecuta el script SQL directamente

.EXAMPLE
    .\seed-database.ps1
    Muestra instrucciones para ejecutar desde código C#
#>
