# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Comandos de Desarrollo

### Compilación y Ejecución

```bash
# Restaurar dependencias
dotnet restore

# Compilar solución completa
dotnet build

# Ejecutar API (puerto 5000)
dotnet run --project src/HolBill.Api

# Compilar en Release
dotnet build -c Release
```

### Migraciones de Base de Datos

```bash
# Crear nueva migración
dotnet ef migrations add <NombreMigracion> --project src/HolBill.Infrastructure --startup-project src/HolBill.Api

# Aplicar migraciones
dotnet ef database update --project src/HolBill.Infrastructure --startup-project src/HolBill.Api

# Revertir última migración
dotnet ef database update <MigracionAnterior> --project src/HolBill.Infrastructure --startup-project src/HolBill.Api

# Remover última migración (si no se aplicó)
dotnet ef migrations remove --project src/HolBill.Infrastructure --startup-project src/HolBill.Api

# Generar script SQL de migración
dotnet ef migrations script --project src/HolBill.Infrastructure --startup-project src/HolBill.Api
```

### Tests

```bash
# Ejecutar todos los tests
dotnet test

# Solo tests unitarios
dotnet test tests/HolBill.UnitTests

# Solo tests de integración
dotnet test tests/HolBill.IntegrationTests

# Tests con output verbose
dotnet test --verbosity normal

# Tests con cobertura
dotnet test --collect:"XPlat Code Coverage"

# Ejecutar un test específico
dotnet test --filter "FullyQualifiedName~ComprobanteServiceTests.EmitirComprobante"
```

### Docker

```bash
# Iniciar solo PostgreSQL
docker-compose up -d postgres

# Iniciar API + PostgreSQL
docker-compose up -d

# Incluir pgAdmin (desarrollo)
docker-compose --profile dev up -d

# Ver logs de API
docker-compose logs -f api

# Detener servicios
docker-compose down

# Limpiar volúmenes
docker-compose down -v
```

## Arquitectura del Sistema

### Clean Architecture - Capas

El proyecto sigue Clean Architecture con 4 capas independientes:

1. **Domain** (`HolBill.Domain`) - Entidades, enums, interfaces de repositorios, excepciones de dominio. Sin dependencias externas.

2. **Application** (`HolBill.Application`) - Servicios de aplicación, DTOs, validadores FluentValidation, mappings AutoMapper. Depende solo de Domain.

3. **Infrastructure** (`HolBill.Infrastructure`) - Implementación de repositorios, DbContext, migraciones, integraciones externas (ARCA, Email, PDF). Depende de Domain y Application.

4. **API** (`HolBill.Api`) - Controllers REST, middlewares, configuración DI. Punto de entrada de la aplicación.

### Patrones Fundamentales

#### Multi-Tenancy
- El sistema es multi-tenant por diseño. Cada entidad tiene `TenantId`.
- `ICurrentUserService` extrae el TenantId del JWT.
- Filtros globales en `HolBillDbContext` aplican automáticamente el filtro de tenant a TODAS las consultas.
- **NUNCA agregar manualmente `.Where(x => x.TenantId == ...)` en queries** - ya se aplica automáticamente.

#### Unit of Work + Repository Pattern
- `IUnitOfWork` coordina todos los repositorios y maneja transacciones.
- Para operaciones transaccionales usar:
  ```csharp
  await _unitOfWork.ExecuteInTransactionAsync(async () =>
  {
      // operaciones aquí
      await _unitOfWork.Comprobantes.AddAsync(comprobante);
      // commit automático si no hay excepciones
  });
  ```
- Los repositorios se acceden a través de UnitOfWork: `_unitOfWork.Comprobantes`, `_unitOfWork.Clientes`, etc.
- No instanciar repositorios directamente con `new`.

#### Auditoría Automática
El `HolBillDbContext.SaveChangesAsync()` aplica automáticamente:
- `CreatedAt`, `UpdatedAt` en todas las entidades (BaseEntity)
- `CreatedBy`, `UpdatedBy` desde el usuario autenticado (IAuditableEntity)
- `TenantId` desde el usuario autenticado (ITenantEntity)

#### Soft Delete
Entidades con soft delete: Cliente, Producto, PuntoVenta, User.
- Usan flag `IsDeleted` en lugar de eliminación física.
- Los filtros globales excluyen automáticamente los registros eliminados.
- Para "eliminar": `entity.IsDeleted = true; await repository.UpdateAsync(entity);`

### Entidades Principales

