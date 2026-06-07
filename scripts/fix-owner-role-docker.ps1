# ============================================
# Script para corregir el rol de usuario a OWNER usando Docker
# ============================================

Write-Host "=== Corrigiendo rol de usuario a OWNER ===" -ForegroundColor Cyan

$EMAIL = "pholz@holsoft.com.ar"

Write-Host "`n1. Consultando usuario actual..." -ForegroundColor Yellow

# Ver usuario actual
docker exec holbill-postgres psql -U holbill_user -d holbill -c "SELECT `"Email`", `"Rol`", CASE `"Rol`" WHEN 0 THEN 'OWNER' WHEN 1 THEN 'ADMIN' WHEN 2 THEN 'USER' WHEN 3 THEN 'READONLY' END as `"RolNombre`" FROM `"Users`" WHERE `"Email`" = '$EMAIL';"

Write-Host "`n2. Actualizando rol a OWNER..." -ForegroundColor Yellow

# Actualizar a OWNER (0)
docker exec holbill-postgres psql -U holbill_user -d holbill -c "UPDATE `"Users`" SET `"Rol`" = 0 WHERE `"Email`" = '$EMAIL';"

Write-Host "`n3. Verificando cambio..." -ForegroundColor Yellow

# Verificar
docker exec holbill-postgres psql -U holbill_user -d holbill -c "SELECT `"Email`", `"Rol`", CASE `"Rol`" WHEN 0 THEN 'OWNER' WHEN 1 THEN 'ADMIN' WHEN 2 THEN 'USER' WHEN 3 THEN 'READONLY' END as `"RolNombre`" FROM `"Users`" WHERE `"Email`" = '$EMAIL';"

Write-Host "`n✓ Cambio completado." -ForegroundColor Green
Write-Host "IMPORTANTE: Debes cerrar sesión en la aplicación web y volver a iniciar sesión para que el nuevo rol surta efecto." -ForegroundColor Yellow
Write-Host "El nuevo token JWT tendrá el rol OWNER." -ForegroundColor Yellow
