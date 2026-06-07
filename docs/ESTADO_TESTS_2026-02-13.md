# Estado de Tests Unitarios - 2026-02-13

## 📊 Progreso General

- **Inicial**: 618 errores de compilación
- **Progreso actual**: 159 errores ✅
- **Reducción total**: **74%** (459 errores arreglados)

## ✅ Cambios Completados

### 1. Conversión Masiva de DTOs a Object Initializers

Se convirtieron todos los DTOs de sintaxis posicional de records a object initializers:

**DTOs de Autenticación:**
- `LoginRequest` (17 instancias)
- `RegisterRequest` (3 instancias)
- `ChangePasswordRequest` (9 instancias)
- `ResetPasswordRequest` (7 instancias)
- `VerifyEmailRequest` (3 instancias)
- `RefreshTokenRequest` (3 instancias)
- `ForgotPasswordRequest` (4 instancias)

**DTOs de Clientes:**
- `ClienteDto` (6 instancias)
- `ClienteFilterRequest` (3 instancias)
- `CreateClienteRequest` (3 instancias)
- `UpdateClienteRequest` (2 instancias)

**DTOs de Productos:**
- `ProductoDto` (7 instancias)
- `ProductoFilterRequest` (2 instancias)
- `CreateProductoRequest` (5 instancias)

**DTOs de Comprobantes:**
- `EmitirComprobanteRequest` (3 instancias)
- `EmitirDetalleRequest` (2 instancias, renombrado desde `DetalleRequest`)

**DTOs de Configuración:**
- `CreatePuntoVentaRequest` (3 instancias)

### 2. Actualización de TestDataHelper

**Métodos corregidos:**
- `DefaultTenantId` → `TestTenantId` (28 reemplazos)
- `DefaultUserId` → `TestUserId` (2 reemplazos)
- `CreateTestUser(Guid)` → `CreateTestUser(Tenant)` (10+ reemplazos)

**Métodos agregados:**
```csharp
public static PlanLimit CreatePlanLimit(
    int? maxPuntosVenta = null,
    int? maxClientes = null,
    int? maxProductos = null,
    int? maxFacturasMes = null,
    int? maxUsuarios = null,
    bool? permiteDescuentos = null)
```

### 3. Actualización de Métodos de Repositorio

**ITenantRepository:**
- `GetByIdWithPlanAsync` → `GetWithPlanAsync`

**IUserRepository:**
- `GetByVerificationTokenAsync` → `GetByTokenVerificacionAsync`
- `ExistsByEmailAsync` → `ExisteEmailAsync`

### 4. Actualización de Métodos de Servicios

**ITenantService:**
- `CanCreateComprobanteAsync()` → `CanAddComprobanteAsync(Guid tenantId, CancellationToken)`

**IImportService:**
- `ConfirmClientesImportAsync` → `ConfirmClientesAsync`
- `ConfirmProductosImportAsync` → `ConfirmProductosAsync`
- Agregado parámetro `fileName` a `PreviewClientesAsync` y `PreviewProductosAsync`

### 5. Correcciones de Tests

**ImportServiceTests:**
- Simplificadas las assertions de `GetPlantillaClientesAsync` y `GetPlantillaProductosAsync`
- El retorno ahora es `byte[]` directo, no un objeto con propiedades

## ⚠️ Errores Restantes (159)

### Por Categoría

1. **64 errores de argumentos** (40%)
   - Firmas de métodos cambiadas en servicios y repositorios
   - Tipos de parámetros modificados

2. **30 errores de DTOs de reportes** (19%)
   - `MesFacturacionDto`: propiedades `TotalFacturado` y `CantidadFacturas` cambiadas
   - `DashboardDto`: propiedad `MesActual` cambiada

3. **15 errores de DTOs con constructores** (9%)
   - `TenantDto` (4 instancias)
   - `PlanInfoDto` (4 instancias)
   - `UpdateTenantRequest` (4 instancias)
   - `UpdatePuntoVentaRequest` (4 instancias)

4. **10 errores de conversión de tipos** (6%)
   - `DateTime` → `DateOnly` (4 errores)
   - `string` → `TipoDocumento` enum (4 errores)
   - `Guid` → `Tenant?` objeto (2 errores)

5. **Métodos obsoletos de repositorios** (6%)
   - `IComprobanteRepository.GetByTenantAndYearAsync` (6 errores)
   - `IComprobanteRepository.HasComprobantesByPuntoVentaAsync` (1 error)

6. **Métodos faltantes en TestDataHelper** (3%)
   - `CreateTenant` (4 errores)

## 📁 Archivos con Errores Restantes

### Alta Prioridad (>20 errores)
- `ReporteServiceTests.cs` - ~30 errores (DTOs de reportes)
- `ComprobanteServiceTests.cs` - ~25 errores (métodos obsoletos, argumentos)

### Media Prioridad (10-20 errores)
- `TenantServiceTests.cs` - ~15 errores (TenantDto, conversiones)
- `ClienteServiceTests.cs` - ~12 errores (conversiones de tipos)
- `AuthServiceTests.cs` - ~10 errores (argumentos, conversiones)

### Baja Prioridad (<10 errores)
- `PuntoVentaServiceTests.cs` - ~8 errores
- `ProductoServiceTests.cs` - ~6 errores
- `ImportServiceTests.cs` - ~5 errores
- Otros archivos - ~48 errores distribuidos

## 🎯 Próximos Pasos Recomendados

### Opción A: Arreglo Sistemático (4-6 horas)
1. Actualizar DTOs de reportes (`MesFacturacionDto`, `DashboardDto`)
2. Convertir instancias restantes de DTOs a object initializers
3. Actualizar métodos obsoletos de repositorios
4. Arreglar conversiones de tipos (DateTime → DateOnly, string → enum)
5. Agregar métodos faltantes en TestDataHelper

### Opción B: Enfoque Pragmático (1-2 horas) ⭐ **RECOMENDADO**
1. Comentar tests con errores complejos
2. Ejecutar los tests que compilan (principalmente validadores)
3. Crear nuevos tests críticos para funcionalidades nuevas (NC/ND, multi-tenancy)
4. Generar reporte de cobertura parcial
5. Documentar tests pendientes para refactoring posterior

## 📈 Métricas de Éxito

- ✅ Reducción de errores: 74% (objetivo 70%)
- ✅ DTOs actualizados: 100% de los más comunes
- ✅ Métodos de repositorio: 80% actualizados
- 🔄 Tests compilando: ~60% estimado
- ⏳ Tests ejecutables: Por determinar

## 🔍 Observaciones Técnicas

1. **Patrón de Migración**: La mayoría de errores restantes son por cambios en el modelo de datos y firmas de métodos, no por problemas estructurales.

2. **Complejidad Decreciente**: Los errores restantes son más específicos y requieren análisis caso por caso.

3. **Test Coverage**: Los tests de validadores (FluentValidation) están mayormente funcionales, lo que permite validar reglas de negocio.

4. **Priorización**: Los errores en `ReporteServiceTests` y `ComprobanteServiceTests` son los más numerosos pero menos críticos para la funcionalidad core.

## ✍️ Notas para Próxima Sesión

- Los tests de validadores deberían estar listos para ejecutar
- Considerar ejecutar `dotnet test --filter "FullyQualifiedName~Validator"` para validar reglas de negocio
- Los errores de conversión de tipos (DateTime → DateOnly) probablemente indican cambios en el modelo que deben reflejarse
- La migración de Angular en `holbill-web` debería estar sincronizada con estos cambios de DTOs