```
Tenant (empresa/contribuyente)
├── Users (1:N)
├── Clientes (1:N)
├── Productos (1:N)
├── PuntosVenta (1:N)
├── Comprobantes (1:N)
└── Plan (N:1) → PlanLimit

Comprobante (facturas, NC/ND, remitos)
├── Tenant (N:1)
├── Cliente (N:1, nullable para ocasionales)
├── PuntoVenta (N:1)
├── Moneda (N:1)
├── ComprobanteDetalles (1:N) - líneas de detalle
├── ComprobanteRel (N:1, nullable) - comprobante relacionado para NC/ND
└── Factura (N:1, nullable) - para remitos facturados

ComprobanteDetalle (línea de comprobante)
├── Comprobante (N:1)
├── Producto (N:1, nullable)
└── DescuentosCantidad (N:M)

Cliente
├── Tenant (N:1)
└── Comprobantes (1:N)

Producto
├── Tenant (N:1)
├── Moneda (N:1)
└── DescuentosCantidad (1:N)
```

### Estados de Comprobante

```csharp
public enum EstadoComprobante
{
    BORRADOR,  // Creado, no enviado a ARCA
    ERROR,     // Error al procesar con ARCA
    EMITIDA,   // CAE recibido, válido
    ENVIADA    // Email enviado al cliente
}
```

**Importante:**
- NO existe estado ANULADA. Las anulaciones se hacen mediante NC (Notas de Crédito).
- Los comprobantes EMITIDOS/ENVIADOS son inmutables (tienen CAE de ARCA).
- Solo BORRADOR puede eliminarse (soft delete).
- Los ERROR pueden archivarse (`IsArchivado = true`) para ocultarlos de la lista principal.

### Flujo de Emisión de Comprobante

1. Usuario crea comprobante en estado BORRADOR
2. Completa líneas de detalle con productos/servicios
3. Sistema calcula IVA y totales automáticamente
4. Al emitir:
   - Valida datos con FluentValidation
   - Verifica límites del plan (FREE tiene restricciones)
   - Obtiene siguiente número de SecuenciaComprobante
   - Llama a `IArcaService.EmitirComprobanteAsync()`
   - Si éxito: guarda CAE, fecha vencimiento, estado → EMITIDA
   - Si error: estado → ERROR, guarda mensaje de error
5. Genera PDF con código QR según normativa ARCA
6. Opcionalmente envía por email (estado → ENVIADA)

### Notas de Crédito/Débito

Las NC/ND son comprobantes independientes que referencian al original:
- `ComprobanteRelId` apunta al comprobante original
- `SaldoPendiente` del original se actualiza automáticamente
- Pueden ser parciales o totales
- Se emiten en ARCA como comprobantes nuevos con CAE propio

### Integración con ARCA (ex AFIP)

La integración con el sistema de facturación electrónica de ARCA se realiza mediante:

1. **Autenticación (WSAA - Web Service de Autenticación y Autorización)**
   - Se usa certificado digital del contribuyente
   - Genera tickets de acceso con validez de 12 horas
   - Tickets se cachean para evitar requests innecesarios

2. **Facturación (WSFE - Web Service de Facturación Electrónica)**
   - Emite comprobantes y obtiene CAE (Código de Autorización Electrónica)
   - Valida datos contra padrones ARCA
   - Retorna número de comprobante, CAE y fecha de vencimiento

**Servicios:**
- `IArcaService` - Interface para emisión
- `ArcaService` - Implementación real (producción)
- `ArcaServiceStub` - Mock para testing

**Configuración:**
```json
{
  "Arca": {
    "WsaaUrl": "https://wsaahomo.afip.gov.ar/ws/services/LoginCms",
    "WsfeUrl": "https://wswhomo.afip.gov.ar/wsfev1/service.asmx",
    "CertificatePath": "./certs/",
    "IsProduction": false
  }
}
```

### Convenciones de Código

- **Async/Await:** Todo debe ser async. Siempre incluir `CancellationToken ct = default` como último parámetro.
- **Naming:** PascalCase para clases/métodos/propiedades. camelCase para parámetros/variables locales.
- **DTOs:** Separados por feature (Comprobantes/, Clientes/, etc.).
- **Validación:** FluentValidation en Application layer, nunca en Domain.
- **Mapping:** AutoMapper profiles organizados por feature en `Application/Mappings/`.
- **Excepciones:** Usar excepciones de dominio personalizadas (DomainException, NotFoundException, etc.). El middleware global las convierte a HTTP responses.
- **Logs:** Usar Serilog. Contexto automático de usuario/tenant.
- **JSON:** camelCase en API responses (configurado en Program.cs).

### Servicios Externos

| Servicio | Interface | Implementación | Propósito |
|----------|-----------|----------------|-----------|
| ARCA | `IArcaService` | `ArcaService` | Emisión de comprobantes fiscales |
| Email | `IEmailService` | `EmailService` | Envío de comprobantes por email |
| PDF | `IPdfService` | `PdfService` | Generación de PDF con QR |
| Storage | `IStorageService` | `StorageService` | Almacenamiento de archivos |
| Import | `IFileParserService` | `FileParserService` | Parseo de CSV/Excel |

### Autenticación y Autorización

**JWT Bearer:**
- Access Token: 60 minutos de validez
- Refresh Token: 7 días de validez
- Claims incluyen: UserId, TenantId, Email, Role

