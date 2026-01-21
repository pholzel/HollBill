# ============================================
# Script: Generar JWT Secret seguro
# Proyecto: HolBill
# ============================================

param(
    [int]$Length = 64
)

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "Generador de JWT Secret" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Generar JWT Secret aleatorio
$bytes = New-Object byte[] $Length
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$jwtSecret = [Convert]::ToBase64String($bytes)

Write-Host "JWT Secret generado ($Length bytes):" -ForegroundColor Green
Write-Host ""
Write-Host $jwtSecret -ForegroundColor Yellow
Write-Host ""
Write-Host "Longitud: $($jwtSecret.Length) caracteres" -ForegroundColor Gray
Write-Host ""

# Copiar al portapapeles si está disponible
try {
    Set-Clipboard -Value $jwtSecret
    Write-Host "✓ Copiado al portapapeles" -ForegroundColor Green
} catch {
    Write-Host "! No se pudo copiar al portapapeles" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "Instrucciones:" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "1. Abre: src/HolBill.Api/appsettings.json" -ForegroundColor White
Write-Host ""
Write-Host "2. Busca la sección 'Jwt':" -ForegroundColor White
Write-Host '   "Jwt": {' -ForegroundColor Gray
Write-Host '     "Secret": "YOUR_SECRET_KEY_HERE..."' -ForegroundColor Gray
Write-Host '   }' -ForegroundColor Gray
Write-Host ""
Write-Host "3. Reemplaza 'YOUR_SECRET_KEY_HERE...' con el secret generado" -ForegroundColor White
Write-Host ""
Write-Host "4. Guarda el archivo" -ForegroundColor White
Write-Host ""
Write-Host "IMPORTANTE:" -ForegroundColor Red
Write-Host "- NO compartas este secret" -ForegroundColor Red
Write-Host "- NO lo subas a Git" -ForegroundColor Red
Write-Host "- Usa appsettings.Development.json para desarrollo" -ForegroundColor Red
Write-Host ""

# Mostrar ejemplo de appsettings.json
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "Ejemplo de configuración:" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""
Write-Host @"
{
  "Jwt": {
    "Secret": "$jwtSecret",
    "Issuer": "HolBill",
    "Audience": "HolBillApp",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
"@ -ForegroundColor Gray
Write-Host ""

<#
.SYNOPSIS
    Genera un JWT Secret seguro para HolBill

.DESCRIPTION
    Este script genera un JWT Secret aleatorio y seguro usando
    criptografía fuerte (.NET RandomNumberGenerator).

.PARAMETER Length
    Longitud en bytes del secret (default: 64)
    El secret resultante en Base64 será aproximadamente Length * 1.33 caracteres

.EXAMPLE
    .\generate-jwt-secret.ps1
    Genera un secret de 64 bytes (~85 caracteres)

.EXAMPLE
    .\generate-jwt-secret.ps1 -Length 32
    Genera un secret de 32 bytes (~43 caracteres)
#>
