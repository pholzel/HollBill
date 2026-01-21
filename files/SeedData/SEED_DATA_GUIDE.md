# Guía: Cargar Datos Semilla (Seed Data)

## 📋 Datos que se cargarán

### Monedas (4 registros)
| Código | Nombre | Símbolo | Código ARCA | Por Defecto |
|--------|--------|---------|-------------|-------------|
| ARS | Peso Argentino | $ | PES | ✓ |
| USD | Dólar Estadounidense | US$ | DOL | |
| EUR | Euro | € | 060 | |
| BRL | Real Brasileño | R$ | 012 | |

### Planes (3 registros)
| Plan | Código | Clientes | Productos | Facturas/Mes | Precio |
|------|--------|----------|-----------|--------------|--------|
| Gratuito | FREE | 50 | 100 | 20 | $0 |
| Profesional | PRO | 500 | 1,000 | 500 | $15,000 |
| Enterprise | ENTERPRISE | Ilimitado | Ilimitado | Ilimitado | $50,000 |

---

## ⚡ OPCIÓN 1: Script SQL Directo (Más Rápido)

Esta es la forma más rápida y directa.

### Paso 1: Ejecutar el script

```powershell
# Opción A: Usando el script PowerShell
.\seed-database.ps1 -UseSQL

# Opción B: Ejecutar SQL directamente
psql -U holbill_user -d holbill -f seed-data.sql
```

### Paso 2: Verificar los datos

```sql
-- Conectarse a la base de datos
psql -U holbill_user -d holbill

-- Ver monedas
SELECT "Codigo", "Nombre", "Simbolo" FROM "Monedas";

-- Ver planes
SELECT "Codigo", "Nombre", "MaxClientes", "MaxFacturasMes", "Precio" 
FROM "PlanLimits";
```

Deberías ver:
```
 Codigo |        Nombre        | Simbolo 
--------+---------------------+---------
 ARS    | Peso Argentino      | $
 USD    | Dólar Estadounidense | US$
 EUR    | Euro                | €
 BRL    | Real Brasileño      | R$

 Codigo    |    Nombre    | MaxClientes | MaxFacturasMes | Precio 
-----------+--------------+-------------+----------------+--------
 FREE      | Gratuito     |          50 |             20 |      0
 PRO       | Profesional  |         500 |            500 |  15000
 ENTERPRISE| Enterprise   |      999999 |         999999 |  50000
```

✅ **¡Listo!** Ahora puedes registrar usuarios.

---

## 🎯 OPCIÓN 2: Desde Código C# (Automático al Iniciar)

Esta opción ejecuta el seed automáticamente cada vez que inicias la aplicación.

### Paso 1: Copiar archivos al proyecto

**Archivo 1:** `DataSeeder.cs`
- **Destino:** `src/HolBill.Infrastructure/Data/Seed/DataSeeder.cs`
- **Acción:** Crear el directorio `Seed` si no existe y copiar el archivo

**Archivo 2:** `DatabaseExtensions.cs`
- **Destino:** `src/HolBill.Api/Extensions/DatabaseExtensions.cs`
- **Acción:** Copiar al directorio `Extensions`

### Paso 2: Modificar Program.cs

**Archivo:** `src/HolBill.Api/Program.cs`

Busca la sección donde se configura el pipeline (después de `var app = builder.Build();`) y agrega:

```csharp
// =====================================================
// CONFIGURACIÃ"N DEL PIPELINE
// =====================================================

var app = builder.Build();

// AGREGAR ESTAS LÍNEAS AQUÍ ↓↓↓
// Ejecutar migraciones y seed de datos automáticamente en Development
if (app.Environment.IsDevelopment())
{
    await app.MigrateDatabaseAsync();
}
// ↑↑↑ HASTA AQUÍ

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ... resto del código
```

**Alternativa:** Si prefieres ejecutar solo el seed sin migrar:

```csharp
if (app.Environment.IsDevelopment())
{
    await app.SeedDatabaseAsync();
}
```

### Paso 3: Agregar using necesario

Al inicio de `Program.cs`, agrega:

```csharp
using HolBill.Api.Extensions;  // Para DatabaseExtensions
```

### Paso 4: Ejecutar la aplicación

```powershell
cd src\HolBill.Api
dotnet run
```

El seed se ejecutará automáticamente en el inicio y verás en los logs:

```
[12:00:00 INF] Aplicando migraciones pendientes...
[12:00:01 INF] No hay migraciones pendientes
[12:00:01 INF] Ejecutando seed de datos...
[12:00:01 INF] Poblando tabla Monedas...
[12:00:01 INF] ✓ 4 monedas insertadas
[12:00:01 INF] Poblando tabla PlanLimits...
[12:00:01 INF] ✓ 3 planes insertados
[12:00:01 INF] ✓ Base de datos lista
```

✅ **Ventaja:** Se ejecuta automáticamente cada vez que inicias la app (solo inserta si no existen datos)

---

## 🔧 OPCIÓN 3: Migración de Datos (Permanente)

Esta opción crea una migración especial solo de datos.

### Crear la migración

```powershell
cd src\HolBill.Api

dotnet ef migrations add SeedInitialData ^
  --project ..\HolBill.Infrastructure ^
  --startup-project . ^
  --context HolBillDbContext ^
  --output-dir Data\Migrations
```

### Editar la migración creada

Abre el archivo `XXXXXX_SeedInitialData.cs` y en el método `Up` agrega:

```csharp
public partial class SeedInitialData : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Insertar Monedas
        migrationBuilder.Sql(@"
            INSERT INTO ""Monedas"" (""Id"", ""Codigo"", ""Nombre"", ""Simbolo"", ""CodigoArca"", ""DecimalesStr"", ""IsDefault"", ""IsActive"", ""CreatedAt"")
            VALUES 
                (uuid_generate_v4(), 'ARS', 'Peso Argentino', '$', 'PES', 2, true, true, NOW()),
                (uuid_generate_v4(), 'USD', 'Dólar Estadounidense', 'US$', 'DOL', 2, false, true, NOW()),
                (uuid_generate_v4(), 'EUR', 'Euro', '€', '060', 2, false, true, NOW()),
                (uuid_generate_v4(), 'BRL', 'Real Brasileño', 'R$', '012', 2, false, true, NOW());
        ");

        // Insertar Planes
        migrationBuilder.Sql(@"
            INSERT INTO ""PlanLimits"" (
                ""Id"", ""Nombre"", ""Codigo"", ""MaxClientes"", ""MaxProductos"", ""MaxFacturasMes"",
                ""MaxPuntosVenta"", ""MaxUsuarios"", ""PermiteDescuentos"", ""PermiteRemitos"",
                ""PermiteImportacion"", ""Precio"", ""IsActive"", ""CreatedAt""
            )
            VALUES 
                (uuid_generate_v4(), 'Gratuito', 'FREE', 50, 100, 20, 1, 1, false, true, false, 0, true, NOW()),
                (uuid_generate_v4(), 'Profesional', 'PRO', 500, 1000, 500, 5, 3, true, true, true, 15000, true, NOW()),
                (uuid_generate_v4(), 'Enterprise', 'ENTERPRISE', 999999, 999999, 999999, 50, 20, true, true, true, 50000, true, NOW());
        ");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"DELETE FROM ""Comprobantes"";");
        migrationBuilder.Sql(@"DELETE FROM ""Productos"" WHERE ""MonedaId"" IS NOT NULL;");
        migrationBuilder.Sql(@"DELETE FROM ""Monedas"";");
        
        migrationBuilder.Sql(@"DELETE FROM ""Tenants"";");
        migrationBuilder.Sql(@"DELETE FROM ""PlanLimits"";");
    }
}
```

### Aplicar la migración

```powershell
dotnet ef database update
```

✅ **Ventaja:** Los datos se versionan junto con el esquema de base de datos

---

## 📊 Verificación de Datos

### Usando psql

```sql
-- Ver todas las monedas
SELECT * FROM "Monedas";

-- Ver todos los planes
SELECT * FROM "PlanLimits";

-- Ver el plan gratuito específicamente
SELECT * FROM "PlanLimits" WHERE "Codigo" = 'FREE';

-- Contar registros
SELECT 
    (SELECT COUNT(*) FROM "Monedas") as monedas,
    (SELECT COUNT(*) FROM "PlanLimits") as planes;
```

### Desde la API (después de iniciar)

```
GET https://localhost:7001/api/v1/monedas
GET https://localhost:7001/api/v1/tenant/plans  (si existe el endpoint)
```

---

## 🧪 Probar el Registro

Una vez cargados los datos, ya puedes registrar usuarios:

### En Swagger

```
POST /api/v1/auth/register
```

Body:
```json
{
  "email": "test@holbill.com",
  "password": "Test123!@#",
  "confirmPassword": "Test123!@#",
  "firstName": "Usuario",
  "lastName": "Prueba",
  "companyName": "Mi Empresa Test",
  "cuit": "20123456789",
  "phoneNumber": "+5491112345678",
  "acceptedTerms": true
}
```

**Antes del seed:** Error "PLAN_NOT_FOUND"  
**Después del seed:** ✓ 201 Created

---

## 🔄 Limpiar y Volver a Cargar

Si necesitas borrar y volver a cargar los datos:

```sql
-- CUIDADO: Esto borra TODOS los datos
DELETE FROM "Comprobantes";
DELETE FROM "ComprobanteDetalles";
DELETE FROM "Productos";
DELETE FROM "Clientes";
DELETE FROM "PuntosVenta";
DELETE FROM "SecuenciasComprobante";
DELETE FROM "Users";
DELETE FROM "Tenants";
DELETE FROM "Monedas";
DELETE FROM "PlanLimits";

-- Luego volver a ejecutar el seed
```

O usar el script:

```powershell
.\seed-database.ps1 -UseSQL
```

---

## 🆘 Troubleshooting

### Error: "Las monedas ya están cargadas"

**Causa:** Los datos ya existen  
**Solución:** Normal, el script es idempotente (no duplica datos)

### Error: "uuid_generate_v4() does not exist"

**Causa:** Falta la extensión uuid-ossp  
**Solución:**
```sql
psql -U holbill_user -d holbill
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
```

### Error: "column 'CreatedAt' does not exist"

**Causa:** Las migraciones no se aplicaron correctamente  
**Solución:**
```powershell
cd src\HolBill.Api
dotnet ef database update
```

---

## 📝 Resumen

**Forma más rápida:** Opción 1 (Script SQL)
```powershell
.\seed-database.ps1 -UseSQL
```

**Forma más elegante:** Opción 2 (Código C# automático)
- Copiar archivos
- Modificar Program.cs
- Ejecutar `dotnet run`

**Forma más permanente:** Opción 3 (Migración de datos)
- Crear migración
- Agregar SQL
- Aplicar migración

**Mi recomendación:** Usa Opción 1 por ahora (rápido), luego implementa Opción 2 para producción.

---

**Autor:** Claude + Pablo Holzel  
**Fecha:** 2026-01-10  
**Proyecto:** HolBill