**Roles:**
```csharp
public enum RolUsuario
{
    OWNER,     // Dueño del tenant, todos los permisos
    ADMIN,     // Administrador, casi todos los permisos
    USER,      // Usuario normal, CRUD básico
    READONLY   // Solo lectura
}
```

**ICurrentUserService:**
```csharp
public interface ICurrentUserService
{
    Guid UserId { get; }
    Guid TenantId { get; }
    string Email { get; }
    RolUsuario Role { get; }
    bool IsAuthenticated { get; }
}
```

### Modelo Freemium

Límites configurables por plan en `PlanLimit`:
```csharp
public class PlanLimit
{
    public string PlanName { get; set; }
    public int? MaxClientes { get; set; }
    public int? MaxProductos { get; set; }
    public int? MaxUsuarios { get; set; }
    public int? MaxPuntosVenta { get; set; }
    public int? MaxComprobantesPerMonth { get; set; }
    public bool PermiteDescuentos { get; set; }
}
```

**Plan FREE (por defecto):**
- 30 clientes
- 50 productos
- 1 usuario
- 1 punto de venta
- 30 facturas/mes
- Sin descuentos

## Contexto de Migraciones Pendientes

**IMPORTANTE:** Leer `holbill-contexto-migracion.md` antes de modificar el sistema de estados de comprobantes o la gestión de NC/ND. Este documento contiene decisiones de diseño críticas:

- Sistema de `SituacionFiscal` calculada (en lugar de estado ANULADA)
- Campo `SaldoPendiente` para tracking de NC/ND
- Campo `IsArchivado` para comprobantes ERROR
- Navegación de NC/ND a comprobante original

## Estructura de Carpetas Clave

```
src/
├── HolBill.Domain/
│   ├── Entities/          # Tenant, User, Cliente, Producto, Comprobante, etc.
│   ├── Enums/             # TipoComprobante, EstadoComprobante, CondicionIva, etc.
│   ├── Exceptions/        # Excepciones de dominio
│   └── Repositories/      # Interfaces de repositorios
│
├── HolBill.Application/
│   ├── Services/          # Interfaces e implementaciones de servicios
│   ├── DTOs/              # Request/Response por feature
│   ├── Validators/        # FluentValidation validators
│   ├── Mappings/          # AutoMapper profiles
│   └── Interfaces/        # ICurrentUserService, IJwtService, etc.
│
├── HolBill.Infrastructure/
│   ├── Data/
│   │   ├── Context/       # HolBillDbContext
│   │   ├── Configurations/ # EF Core entity configurations
│   │   ├── Repositories/  # Implementación de repositorios
│   │   ├── Migrations/    # EF Core migrations
│   │   └── Seed/          # Datos iniciales
│   ├── Services/
│   │   ├── Arca/          # Integración ARCA/AFIP
│   │   ├── Email/         # EmailService
│   │   ├── Pdf/           # PdfService con QR
│   │   ├── Storage/       # StorageService
│   │   └── Import/        # FileParserService
│   └── Identity/          # JWT, PasswordHasher, CurrentUserService
│
└── HolBill.Api/
    ├── Controllers/       # 12 REST controllers
    ├── Extensions/        # DI setup (ServiceCollectionExtensions)
    ├── Middlewares/       # Exception, Logging, Security headers
    └── Filters/           # Validation filter
```

## Configuración de Entorno

### Variables de Entorno Clave

```bash
# Base de datos
ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=holbill;Username=holbill_user;Password=***"

# JWT
Jwt__Secret="<mínimo 32 caracteres>"
Jwt__Issuer="HolBill"
Jwt__Audience="HolBillApp"

# ARCA (usar homologación para desarrollo)
Arca__WsaaUrl="https://wsaahomo.afip.gov.ar/ws/services/LoginCms"
Arca__WsfeUrl="https://wswhomo.afip.gov.ar/wsfev1/service.asmx"
Arca__IsProduction=false
```

### Seed Automático (Development)

En ambiente Development, `Program.cs` ejecuta automáticamente:
1. Aplicar migraciones pendientes
2. Seed de datos iniciales (monedas, catálogos)
3. Crear tenant y usuario de prueba

## Frontend (Angular)

El frontend está en desarrollo en `holbill-web/`:
- Angular 18+
- Angular Material para UI
- Signals para estado
- Scripts de generación en `scripts/generar-*.ps1`

## URLs de Documentación Técnica

Documentos PDF en `docs/`:
- `HolBill_Documento_de_Vision_v1_0.pdf`
- `HolBill_Arquitectura_del_Sistema_v1_0.pdf`
- `HolBill_Diseno_Funcional_Detallado_v1_0.pdf`
- `HolBill_Modelo_de_Datos_v1_0.pdf`
- `HolBill_Especificacion_APIs_v1_0.pdf`
- `HolBill_Diseno_Tecnico_Backend_v1_0.pdf`
- `HolBill_Integracion_ARCA_v1_0.pdf`
- `HolBill_Diseno_Seguridad_v1_0.pdf`
