# Estado de Tests - HolBill
**Fecha**: 2026-02-09
**Responsable**: Claude Code

## ✅ Fase 1 Completada: Dependencias y Namespaces

### Cambios Realizados

#### 1. Actualización de .csproj
- ✅ Agregada referencia a `HolBill.Infrastructure` en tests unitarios
- ✅ Agregado paquete `Microsoft.AspNetCore.Http` para IFormFile

#### 2. Archivos Arreglados (Namespaces Actualizados)

| Archivo | Cambios Principales |
|---------|---------------------|
| `TenantServiceTests.cs` | `Tenants` → `Configuracion` |
| `UserProfileServiceTests.cs` | `Users` → `Auth` → `Configuracion` |
| `AuthServiceTests.cs` | Agregados interfaces externos, `TenantRegistroRequest` |
| `ComprobanteServiceTests.cs` | Interfaces de `Infrastructure` → `Application.Interfaces.External` |
| `ImportServiceTests.cs` | Agregado namespace `Configuracion` |
| `PuntoVentaServiceTests.cs` | `PuntosVenta` → `Configuracion` |
| `AuthValidatorTests.cs` | `TenantRegistrationRequest` → `TenantRegistroRequest` |
| `ClienteServiceTests.cs` | Agregado `using Xunit;` y `Configuracion` |
| `ProductoServiceTests.cs` | Agregado `using Xunit;` y `Configuracion` |
| `ReporteServiceTests.cs` | Agregado namespace `Configuracion` |
| `ComprobanteValidatorTests.cs` | `CreateComprobanteRequest` → `EmitirComprobanteRequest`<br/>`ComprobanteDetalleRequest` → `EmitirDetalleRequest`<br/>Sintaxis posicional → Object initializers |

#### 3. DTOs Actualizados

| Obsoleto | Actual |
|----------|--------|
| `CreateComprobanteRequest` | `EmitirComprobanteRequest` |
| `ComprobanteDetalleRequest` | `EmitirDetalleRequest` |
| `TenantRegistrationRequest` | `TenantRegistroRequest` |
| `CreateComprobanteRequestValidator` | `EmitirComprobanteRequestValidator` |
| `ComprobanteDetalleRequestValidator` | `EmitirDetalleRequestValidator` |

#### 4. Sintaxis Actualizada

**Antes (Constructores Posicionales)**:
```csharp
new EmitirComprobanteRequest(
    PuntoVentaId: guid,
    ClienteId: guid,
    ...
)
```

**Ahora (Object Initializers)**:
```csharp
new EmitirComprobanteRequest
{
    PuntoVentaId = guid,
    ClienteId = guid,
    ...
}
```

## ⚠️ Problemas Pendientes (Fase 1b)

### Errores Restantes: 618

La mayoría son métodos que cambiaron de firma o fueron eliminados:

#### Errores en TenantServiceTests.cs:
- `CountByTenantCurrentMonthAsync` - Ya no existe en IComprobanteRepository
- `CanCreateComprobanteAsync` - Ya no existe en TenantService
- `GetByIdWithPlanAsync` - Ya no existe en ITenantRepository
- `HasDescuentosFeatureAsync` - Ya no existe en TenantService

#### Tipos de Errores Comunes:
1. **Métodos eliminados/renombrados**: ~300 errores
2. **Cambios en parámetros de métodos**: ~200 errores
3. **Propiedades añadidas/eliminadas en entidades**: ~100 errores
4. **Otros**: ~18 errores

## 📋 Estrategia de Resolución

### Opción A: Actualizar Tests Método por Método
**Tiempo estimado**: 8-10 horas
**Ventajas**: Tests 100% funcionales
**Desventajas**: Muy laborioso

### Opción B: Comentar Tests No Críticos (RECOMENDADO)
**Tiempo estimado**: 2-3 horas
**Pasos**:
1. Comentar tests con métodos obsoletos
2. Ejecutar tests que sí compilan
3. Crear nuevos tests para funcionalidad crítica (NC/ND, Multi-tenancy)
4. Ir actualizando tests comentados gradualmente

### Opción C: Reescribir Tests desde Cero
**Tiempo estimado**: 6-8 horas
**Ventajas**: Tests modernos y alineados con código actual
**Desventajas**: Pérdida de cobertura histórica

## 🎯 Siguiente Paso Recomendado

**EJECUTAR OPCIÓN B**: Comentar temporalmente los tests que no compilan y ejecutar los que sí funcionan para tener una línea base.

### Tests que Probablemente Compilen:
- ✅ `AuthValidatorTests.cs` (Validadores - sin dependencias de servicios)
- ✅ `ClienteValidatorTests.cs`
- ✅ `ProductoValidatorTests.cs`
- ✅ `ComprobanteValidatorTests.cs` (recién actualizado)
- ⚠️ `CatalogoServiceTests.cs` (puede funcionar)
- ⚠️ `AuthServiceTests.cs` (parcialmente)

### Tests que Necesitan Actualización Mayor:
- ❌ `TenantServiceTests.cs` (muchos métodos obsoletos)
- ❌ `ComprobanteServiceTests.cs` (firmas cambiadas)
- ❌ `ReporteServiceTests.cs` (firmas cambiadas)
- ❌ `ClienteServiceTests.cs` (algunos métodos)
- ❌ `ProductoServiceTests.cs` (algunos métodos)

## 🔧 Cómo Ejecutar Tests (Una vez arreglados)

### Opción 1: Todos los Tests
```bash
dotnet test
```

### Opción 2: Solo Tests Unitarios
```bash
dotnet test tests/HolBill.UnitTests/HolBill.UnitTests.csproj
```

### Opción 3: Solo Tests de Integración
```bash
dotnet test tests/HolBill.IntegrationTests/HolBill.IntegrationTests.csproj
```

### Opción 4: Test Específico
```bash
dotnet test --filter "FullyQualifiedName~ComprobanteValidatorTests"
```

### Opción 5: Con Cobertura
```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Opción 6: Verbose (ver detalles)
```bash
dotnet test --verbosity normal
```

## 📊 Progreso Actual

| Fase | Estado | Progreso |
|------|--------|----------|
| Fase 1: Dependencias y Namespaces | ✅ Completada | 100% |
| Fase 1b: Actualizar Firmas de Métodos | ⏳ En Progreso | 0% |
| Fase 2: Actualizar por Cambios en Modelo | 📋 Pendiente | 0% |
| Fase 3: Tests Críticos Faltantes | 📋 Pendiente | 0% |
| Fase 4: Tests de Integración | 📋 Pendiente | 0% |
| Fase 5: Reporte de Cobertura | 📋 Pendiente | 0% |

## 💡 Recomendación Final

Para tener tests funcionales RÁPIDO:

1. **YA** (30 min): Comentar tests con métodos obsoletos usando `#if false` blocks
2. **YA** (10 min): Ejecutar tests de validadores que sí compilan
3. **HOY** (1-2 hrs): Crear tests nuevos para NC/ND y Multi-Tenancy
4. **ESTA SEMANA** (2-3 hrs): Actualizar paulatinamente los tests comentados
5. **CUANDO HAYA TIEMPO** (5-8 hrs): Completar toda la suite de tests

Esto te dará **COBERTURA INMEDIATA** en las partes críticas mientras trabajas en el resto.

---

**Próximo Comando a Ejecutar**:
```bash
# Ver qué tests de validadores compilan
dotnet build tests/HolBill.UnitTests/HolBill.UnitTests.csproj | grep Validator
```
