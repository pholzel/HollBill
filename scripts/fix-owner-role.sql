-- ============================================
-- Script para corregir el rol del primer usuario de un tenant a OWNER
-- Ejecutar en PostgreSQL: psql -U holbill_user -d holbill -f fix-owner-role.sql
-- ============================================

-- Ver usuarios actuales y sus roles
SELECT
    u."Id",
    u."Email",
    u."Nombre",
    u."Rol",
    u."CreatedAt",
    t."RazonSocial"
FROM "Users" u
INNER JOIN "Tenants" t ON u."TenantId" = t."Id"
ORDER BY u."CreatedAt";

-- Actualizar el rol del usuario específico a OWNER (0)
-- Reemplaza 'pholz@holsoft.com.ar' con tu email si es diferente
UPDATE "Users"
SET "Rol" = 0  -- 0 = OWNER, 1 = ADMIN, 2 = USER, 3 = READONLY
WHERE "Email" = 'pholz@holsoft.com.ar';

-- Verificar el cambio
SELECT
    "Email",
    "Rol",
    CASE "Rol"
        WHEN 0 THEN 'OWNER'
        WHEN 1 THEN 'ADMIN'
        WHEN 2 THEN 'USER'
        WHEN 3 THEN 'READONLY'
    END as "RolNombre"
FROM "Users"
WHERE "Email" = 'pholz@holsoft.com.ar';
