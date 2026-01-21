# ============================================
# GENERADOR DE PROYECTO ANGULAR - HOLBILL FRONTEND
# Versión: 1.0
# ============================================

Write-Host "╔════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║  GENERADOR HOLBILL FRONTEND (ANGULAR 18)  ║" -ForegroundColor Cyan  
Write-Host "╚════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

$projectName = "holbill-web"

# Verificar Angular CLI
Write-Host "→ Verificando Angular CLI..." -ForegroundColor Yellow
try {
    $null = ng version 2>&1
    Write-Host "  ✓ Angular CLI encontrado" -ForegroundColor Green
} catch {
    Write-Host "  ✗ Angular CLI no instalado" -ForegroundColor Red
    Write-Host ""
    Write-Host "Instalar con: npm install -g @angular/cli" -ForegroundColor Yellow
    exit 1
}

# Verificar si existe proyecto
if (Test-Path $projectName) {
    Write-Host ""
    Write-Host "⚠️  La carpeta '$projectName' ya existe" -ForegroundColor Yellow
    $response = Read-Host "¿Desea eliminarla? (s/n)"
    if ($response -ne "s" -and $response -ne "S") {
        Write-Host "Operación cancelada" -ForegroundColor Red
        exit 0
    }
    Remove-Item -Path $projectName -Recurse -Force
    Write-Host "✓ Carpeta eliminada" -ForegroundColor Green
}

Write-Host ""
Write-Host "→ Creando proyecto Angular..." -ForegroundColor Yellow
ng new $projectName --routing --style=scss --skip-git --standalone --ssr=false

if (-not $?) {
    Write-Host "✗ Error al crear proyecto" -ForegroundColor Red
    exit 1
}

Write-Host "✓ Proyecto creado" -ForegroundColor Green

cd $projectName

Write-Host ""
Write-Host "→ Instalando dependencias..." -ForegroundColor Yellow
npm install @angular/material @angular/cdk @ngx-translate/core @ngx-translate/http-loader

Write-Host "✓ Dependencias instaladas" -ForegroundColor Green

Write-Host ""
Write-Host "═══════════════════════════════════════════" -ForegroundColor Green
Write-Host " PROYECTO BASE CREADO EXITOSAMENTE" -ForegroundColor Green
Write-Host "═══════════════════════════════════════════" -ForegroundColor Green
Write-Host ""
Write-Host "📂 Ubicación: $projectName" -ForegroundColor Cyan
Write-Host ""
Write-Host "Próximos pasos:" -ForegroundColor Yellow
Write-Host "  1. Claude generará el código fuente completo" -ForegroundColor White
Write-Host "  2. Descargar y copiar archivos a src/app/" -ForegroundColor White
Write-Host "  3. cd $projectName" -ForegroundColor White
Write-Host "  4. ng serve" -ForegroundColor White
Write-Host ""

cd ..
