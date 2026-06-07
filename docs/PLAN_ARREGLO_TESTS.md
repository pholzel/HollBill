# Plan de Arreglo de Tests - HolBill

**Fecha**: 2026-02-09
**Estado**: Tests desactualizados y con errores de compilación

## Resumen Ejecutivo

Los tests están **desactualizados** por cambios en:
1. Reorganización de namespaces (DTOs movidos, servicios renombrados)
2. Falta de referencia a `HolBill.Infrastructure` en tests unitarios
3. Cambios en el modelo de datos (nuevos campos agregados)
4. Servicios que cambiaron de nombre o fueron movidos

## Errores Principales de Compilación

### 1. Tests Unitarios (HolBill.UnitTests)

**Problema**: Faltan referencias y namespaces incorrectos

```
Error CS0234: El tipo o el nombre del espacio de nombres 'Infrastructure' no existe
Error CS0234: 'Tenants' no existe en 'HolBill.Application.DTOs'
Error CS0234: 'PuntosVenta' no existe en 'HolBill.Application.DTOs'
Error CS0234: 'Users' no existe en 'HolBill.Application.Services'
Error CS0246: 'TenantRegistrationRequest' no se encontró
Error CS0246: 'ITenantService' no se encontró
```

**Archivos Afectados**:
- `Services/AuthServiceTests.cs`
- `Services/ComprobanteServiceTests.cs`
- `Services/ImportServiceTests.cs`
- `Services/PuntoVentaServiceTests.cs`
- `Services/TenantServiceTests.cs`
- `Services/UserProfileServiceTests.cs`
- `Validators/AuthValidatorTests.cs`
- `Validators/ComprobanteValidatorTests.cs`

### 2. Tests de Integración (HolBill.IntegrationTests)

**Estado**: No compilados aún (dependencia de los unitarios)

## Estrategia de Arreglo

### Fase 1: Arreglar Dependencias y Namespaces (1-2 horas)

**A. Actualizar archivo .csproj de tests unitarios**
```xml
<!-- Agregar referencia a Infrastructure -->
<ItemGroup>
  <ProjectReference Include="..\..\src\HolBill.Infrastructure\HolBill.Infrastructure.csproj" />
</ItemGroup>
```

**B. Mapeo de Namespaces Obsoletos → Nuevos**

| Obsoleto | Nuevo | Archivos Afectados |
|----------|-------|-------------------|
| `HolBill.Application.DTOs.Tenants` | `HolBill.Application.DTOs.Configuracion` | TenantServiceTests.cs |
| `HolBill.Application.Services.Tenants.ITenantService` | `HolBill.Application.Services.Configuracion.ITenantService` | Múltiples |
| `HolBill.Application.DTOs.Users` | `HolBill.Application.DTOs.Auth` | UserProfileServiceTests.cs, AuthValidatorTests.cs |
| `HolBill.Application.DTOs.PuntosVenta` | `HolBill.Application.DTOs.Configuracion` | PuntoVentaServiceTests.cs |
| `TenantRegistrationRequest` | Validar si existe o fue renombrado | AuthValidatorTests.cs |
| `CreateComprobanteRequest` | `ComprobanteCreateRequest` (verificar) | ComprobanteValidatorTests.cs |

**C. Agregar using statements faltantes**
```csharp
using HolBill.Infrastructure.Services.Email;
using HolBill.Infrastructure.Services.Arca;
using HolBill.Infrastructure.Services.Pdf;
using Microsoft.AspNetCore.Http; // Para IFormFile
```

### Fase 2: Actualizar Tests por Cambios en Modelo (2-3 horas)

**A. Cambios en entidades detectados**:
- `Comprobante.SituacionFiscal` (nuevo campo calculado)
- `Comprobante.SaldoPendiente` (nuevo campo para NC/ND)
- `Comprobante.IsArchivado` (nuevo flag para comprobantes ERROR)
- `Comprobante.FacturaId` (para remitos facturados)
- `Tenant.MonedaDefaultId` (nueva relación)

**B. Tests a actualizar**:
1. `ComprobanteServiceTests.EmitirAsync` - Verificar que SituacionFiscal se calcula
2. `ReporteServiceTests` - Ajustar por nuevos campos
3. `TenantServiceTests` - Agregar MonedaDefaultId

