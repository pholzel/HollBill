-- ============================================
-- HolBill - Script de Datos Semilla (Seed Data)
-- Fecha: 2026-01-10
-- ============================================
-- IMPORTANTE: Ejecutar después de las migraciones
-- ============================================

-- Habilitar extensiones necesarias
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- ============================================
-- 1. MONEDAS
-- ============================================

-- Verificar si ya existen monedas
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM "Monedas" LIMIT 1) THEN
        
        RAISE NOTICE 'Insertando monedas...';
        
        -- Peso Argentino (Moneda por defecto)
        INSERT INTO "Monedas" ("Id", "Codigo", "Nombre", "Simbolo", "CodigoArca", "DecimalesStr", "IsDefault", "IsActive", "CreatedAt")
        VALUES (
            uuid_generate_v4(),
            'ARS',
            'Peso Argentino',
            '$',
            'PES',
            2,
            true,
            true,
            NOW()
        );
        
        -- Dólar Estadounidense
        INSERT INTO "Monedas" ("Id", "Codigo", "Nombre", "Simbolo", "CodigoArca", "DecimalesStr", "IsDefault", "IsActive", "CreatedAt")
        VALUES (
            uuid_generate_v4(),
            'USD',
            'Dólar Estadounidense',
            'US$',
            'DOL',
            2,
            false,
            true,
            NOW()
        );
        
        -- Euro
        INSERT INTO "Monedas" ("Id", "Codigo", "Nombre", "Simbolo", "CodigoArca", "DecimalesStr", "IsDefault", "IsActive", "CreatedAt")
        VALUES (
            uuid_generate_v4(),
            'EUR',
            'Euro',
            '€',
            '060',
            2,
            false,
            true,
            NOW()
        );
        
        -- Real Brasileño
        INSERT INTO "Monedas" ("Id", "Codigo", "Nombre", "Simbolo", "CodigoArca", "DecimalesStr", "IsDefault", "IsActive", "CreatedAt")
        VALUES (
            uuid_generate_v4(),
            'BRL',
            'Real Brasileño',
            'R$',
            '012',
            2,
            false,
            true,
            NOW()
        );
        
        RAISE NOTICE '✓ 4 monedas insertadas';
    ELSE
        RAISE NOTICE 'Las monedas ya están cargadas, saltando...';
    END IF;
END $$;

-- ============================================
-- 2. PLANES (PlanLimits)
-- ============================================

-- Verificar si ya existen planes
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM "PlanLimits" LIMIT 1) THEN
        
        RAISE NOTICE 'Insertando planes...';
        
        -- Plan Gratuito
        INSERT INTO "PlanLimits" (
            "Id", "Nombre", "Codigo", "MaxClientes", "MaxProductos", "MaxFacturasMes",
            "MaxPuntosVenta", "MaxUsuarios", "PermiteDescuentos", "PermiteRemitos",
            "PermiteImportacion", "Precio", "IsActive", "CreatedAt"
        )
        VALUES (
            uuid_generate_v4(),
            'Gratuito',
            'FREE',
            50,              -- MaxClientes
            100,             -- MaxProductos
            20,              -- MaxFacturasMes
            1,               -- MaxPuntosVenta
            1,               -- MaxUsuarios
            false,           -- PermiteDescuentos
            true,            -- PermiteRemitos
            false,           -- PermiteImportacion
            0,               -- Precio
            true,            -- IsActive
            NOW()
        );
        
        -- Plan Profesional
        INSERT INTO "PlanLimits" (
            "Id", "Nombre", "Codigo", "MaxClientes", "MaxProductos", "MaxFacturasMes",
            "MaxPuntosVenta", "MaxUsuarios", "PermiteDescuentos", "PermiteRemitos",
            "PermiteImportacion", "Precio", "IsActive", "CreatedAt"
        )
        VALUES (
            uuid_generate_v4(),
            'Profesional',
            'PRO',
            500,             -- MaxClientes
            1000,            -- MaxProductos
            500,             -- MaxFacturasMes
            5,               -- MaxPuntosVenta
            3,               -- MaxUsuarios
            true,            -- PermiteDescuentos
            true,            -- PermiteRemitos
            true,            -- PermiteImportacion
            15000,           -- Precio (ARS)
            true,            -- IsActive
            NOW()
        );
        
        -- Plan Enterprise
        INSERT INTO "PlanLimits" (
            "Id", "Nombre", "Codigo", "MaxClientes", "MaxProductos", "MaxFacturasMes",
            "MaxPuntosVenta", "MaxUsuarios", "PermiteDescuentos", "PermiteRemitos",
            "PermiteImportacion", "Precio", "IsActive", "CreatedAt"
        )
        VALUES (
            uuid_generate_v4(),
            'Enterprise',
            'ENTERPRISE',
            999999,          -- MaxClientes (ilimitado)
            999999,          -- MaxProductos (ilimitado)
            999999,          -- MaxFacturasMes (ilimitado)
            50,              -- MaxPuntosVenta
            20,              -- MaxUsuarios
            true,            -- PermiteDescuentos
            true,            -- PermiteRemitos
            true,            -- PermiteImportacion
            50000,           -- Precio (ARS)
            true,            -- IsActive
            NOW()
        );
        
        RAISE NOTICE '✓ 3 planes insertados';
    ELSE
        RAISE NOTICE 'Los planes ya están cargados, saltando...';
    END IF;
END $$;

-- ============================================
-- 3. VERIFICACIÓN
-- ============================================

-- Mostrar resumen de datos insertados
SELECT 
    'MONEDAS' as tabla,
    COUNT(*) as total,
    STRING_AGG("Codigo", ', ') as codigos
FROM "Monedas"
UNION ALL
SELECT 
    'PLANES' as tabla,
    COUNT(*) as total,
    STRING_AGG("Codigo", ', ') as codigos
FROM "PlanLimits";

-- Verificar el plan gratuito (el más importante)
SELECT 
    "Id",
    "Nombre",
    "Codigo",
    "MaxClientes",
    "MaxProductos",
    "MaxFacturasMes"
FROM "PlanLimits"
WHERE "Codigo" = 'FREE';

-- ============================================
-- FIN DEL SCRIPT
-- ============================================

-- Mensaje final
DO $$
BEGIN
    RAISE NOTICE '';
    RAISE NOTICE '====================================';
    RAISE NOTICE '✓ Datos semilla cargados exitosamente';
    RAISE NOTICE '====================================';
    RAISE NOTICE '';
END $$;
