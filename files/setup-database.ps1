# ============================================
# Script: Setup de Base de Datos PostgreSQL
# Proyecto: HolBill
# Fecha: 2026-01-10
# ============================================

param(
    [string]$DbPassword = "holbill_dev_password",
    [string]$DbUser = "holbill_user",
    [string]$DbName = "holbill",
    [string]$PostgresAdmin = "postgres"
)

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "HolBill - Setup de Base de Datos" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Verificar que PostgreSQL está instalado
try {
    $pgVersion = psql --version
    Write-Host "✓ PostgreSQL detectado: $pgVersion" -ForegroundColor Green
} catch {
    Write-Host "✗ Error: PostgreSQL no está instalado o no está en el PATH" -ForegroundColor Red
    Write-Host "  Descarga PostgreSQL desde: https://www.postgresql.org/download/windows/" -ForegroundColor Yellow
    exit 1
}

Write-Host ""
Write-Host "Configuración:" -ForegroundColor Yellow
Write-Host "  Base de datos: $DbName" -ForegroundColor White
Write-Host "  Usuario: $DbUser" -ForegroundColor White
Write-Host "  Password: ********" -ForegroundColor White
Write-Host ""

# Crear archivo SQL temporal
$sqlFile = [System.IO.Path]::GetTempFileName() + ".sql"

$sqlScript = @"
-- Verificar si el usuario existe
DO `$`$
BEGIN
    IF NOT EXISTS (SELECT FROM pg_catalog.pg_user WHERE usename = '$DbUser') THEN
        CREATE USER $DbUser WITH PASSWORD '$DbPassword';
        RAISE NOTICE 'Usuario $DbUser creado';
    ELSE
        RAISE NOTICE 'Usuario $DbUser ya existe';
    END IF;
END
`$`$;

-- Verificar si la base de datos existe
SELECT 'CREATE DATABASE $DbName OWNER $DbUser'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = '$DbName')\gexec

-- Conectarse a la base de datos
\c $DbName

-- Dar privilegios
GRANT ALL PRIVILEGES ON DATABASE $DbName TO $DbUser;
GRANT ALL ON SCHEMA public TO $DbUser;
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO $DbUser;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO $DbUser;

-- Verificación
SELECT 'Base de datos configurada correctamente' AS status;
"@

Set-Content -Path $sqlFile -Value $sqlScript -Encoding UTF8

Write-Host "Ejecutando script de configuración..." -ForegroundColor Yellow
Write-Host "Ingresa la contraseña del usuario 'postgres' cuando se solicite." -ForegroundColor Yellow
Write-Host ""

try {
    # Ejecutar el script SQL
    psql -U $PostgresAdmin -f $sqlFile
    
    Write-Host ""
    Write-Host "✓ Base de datos configurada exitosamente!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Cadena de conexión:" -ForegroundColor Yellow
    Write-Host "Host=localhost;Port=5432;Database=$DbName;Username=$DbUser;Password=$DbPassword" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Actualiza esta cadena en appsettings.json" -ForegroundColor Yellow
    
} catch {
    Write-Host ""
    Write-Host "✗ Error al ejecutar el script SQL" -ForegroundColor Red
    Write-Host "Detalles: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
} finally {
    # Limpiar archivo temporal
    if (Test-Path $sqlFile) {
        Remove-Item $sqlFile -Force
    }
}

Write-Host ""
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "Próximos pasos:" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "1. Actualiza appsettings.json con la cadena de conexión" -ForegroundColor White
Write-Host "2. Ejecuta: dotnet ef migrations add InitialCreate" -ForegroundColor White
Write-Host "3. Ejecuta: dotnet ef database update" -ForegroundColor White
Write-Host "4. Ejecuta: dotnet run" -ForegroundColor White
Write-Host ""
