-- ============================================
-- SCRIPT SQL: Verificar longitudes de columnas en Clientes
-- ============================================

-- Ver todas las columnas de la tabla Clientes con sus longitudes
SELECT 
    COLUMN_NAME as Campo,
    DATA_TYPE as Tipo,
    CHARACTER_MAXIMUM_LENGTH as LongitudMaxima,
    IS_NULLABLE as Nullable,
    COLUMN_DEFAULT as ValorDefault
FROM 
    INFORMATION_SCHEMA.COLUMNS
WHERE 
    TABLE_NAME = 'Clientes'
ORDER BY 
    ORDINAL_POSITION;


-- ============================================
-- Ver índices de la tabla Clientes
-- ============================================

SELECT 
    i.name AS NombreIndice,
    i.is_unique AS EsUnico,
    c.name AS Columna
FROM 
    sys.indexes i
INNER JOIN 
    sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
INNER JOIN 
    sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
WHERE 
    i.object_id = OBJECT_ID('Clientes')
ORDER BY 
    i.name, ic.key_ordinal;


-- ============================================
-- Ver restricciones (constraints) de la tabla
-- ============================================

SELECT 
    tc.CONSTRAINT_NAME as Restriccion,
    tc.CONSTRAINT_TYPE as Tipo,
    kcu.COLUMN_NAME as Columna
FROM 
    INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
LEFT JOIN 
    INFORMATION_SCHEMA.KEY_COLUMN_USAGE kcu 
    ON tc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME
WHERE 
    tc.TABLE_NAME = 'Clientes'
ORDER BY 
    tc.CONSTRAINT_TYPE, tc.CONSTRAINT_NAME;


-- ============================================
-- LONGITUDES ESPERADAS PARA CLIENTES
-- Usar este SELECT para comparar con lo que tienes
-- ============================================

/*
LONGITUDES CORRECTAS:

Campo                    Tipo         Longitud    Nullable
----------------------------------------------------------
Id                       nvarchar     50          NO
TipoDocumento            nvarchar     20          NO
NumeroDocumento          nvarchar     20          NO
RazonSocial              nvarchar     200         NO
NombreFantasia           nvarchar     200         YES
CondicionIva             nvarchar     20          NO
Domicilio                nvarchar     300         YES
Localidad                nvarchar     100         YES
Provincia                nvarchar     100         YES
CodigoPostal             nvarchar     20          YES
Email                    nvarchar     150         YES
Telefono                 nvarchar     50          YES
DescuentoPct             decimal      (5,2)       YES
Notas                    nvarchar     1000        YES
IsActive                 bit          -           NO
TenantId                 nvarchar     50          NO
CreatedAt                datetime2    -           NO
UpdatedAt                datetime2    -           YES
CreatedBy                nvarchar     50          YES
UpdatedBy                nvarchar     50          YES
IsDeleted                bit          -           NO
*/


-- ============================================
-- SCRIPT PARA MODIFICAR LONGITUDES (si es necesario)
-- USAR CON CUIDADO - Mejor hacer con migraciones
-- ============================================

/*
-- Ejemplo: Si necesitas cambiar la longitud de RazonSocial
ALTER TABLE Clientes
ALTER COLUMN RazonSocial nvarchar(200) NOT NULL;

-- Ejemplo: Si necesitas cambiar CondicionIva
ALTER TABLE Clientes
ALTER COLUMN CondicionIva nvarchar(20) NOT NULL;
*/


-- ============================================
-- Ver datos que podrían estar causando problemas
-- ============================================

-- Ver registros con campos muy largos
SELECT 
    Id,
    TipoDocumento,
    NumeroDocumento,
    LEN(RazonSocial) as Len_RazonSocial,
    LEN(NombreFantasia) as Len_NombreFantasia,
    LEN(CondicionIva) as Len_CondicionIva,
    LEN(Domicilio) as Len_Domicilio,
    LEN(Email) as Len_Email,
    LEN(Notas) as Len_Notas
FROM 
    Clientes
WHERE 
    LEN(RazonSocial) > 200
    OR LEN(NombreFantasia) > 200
    OR LEN(CondicionIva) > 20
    OR LEN(Domicilio) > 300
    OR LEN(Email) > 150
    OR LEN(Notas) > 1000;


-- ============================================
-- Ver el registro más reciente que podría estar fallando
-- ============================================

SELECT TOP 1
    Id,
    TipoDocumento,
    NumeroDocumento,
    RazonSocial,
    LEN(RazonSocial) as Len_RazonSocial,
    CondicionIva,
    LEN(CondicionIva) as Len_CondicionIva,
    CreatedAt
FROM 
    Clientes
ORDER BY 
    CreatedAt DESC;
