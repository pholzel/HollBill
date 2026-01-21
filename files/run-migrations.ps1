# ============================================
# Script: Ejecutar Migraciones de EF Core
# Proyecto: HolBill
# Fecha: 2026-01-10
# ============================================

param(
    [string]$MigrationName = "InitialCreate",
    [switch]$OnlyUpdate,
    [switch]$RemoveLast,
    [switch]$GenerateScript
)

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "HolBill - Gestión de Migraciones" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Verificar que estamos en el directorio correcto
if (-not (Test-Path "src\HolBill.Api\HolBill.Api.csproj")) {
    Write-Host "✗ Error: Ejecuta este script desde el directorio raíz del proyecto" -ForegroundColor Red
    Write-Host "  Directorio actual: $(Get-Location)" -ForegroundColor Yellow
    exit 1
}

# Navegar al directorio de la API
Set-Location "src\HolBill.Api"

# Parámetros comunes de EF Core
$efParams = @(
    "--project", "..\HolBill.Infrastructure"
    "--startup-project", "."
    "--context", "HolBillDbContext"
)

try {
    if ($RemoveLast) {
        # Eliminar la última migración
        Write-Host "Eliminando la última migración..." -ForegroundColor Yellow
        Write-Host ""
        
        dotnet ef migrations remove @efParams
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host ""
            Write-Host "✓ Migración eliminada exitosamente" -ForegroundColor Green
        } else {
            Write-Host ""
            Write-Host "✗ Error al eliminar la migración" -ForegroundColor Red
            exit 1
        }
    }
    elseif ($GenerateScript) {
        # Generar script SQL
        Write-Host "Generando script SQL..." -ForegroundColor Yellow
        Write-Host ""
        
        $scriptPath = "..\..\migration-script.sql"
        dotnet ef migrations script @efParams --output $scriptPath
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host ""
            Write-Host "✓ Script SQL generado: $scriptPath" -ForegroundColor Green
        } else {
            Write-Host ""
            Write-Host "✗ Error al generar el script" -ForegroundColor Red
            exit 1
        }
    }
    elseif ($OnlyUpdate) {
        # Solo aplicar migraciones existentes
        Write-Host "Aplicando migraciones a la base de datos..." -ForegroundColor Yellow
        Write-Host ""
        
        dotnet ef database update @efParams --verbose
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host ""
            Write-Host "✓ Base de datos actualizada exitosamente" -ForegroundColor Green
        } else {
            Write-Host ""
            Write-Host "✗ Error al actualizar la base de datos" -ForegroundColor Red
            exit 1
        }
    }
    else {
        # Crear nueva migración y aplicar
        Write-Host "Creando migración: $MigrationName" -ForegroundColor Yellow
        Write-Host ""
        
        dotnet ef migrations add $MigrationName @efParams --output-dir "Data\Migrations"
        
        if ($LASTEXITCODE -ne 0) {
            Write-Host ""
            Write-Host "✗ Error al crear la migración" -ForegroundColor Red
            exit 1
        }
        
        Write-Host ""
        Write-Host "✓ Migración creada exitosamente" -ForegroundColor Green
        Write-Host ""
        Write-Host "Aplicando migración a la base de datos..." -ForegroundColor Yellow
        Write-Host ""
        
        dotnet ef database update @efParams --verbose
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host ""
            Write-Host "✓ Base de datos actualizada exitosamente" -ForegroundColor Green
        } else {
            Write-Host ""
            Write-Host "✗ Error al actualizar la base de datos" -ForegroundColor Red
            exit 1
        }
    }
    
    # Listar migraciones
    Write-Host ""
    Write-Host "Migraciones en el proyecto:" -ForegroundColor Yellow
    dotnet ef migrations list @efParams
    
    Write-Host ""
    Write-Host "=====================================" -ForegroundColor Cyan
    Write-Host "✓ Operación completada" -ForegroundColor Green
    Write-Host "=====================================" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Próximos pasos:" -ForegroundColor Yellow
    Write-Host "1. Verifica las tablas en PostgreSQL" -ForegroundColor White
    Write-Host "2. Ejecuta la API: dotnet run" -ForegroundColor White
    Write-Host "3. Prueba con Swagger: https://localhost:7001/swagger" -ForegroundColor White
    Write-Host ""
}
catch {
    Write-Host ""
    Write-Host "✗ Error durante la ejecución" -ForegroundColor Red
    Write-Host "Detalles: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
finally {
    # Volver al directorio raíz
    Set-Location "..\..\"
}

<#
.SYNOPSIS
    Script para gestionar migraciones de Entity Framework Core en HolBill

.DESCRIPTION
    Este script facilita la creación y aplicación de migraciones de EF Core.
    Debe ejecutarse desde el directorio raíz del proyecto.

.PARAMETER MigrationName
    Nombre de la migración a crear (default: "InitialCreate")

.PARAMETER OnlyUpdate
    Solo aplica las migraciones existentes sin crear una nueva

.PARAMETER RemoveLast
    Elimina la última migración (solo si no se aplicó a la BD)

.PARAMETER GenerateScript
    Genera un script SQL con todas las migraciones

.EXAMPLE
    .\run-migrations.ps1
    Crea la migración "InitialCreate" y la aplica

.EXAMPLE
    .\run-migrations.ps1 -MigrationName "AddDescuentosCantidad"
    Crea una nueva migración con nombre personalizado

.EXAMPLE
    .\run-migrations.ps1 -OnlyUpdate
    Solo aplica migraciones existentes

.EXAMPLE
    .\run-migrations.ps1 -RemoveLast
    Elimina la última migración creada

.EXAMPLE
    .\run-migrations.ps1 -GenerateScript
    Genera migration-script.sql con todas las migraciones
#>
