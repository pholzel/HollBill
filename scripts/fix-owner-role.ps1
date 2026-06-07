# ============================================
# Script PowerShell para corregir el rol de usuario a OWNER
# ============================================

Write-Host "=== Corrigiendo rol de usuario a OWNER ===" -ForegroundColor Cyan

# Configuración de conexión
$env:PGPASSWORD = "holbill_pass123"
$DB_HOST = "localhost"
$DB_PORT = "5432"
$DB_NAME = "holbill"
$DB_USER = "holbill_user"

# Ruta al script SQL
$scriptPath = Join-Path $PSScriptRoot "fix-owner-role.sql"

Write-Host "`nEjecutando script SQL..." -ForegroundColor Yellow

# Ejecutar con docker exec si PostgreSQL está en contenedor
docker exec -i holbill-postgres psql -U $DB_USER -d $DB_NAME -f /tmp/fix-owner-role.sql 2>&1

# Alternativa: Si tienes psql instalado localmente
# psql -h $DB_HOST -p $DB_PORT -U $DB_USER -d $DB_NAME -f $scriptPath

Write-Host "`n✓ Script ejecutado. Verifica los resultados arriba." -ForegroundColor Green
Write-Host "IMPORTANTE: Debes cerrar sesión y volver a iniciar sesión para que el cambio de rol surta efecto." -ForegroundColor Yellow

# Limpiar variable de entorno
Remove-Item Env:\PGPASSWORD
