# ============================================
# Script: Verificación de Prerrequisitos
# Proyecto: HolBill
# Fecha: 2026-01-10
# ============================================

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "HolBill - Verificación de Sistema" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

$allGood = $true

# Verificar .NET SDK
Write-Host "Verificando .NET SDK..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    if ($dotnetVersion -match "^8\.") {
        Write-Host "✓ .NET SDK $dotnetVersion instalado" -ForegroundColor Green
    } else {
        Write-Host "✗ .NET SDK 8.x requerido. Versión actual: $dotnetVersion" -ForegroundColor Red
        $allGood = $false
    }
} catch {
    Write-Host "✗ .NET SDK no encontrado" -ForegroundColor Red
    Write-Host "  Descarga desde: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
    $allGood = $false
}

Write-Host ""

# Verificar PostgreSQL
Write-Host "Verificando PostgreSQL..." -ForegroundColor Yellow
try {
    $pgVersion = psql --version
    Write-Host "✓ PostgreSQL instalado: $pgVersion" -ForegroundColor Green
    
    # Verificar si PostgreSQL está ejecutándose
    $pgService = Get-Service -Name "postgresql*" -ErrorAction SilentlyContinue
    if ($pgService -and $pgService.Status -eq "Running") {
        Write-Host "✓ Servicio PostgreSQL en ejecución" -ForegroundColor Green
    } else {
        Write-Host "⚠ Servicio PostgreSQL no está ejecutándose" -ForegroundColor Yellow
        Write-Host "  Inicia el servicio con: Start-Service postgresql-x64-XX" -ForegroundColor Yellow
    }
} catch {
    Write-Host "✗ PostgreSQL no encontrado" -ForegroundColor Red
    Write-Host "  Descarga desde: https://www.postgresql.org/download/windows/" -ForegroundColor Yellow
    $allGood = $false
}

Write-Host ""

# Verificar EF Core Tools
Write-Host "Verificando EF Core Tools..." -ForegroundColor Yellow
try {
    $efVersion = dotnet ef --version
    if ($efVersion -match "^8\.") {
        Write-Host "✓ Entity Framework Core Tools $efVersion instalado" -ForegroundColor Green
    } else {
        Write-Host "⚠ EF Core Tools versión $efVersion (se recomienda 8.x)" -ForegroundColor Yellow
        Write-Host "  Actualiza con: dotnet tool update --global dotnet-ef" -ForegroundColor Yellow
    }
} catch {
    Write-Host "✗ EF Core Tools no instalado" -ForegroundColor Red
    Write-Host "  Instala con: dotnet tool install --global dotnet-ef" -ForegroundColor Yellow
    $allGood = $false
}

Write-Host ""

# Verificar estructura del proyecto
Write-Host "Verificando estructura del proyecto..." -ForegroundColor Yellow
$expectedPaths = @(
    "src\HolBill.Api\HolBill.Api.csproj",
    "src\HolBill.Infrastructure\HolBill.Infrastructure.csproj",
    "src\HolBill.Application\HolBill.Application.csproj",
    "src\HolBill.Domain\HolBill.Domain.csproj"
)

foreach ($path in $expectedPaths) {
    if (Test-Path $path) {
        Write-Host "✓ $path" -ForegroundColor Green
    } else {
        Write-Host "✗ No se encontró: $path" -ForegroundColor Red
        $allGood = $false
    }
}

Write-Host ""

# Verificar appsettings.json
Write-Host "Verificando configuración..." -ForegroundColor Yellow
$appsettingsPath = "src\HolBill.Api\appsettings.json"
if (Test-Path $appsettingsPath) {
    $appsettings = Get-Content $appsettingsPath -Raw | ConvertFrom-Json
    
    # Verificar ConnectionString
    if ($appsettings.ConnectionStrings.DefaultConnection -match "YOUR_PASSWORD_HERE") {
        Write-Host "⚠ La cadena de conexión aún tiene 'YOUR_PASSWORD_HERE'" -ForegroundColor Yellow
        Write-Host "  Actualiza la contraseña en appsettings.json" -ForegroundColor Yellow
    } else {
        Write-Host "✓ Cadena de conexión configurada" -ForegroundColor Green
    }
    
    # Verificar JWT Secret
    if ($appsettings.Jwt.Secret -match "YOUR_SECRET_KEY_HERE") {
        Write-Host "⚠ JWT Secret aún tiene valor por defecto" -ForegroundColor Yellow
        Write-Host "  Genera una clave segura de 32+ caracteres" -ForegroundColor Yellow
    } else {
        Write-Host "✓ JWT Secret configurado" -ForegroundColor Green
    }
} else {
    Write-Host "✗ No se encontró appsettings.json" -ForegroundColor Red
    $allGood = $false
}

Write-Host ""
Write-Host "=====================================" -ForegroundColor Cyan

if ($allGood) {
    Write-Host "✓ Sistema listo para ejecutar migraciones" -ForegroundColor Green
    Write-Host ""
    Write-Host "Próximos pasos:" -ForegroundColor Yellow
    Write-Host "1. Ejecuta: .\setup-database.ps1" -ForegroundColor White
    Write-Host "2. Ejecuta: .\run-migrations.ps1" -ForegroundColor White
    Write-Host "3. Ejecuta: cd src\HolBill.Api && dotnet run" -ForegroundColor White
} else {
    Write-Host "✗ Hay problemas que deben resolverse" -ForegroundColor Red
    Write-Host "  Revisa los mensajes de error anteriores" -ForegroundColor Yellow
}

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""