### Fase 3: Crear Tests Faltantes Críticos (3-4 horas)

**A. Tests de NC/ND (Alta Prioridad)**
```csharp
// Nuevo archivo: NotasCreditoDebitoTests.cs
- CrearNotaCredito_Total_ActualizaSaldoPendiente
- CrearNotaCredito_Parcial_ActualizaSaldoPendiente
- CrearNotaDebito_IncrementaSaldoPendiente
- NoPermiteNC_MayorQueOriginal
- CalculaSituacionFiscal_ConNotasCredito
```

**B. Tests de Multi-Tenancy (Alta Prioridad)**
```csharp
// Nuevo archivo: MultiTenancyBoundaryTests.cs
- TenantA_NoPuedeAcceder_DatosDeTenantB
- Comprobantes_FiltradosPorTenant
- Clientes_FiltradosPorTenant
- Productos_FiltradosPorTenant
```

**C. Tests de Soft Delete**
```csharp
// Agregar a tests existentes
- Cliente_Eliminado_NoApareceEnListado
- Producto_Eliminado_NoApareceEnBusqueda
- PuedeReactivar_EntidadEliminada
```

### Fase 4: Tests de Integración (2-3 horas)

**A. Compilar tests de integración**
- Verificar que `CustomWebApplicationFactory` funciona con cambios
- Actualizar `IntegrationTestBase` si es necesario

**B. Ejecutar y arreglar tests fallidos**
- `ComprobantesControllerTests` - Verificar endpoints
- `ReportesControllerTests` - Validar cálculos
- `AuthControllerTests` - Validar flujo de login/registro

### Fase 5: Cobertura de Código y Reporte (1 hora)

**A. Ejecutar con cobertura**
```bash
dotnet test --collect:"XPlat Code Coverage"
```

**B. Generar reporte HTML**
```bash
reportgenerator -reports:coverage.cobertura.xml -targetdir:coverage-report
```

**C. Meta de Cobertura**:
- Servicios críticos: >80%
- Validadores: >90%
- Controladores: >70%

## Prioridades

### 🔴 CRÍTICO (Hacer primero)
1. Arreglar dependencias y namespaces (Fase 1)
2. Tests de ComprobanteService (cálculos de totales/IVA)
3. Tests de Multi-Tenancy
4. Tests de NC/ND

### 🟡 IMPORTANTE (Hacer después)
5. Tests de integración de controladores
6. Tests de validadores
7. Tests de reportes

### 🟢 OPCIONAL (Cuando haya tiempo)
8. Tests de ARCA (mocks mejorados)
9. Tests de Email/PDF
10. Tests de importación CSV

## Cobertura Actual vs Objetivo

| Área | Cobertura Actual | Objetivo | Gap |
|------|-----------------|----------|-----|
| ComprobanteService | ❓ No compila | 85% | - |
| ReporteService | ❓ No compila | 80% | - |
| Validadores | ❓ No compila | 90% | - |
| Controladores | ❓ No compila | 75% | - |
| NC/ND Logic | ❌ No existe | 80% | NEW |
| Multi-Tenancy | ⚠️ Parcial | 85% | NEW |

## Tiempo Estimado Total

- **Mínimo viable** (solo tests críticos): **6-8 horas**
- **Cobertura completa**: **10-15 horas**

## Próximos Pasos Recomendados

1. ✅ **Ejecutar este plan**: Empezar por Fase 1
2. ⚠️ **Decisión**: ¿Arreglar todo ahora o solo lo crítico?
3. 📋 **Si "solo crítico"**: Fase 1 + Tests de ComprobanteService + Multi-Tenancy + NC/ND
4. 📋 **Si "cobertura completa"**: Ejecutar todas las fases

## Notas Adicionales

- Los tests están bien estructurados, solo necesitan actualización
- La infraestructura de testing (xUnit, Moq, FluentAssertions) es sólida
- El problema principal es desacople por cambios en el código de producción
- Una vez arreglados, los tests serán muy valiosos para mantenimiento futuro

---

**Generado**: 2026-02-09
**Última actualización**: -
