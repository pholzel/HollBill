# ============================================
# SCRIPT: generar-holbill-frontend.ps1
# Genera la estructura completa del proyecto Angular HolBill
# ============================================

param(
    [Parameter(Mandatory=$false)]
    [string]$ProjectPath = "holbill-web"
)

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "  GENERADOR DE PROYECTO HOLBILL WEB  " -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Verificar que Angular CLI está instalado
$ngVersion = ng version 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Angular CLI no está instalado." -ForegroundColor Red
    Write-Host "Instálalo con: npm install -g @angular/cli@18" -ForegroundColor Yellow
    exit 1
}

Write-Host "✓ Angular CLI detectado" -ForegroundColor Green
Write-Host ""

# Crear proyecto Angular
Write-Host "📦 Creando proyecto Angular..." -ForegroundColor Cyan
if (Test-Path $ProjectPath) {
    $response = Read-Host "La carpeta '$ProjectPath' ya existe. ¿Desea eliminarla y continuar? (S/N)"
    if ($response -eq 'S' -or $response -eq 's') {
        Remove-Item -Path $ProjectPath -Recurse -Force
        Write-Host "✓ Carpeta eliminada" -ForegroundColor Green
    } else {
        Write-Host "Operación cancelada" -ForegroundColor Yellow
        exit 0
    }
}

# Crear proyecto con configuración standalone
ng new $ProjectPath `
    --routing=true `
    --style=scss `
    --skip-git=false `
    --package-manager=npm `
    --standalone=true `
    --strict=true

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Error creando el proyecto Angular" -ForegroundColor Red
    exit 1
}

Write-Host "✓ Proyecto Angular creado" -ForegroundColor Green
Write-Host ""

# Cambiar al directorio del proyecto
Set-Location $ProjectPath

# Instalar Angular Material
Write-Host "📦 Instalando Angular Material..." -ForegroundColor Cyan
ng add @angular/material --skip-confirmation --theme=indigo-pink --typography=true --animations=true

# Instalar dependencias adicionales
Write-Host "📦 Instalando dependencias adicionales..." -ForegroundColor Cyan
npm install @ngx-translate/core@15 @ngx-translate/http-loader@8 --save

Write-Host "✓ Dependencias instaladas" -ForegroundColor Green
Write-Host ""

# Crear estructura de carpetas
Write-Host "📁 Creando estructura de carpetas..." -ForegroundColor Cyan

$folders = @(
    "src/app/core/services",
    "src/app/core/guards",
    "src/app/core/interceptors",
    "src/app/core/models",
    "src/app/shared/components",
    "src/app/shared/directives",
    "src/app/shared/pipes",
    "src/app/layout/main-layout",
    "src/app/layout/sidebar",
    "src/app/layout/header",
    "src/app/features/auth/components/login",
    "src/app/features/auth/components/register",
    "src/app/features/auth/components/forgot-password",
    "src/app/features/auth/services",
    "src/app/features/dashboard/components",
    "src/app/features/clientes/components/cliente-list",
    "src/app/features/clientes/components/cliente-form",
    "src/app/features/clientes/components/cliente-detail",
    "src/app/features/clientes/services",
    "src/app/features/clientes/models",
    "src/app/features/productos/components/producto-list",
    "src/app/features/productos/components/producto-form",
    "src/app/features/productos/services",
    "src/app/features/productos/models",
    "src/app/features/comprobantes/components/comprobante-list",
    "src/app/features/comprobantes/components/comprobante-new",
    "src/app/features/comprobantes/components/comprobante-detail",
    "src/app/features/comprobantes/services",
    "src/app/features/comprobantes/models",
    "src/app/features/reportes/components",
    "src/app/features/reportes/services",
    "src/app/features/configuracion/components/perfil",
    "src/app/features/configuracion/components/datos-fiscales",
    "src/app/features/configuracion/components/puntos-venta",
    "src/app/features/configuracion/services",
    "src/assets/i18n",
    "src/assets/images"
)

foreach ($folder in $folders) {
    New-Item -ItemType Directory -Path $folder -Force | Out-Null
}

Write-Host "✓ Estructura de carpetas creada" -ForegroundColor Green
Write-Host ""

# Ejecutar scripts de generación de archivos
Write-Host "📝 Generando archivos del proyecto..." -ForegroundColor Cyan
Write-Host ""

# Importar y ejecutar scripts auxiliares
. "$PSScriptRoot\scripts\generar-core.ps1"
. "$PSScriptRoot\scripts\generar-shared.ps1"
. "$PSScriptRoot\scripts\generar-layout.ps1"
. "$PSScriptRoot\scripts\generar-features.ps1"
. "$PSScriptRoot\scripts\generar-config.ps1"

Write-Host ""
Write-Host "=====================================" -ForegroundColor Green
Write-Host "  ✓ PROYECTO GENERADO EXITOSAMENTE  " -ForegroundColor Green
Write-Host "=====================================" -ForegroundColor Green
Write-Host ""
Write-Host "📂 Ubicación: $ProjectPath" -ForegroundColor Cyan
Write-Host ""
Write-Host "Próximos pasos:" -ForegroundColor Yellow
Write-Host "  1. cd $ProjectPath" -ForegroundColor White
Write-Host "  2. npm install (si es necesario)" -ForegroundColor White
Write-Host "  3. ng serve" -ForegroundColor White
Write-Host "  4. Abrir http://localhost:4200" -ForegroundColor White
Write-Host ""
