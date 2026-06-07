# HolBill - Contexto de Migración a Claude Code

**Fecha:** 29 de enero de 2026  
**Proyecto:** HolBill - Sistema de Facturación Electrónica para Argentina  
**Conversación origen:** Claude.ai Web

---

## 📋 RESUMEN EJECUTIVO

Este documento contiene el contexto completo de las decisiones de diseño tomadas para el manejo de estados de comprobantes y la implementación del sistema de tracking de Notas de Crédito/Débito en HolBill.

**Decisión Principal:** NO usar estado ANULADA. Implementar sistema de SituacionFiscal calculada.

---

## 🎯 DECISIONES DE DISEÑO

### 1. Estados de Comprobante

#### Estados Definidos (NO CAMBIAR)
```csharp
public enum EstadoComprobante
{
    BORRADOR,   // Creado, no enviado a ARCA
    ERROR,      // Error al procesar con ARCA
    EMITIDA,    // CAE recibido, válido
    ENVIADA     // Email enviado al cliente
}
```

#### Estado PROCESANDO
- **Decisión:** NO persistir en base de datos
- **Implementación:** Solo como estado de UI (loading spinner)
- **Razón:** Estado transitorio, no debe quedar registrado

#### Estado ANULADA
- **Decisión:** NO implementar como estado
- **Razón:** 
  - Un comprobante con CAE es inmutable ante ARCA
  - La anulación se hace mediante NC/ND (comprobantes separados)
  - Permite manejo flexible de anulaciones parciales
  - Mantiene trazabilidad legal completa

### 2. Operaciones por Estado

| Estado    | Eliminar | Archivar | Enviar ARCA | Enviar Email | Crear NC/ND |
|-----------|----------|----------|-------------|--------------|-------------|
| BORRADOR  | ✓ Soft   | -        | ✓           | -            | -           |
| ERROR     | -        | ✓        | ✓ Reintentar| -            | -           |
| EMITIDA   | -        | -        | -           | ✓            | ✓           |
| ENVIADA   | -        | -        | -           | ✓ Reenviar   | ✓           |

**Notas importantes:**
- BORRADOR: Soft delete (IsDeleted = true)
- ERROR: Sistema de archivado (IsArchivado = true) - NO eliminar para auditoría
- EMITIDA/ENVIADA: Inmutables, solo se pueden crear NC/ND asociadas

### 3. Sistema de SituacionFiscal

Para indicar cuando un comprobante tiene NC/ND asociadas:

#### Nuevos Campos en Entidad Comprobante
```csharp
public class Comprobante : BaseEntity
{
    // ... campos existentes ...
    
    // Nuevos campos
    public decimal SaldoPendiente { get; set; }  // Total - TotalNC + TotalND
    public bool IsArchivado { get; set; }        // Para ERROR
    
    // Navegación (ya existe ComprobanteRelId pero necesita colecciones)
    public ICollection<Comprobante> NotasCredito { get; set; }
    public ICollection<Comprobante> NotasDebito { get; set; }
}
```

#### Nuevo DTO: SituacionFiscalDto
```csharp
public class SituacionFiscalDto
{
    public decimal TotalOriginal { get; set; }
    public decimal TotalNotasCredito { get; set; }
    public decimal TotalNotasDebito { get; set; }
    public decimal SaldoPendiente { get; set; }
    
    // Propiedades calculadas
    public bool EstaTotalmenteAnulada => SaldoPendiente == 0 && TotalNotasCredito > 0;
    public bool TieneAnulacionParcial => SaldoPendiente > 0 && SaldoPendiente < TotalOriginal;
    
    public List<NotaAsociadaDto> NotasCredito { get; set; }
    public List<NotaAsociadaDto> NotasDebito { get; set; }
}

public class NotaAsociadaDto
{
    public Guid Id { get; set; }
    public string NumeroFormateado { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }
    public TipoComprobante Tipo { get; set; }
}
```

#### Actualización en ComprobanteDto
```csharp
public class ComprobanteDto
{
    // ... campos existentes ...
    
    // Agregar
    public SituacionFiscalDto? SituacionFiscal { get; set; }
}
```

---

## 🏗️ PLAN DE IMPLEMENTACIÓN

### FASE 1: Base de Datos

#### 1.1 Agregar Campos a Tabla Comprobantes
```sql
ALTER TABLE Comprobantes 
ADD SaldoPendiente DECIMAL(15,2) NOT NULL DEFAULT 0;

ALTER TABLE Comprobantes 
ADD IsArchivado BIT NOT NULL DEFAULT 0;
```

#### 1.2 Actualizar SaldoPendiente Existentes
```sql
UPDATE Comprobantes
SET SaldoPendiente = Total
WHERE Estado IN ('EMITIDA', 'ENVIADA');
```

#### 1.3 Crear Índice para Búsquedas
```sql
CREATE INDEX IX_Comprobantes_SaldoPendiente 
ON Comprobantes(TenantId, SaldoPendiente) 
WHERE IsDeleted = 0;

CREATE INDEX IX_Comprobantes_IsArchivado 
ON Comprobantes(TenantId, IsArchivado, Estado) 
WHERE IsDeleted = 0;
```

#### 1.4 Migration Entity Framework
```csharp
// Crear migration
dotnet ef migrations add AgregarSituacionFiscalComprobantes --project src/HolBill.Infrastructure --startup-project src/HolBill.API

// Aplicar migration
dotnet ef database update --project src/HolBill.Infrastructure --startup-project src/HolBill.API
```

**Archivos a modificar:**
- Crear: `src/HolBill.Infrastructure/Persistence/Migrations/XXXXXX_AgregarSituacionFiscalComprobantes.cs`

### FASE 2: Backend - Domain Layer

#### 2.1 Actualizar Entidad Comprobante
**Archivo:** `src/HolBill.Domain/Entities/Comprobante.cs`

```csharp
public class Comprobante : BaseEntity, IAuditableEntity, ITenantEntity
{
    // ... propiedades existentes ...
    
    /// <summary>
    /// Saldo pendiente después de aplicar NC/ND
    /// </summary>
    public decimal SaldoPendiente { get; set; }
    
    /// <summary>
    /// Indica si el comprobante ERROR está archivado (oculto de lista principal)
    /// </summary>
    public bool IsArchivado { get; set; } = false;
    
    // Navegación a NC/ND asociadas (el comprobante original)
    public ICollection<Comprobante> NotasCredito { get; set; } = new List<Comprobante>();
    public ICollection<Comprobante> NotasDebito { get; set; } = new List<Comprobante>();
}
```

#### 2.2 Actualizar Configuration
**Archivo:** `src/HolBill.Infrastructure/Persistence/Configurations/ComprobanteConfiguration.cs`

```csharp
public void Configure(EntityTypeBuilder<Comprobante> builder)
{
    // ... configuración existente ...
    
    // Nuevos campos
    builder.Property(e => e.SaldoPendiente)
        .IsRequired()
        .HasPrecision(15, 2)
        .HasDefaultValue(0m);
    
    builder.Property(e => e.IsArchivado)
        .IsRequired()
        .HasDefaultValue(false);
    
    // Navegación a notas asociadas
    builder.HasMany(e => e.NotasCredito)
        .WithOne()
        .HasForeignKey(e => e.ComprobanteRelId)
        .OnDelete(DeleteBehavior.Restrict)
        .HasConstraintName("FK_Comprobantes_NotasCredito");
    
    builder.HasMany(e => e.NotasDebito)
        .WithOne()
        .HasForeignKey(e => e.ComprobanteRelId)
        .OnDelete(DeleteBehavior.Restrict)
        .HasConstraintName("FK_Comprobantes_NotasDebito");
    
    // Índices
    builder.HasIndex(e => new { e.TenantId, e.SaldoPendiente })
        .HasDatabaseName("IX_Comprobantes_SaldoPendiente");
    
    builder.HasIndex(e => new { e.TenantId, e.IsArchivado, e.Estado })
        .HasDatabaseName("IX_Comprobantes_IsArchivado");
}
```

### FASE 3: Backend - Application Layer

#### 3.1 Crear Nuevos DTOs
**Archivo:** `src/HolBill.Application/DTOs/Comprobantes/SituacionFiscalDto.cs` (NUEVO)

```csharp
namespace HolBill.Application.DTOs.Comprobantes;

/// <summary>
/// Información sobre la situación fiscal del comprobante (NC/ND aplicadas)
/// </summary>
public class SituacionFiscalDto
{
    public decimal TotalOriginal { get; set; }
    public decimal TotalNotasCredito { get; set; }
    public decimal TotalNotasDebito { get; set; }
    public decimal SaldoPendiente { get; set; }
    
    public bool EstaTotalmenteAnulada => SaldoPendiente == 0 && TotalNotasCredito > 0;
    public bool TieneAnulacionParcial => SaldoPendiente > 0 && SaldoPendiente < TotalOriginal;
    public bool TieneNotasAsociadas => NotasCredito.Any() || NotasDebito.Any();
    
    public List<NotaAsociadaDto> NotasCredito { get; set; } = new();
    public List<NotaAsociadaDto> NotasDebito { get; set; } = new();
}

public class NotaAsociadaDto
{
    public Guid Id { get; set; }
    public string TipoComprobante { get; set; } = null!;
    public string NumeroFormateado { get; set; } = null!;
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }
    public string? Observaciones { get; set; }
}
```

#### 3.2 Actualizar ComprobanteDto
**Archivo:** `src/HolBill.Application/DTOs/Comprobantes/ComprobanteDto.cs`

```csharp
public class ComprobanteDto
{
    // ... propiedades existentes ...
    
    /// <summary>
    /// Información de situación fiscal (NC/ND aplicadas)
    /// Solo se completa si el comprobante tiene notas asociadas
    /// </summary>
    public SituacionFiscalDto? SituacionFiscal { get; set; }
}
```

#### 3.3 Actualizar AutoMapper Profile
**Archivo:** `src/HolBill.Application/Mappings/MappingProfile.cs`

```csharp
// En el mapping de Comprobante → ComprobanteDto
CreateMap<Comprobante, ComprobanteDto>()
    // ... mappings existentes ...
    .ForMember(dest => dest.SituacionFiscal, opt => opt.Ignore()); // Se calcula en servicio
```

#### 3.4 Actualizar IComprobanteService
**Archivo:** `src/HolBill.Application/Interfaces/IComprobanteService.cs`

```csharp
public interface IComprobanteService
{
    // ... métodos existentes ...
    
    /// <summary>
    /// Elimina (soft delete) un comprobante en estado BORRADOR
    /// </summary>
    Task DeleteBorradorAsync(Guid id, CancellationToken ct = default);
    
    /// <summary>
    /// Archiva un comprobante en estado ERROR
    /// </summary>
    Task ArchivarErrorAsync(Guid id, CancellationToken ct = default);
    
    /// <summary>
    /// Calcula la situación fiscal de un comprobante (NC/ND aplicadas)
    /// </summary>
    Task<SituacionFiscalDto?> GetSituacionFiscalAsync(Guid comprobanteId, CancellationToken ct = default);
}
```

#### 3.5 Actualizar ComprobanteService
**Archivo:** `src/HolBill.Application/Services/Comprobantes/ComprobanteService.cs`

**Cambios necesarios:**

1. **Método GetByIdAsync** - Agregar cálculo de SituacionFiscal
2. **Método GetAllAsync** - Agregar filtro IsArchivado
3. **Nuevo método: DeleteBorradorAsync**
4. **Nuevo método: ArchivarErrorAsync**
5. **Nuevo método: GetSituacionFiscalAsync**
6. **Actualizar EmitirComprobanteAsync** - Inicializar SaldoPendiente = Total
7. **Actualizar lógica NC/ND** - Actualizar SaldoPendiente del comprobante relacionado

```csharp
// PSEUDOCÓDIGO de cambios principales:

public async Task<ComprobanteDto> GetByIdAsync(Guid id, CancellationToken ct)
{
    var comprobante = await _repository.GetByIdAsync(id, ct);
    // ... validaciones ...
    
    var dto = _mapper.Map<ComprobanteDto>(comprobante);
    
    // Calcular situación fiscal si tiene notas asociadas
    if (comprobante.ComprobanteRelId == null) // Es un comprobante original, no una NC/ND
    {
        dto.SituacionFiscal = await GetSituacionFiscalAsync(id, ct);
    }
    
    return dto;
}

public async Task<PagedResult<ComprobanteListDto>> GetAllAsync(
    ComprobanteFilterParams filters, 
    CancellationToken ct)
{
    var query = _repository.Query()
        .Where(c => c.TenantId == _currentUserService.TenantId)
        .Where(c => !c.IsDeleted);
    
    // Nuevo filtro: por defecto ocultar archivados
    if (!filters.IncluirArchivados)
    {
        query = query.Where(c => !c.IsArchivado);
    }
    
    // ... resto de filtros existentes ...
}

public async Task DeleteBorradorAsync(Guid id, CancellationToken ct)
{
    var comprobante = await _repository.GetByIdAsync(id, ct);
    
    if (comprobante.Estado != EstadoComprobante.BORRADOR)
        throw new BusinessException("Solo se pueden eliminar comprobantes en estado BORRADOR");
    
    comprobante.IsDeleted = true;
    await _repository.UpdateAsync(comprobante, ct);
}

public async Task ArchivarErrorAsync(Guid id, CancellationToken ct)
{
    var comprobante = await _repository.GetByIdAsync(id, ct);
    
    if (comprobante.Estado != EstadoComprobante.ERROR)
        throw new BusinessException("Solo se pueden archivar comprobantes en estado ERROR");
    
    comprobante.IsArchivado = true;
    await _repository.UpdateAsync(comprobante, ct);
}

public async Task<SituacionFiscalDto?> GetSituacionFiscalAsync(Guid comprobanteId, CancellationToken ct)
{
    var comprobante = await _repository.Query()
        .Include(c => c.NotasCredito)
        .Include(c => c.NotasDebito)
        .FirstOrDefaultAsync(c => c.Id == comprobanteId, ct);
    
    if (comprobante == null) return null;
    
    var notasCredito = comprobante.NotasCredito
        .Where(nc => nc.TipoComprobante.ToString().StartsWith("NC") && !nc.IsDeleted)
        .ToList();
    
    var notasDebito = comprobante.NotasDebito
        .Where(nd => nd.TipoComprobante.ToString().StartsWith("ND") && !nd.IsDeleted)
        .ToList();
    
    if (!notasCredito.Any() && !notasDebito.Any())
        return null;
    
    return new SituacionFiscalDto
    {
        TotalOriginal = comprobante.Total,
        TotalNotasCredito = notasCredito.Sum(nc => nc.Total),
        TotalNotasDebito = notasDebito.Sum(nd => nd.Total),
        SaldoPendiente = comprobante.SaldoPendiente,
        NotasCredito = _mapper.Map<List<NotaAsociadaDto>>(notasCredito),
        NotasDebito = _mapper.Map<List<NotaAsociadaDto>>(notasDebito)
    };
}

// Al emitir NC/ND, actualizar saldo del comprobante relacionado
private async Task ActualizarSaldoComprobanteRelacionadoAsync(
    Guid comprobanteRelId, 
    decimal monto, 
    bool esNotaCredito,
    CancellationToken ct)
{
    var comprobanteOriginal = await _repository.GetByIdAsync(comprobanteRelId, ct);
    
    if (esNotaCredito)
        comprobanteOriginal.SaldoPendiente -= monto;
    else
        comprobanteOriginal.SaldoPendiente += monto;
    
    await _repository.UpdateAsync(comprobanteOriginal, ct);
}
```

### FASE 4: Backend - API Layer

#### 4.1 Actualizar ComprobantesController
**Archivo:** `src/HolBill.API/Controllers/ComprobantesController.cs`

**Nuevos endpoints:**

```csharp
/// <summary>
/// Elimina (soft delete) un comprobante en estado BORRADOR
/// </summary>
[HttpDelete("{id:guid}")]
[Authorize(Roles = "OWNER,ADMIN,USER")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
public async Task<IActionResult> DeleteBorrador(Guid id, CancellationToken ct)
{
    await _comprobanteService.DeleteBorradorAsync(id, ct);
    return NoContent();
}

/// <summary>
/// Archiva un comprobante en estado ERROR (lo oculta de la lista principal)
/// </summary>
[HttpPut("{id:guid}/archivar")]
[Authorize(Roles = "OWNER,ADMIN,USER")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
public async Task<IActionResult> ArchivarError(Guid id, CancellationToken ct)
{
    await _comprobanteService.ArchivarErrorAsync(id, ct);
    return NoContent();
}

/// <summary>
/// Obtiene la situación fiscal de un comprobante (NC/ND aplicadas)
/// </summary>
[HttpGet("{id:guid}/situacion-fiscal")]
[Authorize(Roles = "OWNER,ADMIN,USER,READONLY")]
[ProducesResponseType(typeof(SituacionFiscalDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetSituacionFiscal(Guid id, CancellationToken ct)
{
    var situacion = await _comprobanteService.GetSituacionFiscalAsync(id, ct);
    
    if (situacion == null)
        return NoContent();
    
    return Ok(situacion);
}
```

#### 4.2 Actualizar Request de Filtros
**Archivo:** `src/HolBill.Application/DTOs/Comprobantes/ComprobanteFilterParams.cs`

```csharp
public class ComprobanteFilterParams
{
    // ... propiedades existentes ...
    
    /// <summary>
    /// Incluir comprobantes archivados (ERROR). Por defecto false.
    /// </summary>
    public bool IncluirArchivados { get; set; } = false;
    
    /// <summary>
    /// Filtrar solo comprobantes totalmente anulados (SaldoPendiente = 0 y tiene NC)
    /// </summary>
    public bool? SoloAnuladas { get; set; }
    
    /// <summary>
    /// Filtrar solo comprobantes con NC/ND (cualquier monto)
    /// </summary>
    public bool? SoloConNotasAsociadas { get; set; }
    
    /// <summary>
    /// Filtrar solo comprobantes vigentes (SaldoPendiente > 0)
    /// </summary>
    public bool? SoloVigentes { get; set; }
}
```

### FASE 5: Frontend - Models

#### 5.1 Actualizar Interfaces TypeScript
**Archivo:** `holbill-web/src/app/features/comprobantes/models/comprobante.model.ts`

```typescript
export interface Comprobante {
  // ... propiedades existentes ...
  
  // Nueva
  situacionFiscal?: SituacionFiscal;
}

export interface SituacionFiscal {
  totalOriginal: number;
  totalNotasCredito: number;
  totalNotasDebito: number;
  saldoPendiente: number;
  
  // Calculadas
  estaTotalmenteAnulada: boolean;
  tieneAnulacionParcial: boolean;
  tieneNotasAsociadas: boolean;
  
  notasCredito: NotaAsociada[];
  notasDebito: NotaAsociada[];
}

export interface NotaAsociada {
  id: string;
  tipoComprobante: TipoComprobante;
  numeroFormateado: string;
  fecha: string;
  total: number;
  observaciones?: string;
}

export interface ComprobanteFilterParams {
  // ... existentes ...
  
  incluirArchivados?: boolean;
  soloAnuladas?: boolean;
  soloConNotasAsociadas?: boolean;
  soloVigentes?: boolean;
}
```

### FASE 6: Frontend - Services

#### 6.1 Actualizar ComprobanteService
**Archivo:** `holbill-web/src/app/features/comprobantes/services/comprobante.service.ts`

```typescript
@Injectable({ providedIn: 'root' })
export class ComprobanteService {
  // ... código existente ...
  
  /**
   * Elimina (soft delete) un comprobante en estado BORRADOR
   */
  deleteBorrador(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
  
  /**
   * Archiva un comprobante en estado ERROR
   */
  archivarError(id: string): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}/archivar`, {});
  }
  
  /**
   * Obtiene la situación fiscal de un comprobante
   */
  getSituacionFiscal(id: string): Observable<SituacionFiscal | null> {
    return this.http.get<SituacionFiscal>(`${this.apiUrl}/${id}/situacion-fiscal`)
      .pipe(
        catchError(err => {
          if (err.status === 204) {
            return of(null);
          }
          throw err;
        })
      );
  }
}
```

### FASE 7: Frontend - Components

#### 7.1 Actualizar Lista de Comprobantes
**Archivo:** `holbill-web/src/app/features/comprobantes/components/comprobante-list/comprobante-list.component.ts`

**Cambios:**

1. Agregar toggle para mostrar/ocultar archivados
2. Agregar badges visuales para situación fiscal
3. Agregar acciones de Eliminar (BORRADOR) y Archivar (ERROR)

```typescript
// Agregar control
incluirArchivadosControl = new FormControl(false);

// Agregar a setupFilterListeners
this.incluirArchivadosControl.valueChanges.subscribe(() => this.loadComprobantes());

// Actualizar loadComprobantes
loadComprobantes(page = 1): void {
  const params = {
    // ... existentes ...
    incluirArchivados: this.incluirArchivadosControl.value || undefined
  };
  // ...
}

// Nuevos métodos
deleteBorrador(comprobante: ComprobanteList): void {
  if (comprobante.estado !== 'BORRADOR') return;
  
  const dialogRef = this.dialog.open(ConfirmDialogComponent, {
    data: {
      title: 'Eliminar Borrador',
      message: `¿Confirma eliminar el borrador ${comprobante.numeroFormateado}?`
    }
  });
  
  dialogRef.afterClosed().subscribe(confirmed => {
    if (confirmed) {
      this.comprobanteService.deleteBorrador(comprobante.id).subscribe({
        next: () => {
          this.snackBar.open('Borrador eliminado', 'Cerrar', { duration: 3000 });
          this.loadComprobantes();
        },
        error: (err) => {
          this.snackBar.open(err.error.message || 'Error al eliminar', 'Cerrar', { duration: 5000 });
        }
      });
    }
  });
}

archivarError(comprobante: ComprobanteList): void {
  if (comprobante.estado !== 'ERROR') return;
  
  this.comprobanteService.archivarError(comprobante.id).subscribe({
    next: () => {
      this.snackBar.open('Comprobante archivado', 'Cerrar', { duration: 3000 });
      this.loadComprobantes();
    },
    error: (err) => {
      this.snackBar.open(err.error.message || 'Error al archivar', 'Cerrar', { duration: 5000 });
    }
  });
}
```

#### 7.2 Actualizar Template de Lista
**Archivo:** `holbill-web/src/app/features/comprobantes/components/comprobante-list/comprobante-list.component.html`

```html
<!-- Agregar filtro de archivados -->
<mat-slide-toggle [formControl]="incluirArchivadosControl">
  Mostrar archivados
</mat-slide-toggle>

<!-- En la columna de estado, agregar badges -->
<ng-container matColumnDef="estado">
  <th mat-header-cell *matHeaderCellDef>Estado</th>
  <td mat-cell *matCellDef="let row">
    <div class="estado-wrapper">
      <!-- Estado principal -->
      <mat-chip [class]="'estado-' + row.estado.toLowerCase()">
        <mat-icon>{{ getEstadoIcon(row.estado) }}</mat-icon>
        {{ getEstadoLabel(row.estado) }}
      </mat-chip>
      
      <!-- Badge de anulación total -->
      <mat-chip *ngIf="row.situacionFiscal?.estaTotalmenteAnulada" 
                class="badge-anulada"
                matTooltip="Totalmente anulada con NC">
        <mat-icon>block</mat-icon>
        Anulada
      </mat-chip>
      
      <!-- Badge de anulación parcial -->
      <mat-chip *ngIf="row.situacionFiscal?.tieneAnulacionParcial" 
                class="badge-parcial"
                [matTooltip]="'Saldo pendiente: ' + (row.situacionFiscal.saldoPendiente | currency:'ARS')">
        <mat-icon>info</mat-icon>
        NC Parcial
      </mat-chip>
    </div>
  </td>
</ng-container>

<!-- Actualizar columna de acciones -->
<ng-container matColumnDef="acciones">
  <th mat-header-cell *matHeaderCellDef>Acciones</th>
  <td mat-cell *matCellDef="let row">
    <button mat-icon-button [matMenuTriggerFor]="menu">
      <mat-icon>more_vert</mat-icon>
    </button>
    <mat-menu #menu="matMenu">
      <button mat-menu-item (click)="verDetalle(row.id)">
        <mat-icon>visibility</mat-icon>
        Ver detalle
      </button>
      
      <!-- Eliminar BORRADOR -->
      <button mat-menu-item 
              *ngIf="row.estado === 'BORRADOR'"
              (click)="deleteBorrador(row)"
              class="delete-action">
        <mat-icon>delete</mat-icon>
        Eliminar
      </button>
      
      <!-- Archivar ERROR -->
      <button mat-menu-item 
              *ngIf="row.estado === 'ERROR'"
              (click)="archivarError(row)">
        <mat-icon>archive</mat-icon>
        Archivar
      </button>
      
      <!-- Enviar email EMITIDA/ENVIADA -->
      <button mat-menu-item 
              *ngIf="row.estado === 'EMITIDA' || row.estado === 'ENVIADA'"
              (click)="enviarEmail(row.id)">
        <mat-icon>email</mat-icon>
        {{ row.estado === 'EMITIDA' ? 'Enviar' : 'Reenviar' }} email
      </button>
      
      <!-- Crear NC/ND -->
      <button mat-menu-item 
              *ngIf="row.estado === 'EMITIDA' || row.estado === 'ENVIADA'"
              [matMenuTriggerFor]="notasMenu">
        <mat-icon>receipt</mat-icon>
        Crear NC/ND
      </button>
    </mat-menu>
    
    <mat-menu #notasMenu="matMenu">
      <button mat-menu-item (click)="crearNotaCredito(row.id)">
        <mat-icon>remove_circle</mat-icon>
        Nota de Crédito
      </button>
      <button mat-menu-item (click)="crearNotaDebito(row.id)">
        <mat-icon>add_circle</mat-icon>
        Nota de Débito
      </button>
    </mat-menu>
  </td>
</ng-container>
```

#### 7.3 Actualizar Vista Detalle
**Archivo:** `holbill-web/src/app/features/comprobantes/components/comprobante-detail/comprobante-detail.component.html`

```html
<!-- Agregar card de situación fiscal -->
<mat-card *ngIf="comprobante.situacionFiscal" class="situacion-fiscal-card">
  <mat-card-header>
    <mat-card-title>
      <mat-icon>account_balance</mat-icon>
      Situación Fiscal
    </mat-card-title>
  </mat-card-header>
  
  <mat-card-content>
    <!-- Resumen -->
    <div class="resumen-fiscal">
      <div class="item">
        <span class="label">Total Original:</span>
        <span class="valor">{{ comprobante.total | currency:'ARS' }}</span>
      </div>
      
      <div class="item descuento" *ngIf="comprobante.situacionFiscal.totalNotasCredito > 0">
        <span class="label">Notas de Crédito:</span>
        <span class="valor">-{{ comprobante.situacionFiscal.totalNotasCredito | currency:'ARS' }}</span>
      </div>
      
      <div class="item cargo" *ngIf="comprobante.situacionFiscal.totalNotasDebito > 0">
        <span class="label">Notas de Débito:</span>
        <span class="valor">+{{ comprobante.situacionFiscal.totalNotasDebito | currency:'ARS' }}</span>
      </div>
      
      <mat-divider></mat-divider>
      
      <div class="item total">
        <span class="label">Saldo Pendiente:</span>
        <span class="valor destacado" 
              [class.anulada]="comprobante.situacionFiscal.estaTotalmenteAnulada">
          {{ comprobante.situacionFiscal.saldoPendiente | currency:'ARS' }}
        </span>
      </div>
      
      <!-- Badge si está anulada totalmente -->
      <div *ngIf="comprobante.situacionFiscal.estaTotalmenteAnulada" class="badge-anulada-total">
        <mat-icon>check_circle</mat-icon>
        Comprobante totalmente anulado
      </div>
    </div>
    
    <!-- Lista de NC/ND -->
    <div class="notas-asociadas" *ngIf="comprobante.situacionFiscal.tieneNotasAsociadas">
      <h4>Comprobantes Relacionados</h4>
      
      <!-- Notas de Crédito -->
      <mat-list *ngIf="comprobante.situacionFiscal.notasCredito.length > 0">
        <h5>Notas de Crédito:</h5>
        <mat-list-item *ngFor="let nota of comprobante.situacionFiscal.notasCredito">
          <mat-icon matListItemIcon class="icon-nc">remove_circle</mat-icon>
          <div matListItemTitle>
            <a [routerLink]="['/comprobantes', nota.id]">
              {{ nota.numeroFormateado }}
            </a>
          </div>
          <div matListItemLine>{{ nota.fecha | date:'dd/MM/yyyy' }}</div>
          <div matListItemLine *ngIf="nota.observaciones">{{ nota.observaciones }}</div>
          <span matListItemMeta class="monto-nc">-{{ nota.total | currency:'ARS' }}</span>
        </mat-list-item>
      </mat-list>
      
      <!-- Notas de Débito -->
      <mat-list *ngIf="comprobante.situacionFiscal.notasDebito.length > 0">
        <h5>Notas de Débito:</h5>
        <mat-list-item *ngFor="let nota of comprobante.situacionFiscal.notasDebito">
          <mat-icon matListItemIcon class="icon-nd">add_circle</mat-icon>
          <div matListItemTitle>
            <a [routerLink]="['/comprobantes', nota.id]">
              {{ nota.numeroFormateado }}
            </a>
          </div>
          <div matListItemLine>{{ nota.fecha | date:'dd/MM/yyyy' }}</div>
          <div matListItemLine *ngIf="nota.observaciones">{{ nota.observaciones }}</div>
          <span matListItemMeta class="monto-nd">+{{ nota.total | currency:'ARS' }}</span>
        </mat-list-item>
      </mat-list>
    </div>
  </mat-card-content>
</mat-card>
```

#### 7.4 Agregar Estilos
**Archivo:** `holbill-web/src/app/features/comprobantes/components/comprobante-detail/comprobante-detail.component.scss`

```scss
.situacion-fiscal-card {
  margin-top: 1rem;
  
  .resumen-fiscal {
    .item {
      display: flex;
      justify-content: space-between;
      padding: 0.5rem 0;
      
      .label {
        font-weight: 500;
        color: #666;
      }
      
      .valor {
        font-weight: 600;
        
        &.destacado {
          font-size: 1.2rem;
          color: #1976d2;
          
          &.anulada {
            color: #f44336;
            text-decoration: line-through;
          }
        }
      }
      
      &.descuento .valor {
        color: #f44336;
      }
      
      &.cargo .valor {
        color: #4caf50;
      }
    }
    
    mat-divider {
      margin: 1rem 0;
    }
  }
  
  .badge-anulada-total {
    display: flex;
    align-items: center;
    gap: 0.5rem;
    padding: 0.75rem;
    background: #ffebee;
    border-radius: 4px;
    margin-top: 1rem;
    color: #c62828;
    font-weight: 500;
  }
  
  .notas-asociadas {
    margin-top: 2rem;
    
    h4, h5 {
      color: #666;
      margin: 1rem 0 0.5rem 0;
    }
    
    .icon-nc {
      color: #f44336;
    }
    
    .icon-nd {
      color: #4caf50;
    }
    
    .monto-nc {
      color: #f44336;
      font-weight: 600;
    }
    
    .monto-nd {
      color: #4caf50;
      font-weight: 600;
    }
    
    a {
      color: #1976d2;
      text-decoration: none;
      
      &:hover {
        text-decoration: underline;
      }
    }
  }
}

// Badges en lista
.estado-wrapper {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
  
  .badge-anulada {
    background: #ffebee;
    color: #c62828;
    font-size: 0.75rem;
  }
  
  .badge-parcial {
    background: #fff3e0;
    color: #e65100;
    font-size: 0.75rem;
  }
}
```

---

## ✅ CHECKLIST DE VERIFICACIÓN

### Backend

- [ ] Migration creada y aplicada
- [ ] Entidad Comprobante actualizada
- [ ] Configuration actualizada con navegación
- [ ] Nuevos DTOs creados (SituacionFiscalDto, NotaAsociadaDto)
- [ ] ComprobanteDto actualizado
- [ ] AutoMapper actualizado
- [ ] IComprobanteService actualizado
- [ ] ComprobanteService - GetByIdAsync actualizado
- [ ] ComprobanteService - GetAllAsync actualizado (filtro archivados)
- [ ] ComprobanteService - DeleteBorradorAsync implementado
- [ ] ComprobanteService - ArchivarErrorAsync implementado
- [ ] ComprobanteService - GetSituacionFiscalAsync implementado
- [ ] ComprobanteService - EmitirComprobanteAsync actualizado (SaldoPendiente)
- [ ] ComprobanteService - Lógica NC/ND actualiza SaldoPendiente
- [ ] Controller - Endpoint DELETE implementado
- [ ] Controller - Endpoint Archivar implementado
- [ ] Controller - Endpoint SituacionFiscal implementado
- [ ] Compilación exitosa
- [ ] Tests unitarios actualizados

### Frontend

- [ ] Interfaces TypeScript actualizadas
- [ ] ComprobanteService - deleteBorrador implementado
- [ ] ComprobanteService - archivarError implementado
- [ ] ComprobanteService - getSituacionFiscal implementado
- [ ] Lista - Filtro archivados implementado
- [ ] Lista - Badges situación fiscal implementados
- [ ] Lista - Acciones Eliminar/Archivar implementadas
- [ ] Detalle - Card situación fiscal implementada
- [ ] Detalle - Lista NC/ND implementada
- [ ] Estilos CSS actualizados
- [ ] Compilación exitosa
- [ ] No hay errores de TypeScript

### Testing

- [ ] Crear borrador y eliminarlo
- [ ] Crear comprobante con error y archivarlo
- [ ] Emitir factura, crear NC parcial, verificar saldo
- [ ] Emitir factura, crear NC total, verificar saldo = 0
- [ ] Verificar badges en lista
- [ ] Verificar card situación fiscal en detalle
- [ ] Verificar navegación a NC/ND desde detalle
- [ ] Filtro "incluir archivados" funciona
- [ ] Permisos por rol funcionan correctamente

---

## 🔧 COMANDOS ÚTILES PARA CLAUDE CODE

```bash
# Análisis inicial
/ask "Lee holbill-codigo.txt y familiarízate con la arquitectura actual"

# Generar plan detallado
/ask "Genera un plan paso a paso para implementar los cambios descritos en holbill-contexto-migracion.md"

# Fase 1: Base de Datos
/generate "Crea la migration de Entity Framework para agregar SaldoPendiente e IsArchivado según el contexto"

/ask "Ejecuta: dotnet ef migrations add AgregarSituacionFiscalComprobantes --project src/HolBill.Infrastructure --startup-project src/HolBill.API"

# Fase 2-3: Backend Domain y Application
/generate "Actualiza la entidad Comprobante, Configuration, DTOs y Service según el plan"

# Compilar y verificar
/ask "Compila el proyecto backend y muestra los errores si hay"

# Fase 4: Frontend
/generate "Actualiza los models, services y components de Angular según el plan"

# Verificación final
/test "Verifica que todo compile sin errores"

# Si hay errores
/ask "Analiza los errores de compilación y corrígelos uno por uno"
```

---

## 📝 NOTAS IMPORTANTES

1. **Orden de implementación**: Seguir el orden de fases es crítico. No saltar pasos.

2. **SaldoPendiente**: 
   - Inicializar con Total al emitir
   - Actualizar al crear NC (resta) o ND (suma)
   - NUNCA modificar Total original

3. **Navegación NC/ND**:
   - `NotasCredito` y `NotasDebito` son colecciones del comprobante ORIGINAL
   - Una NC tiene `ComprobanteRelId` apuntando al original
   - El original tiene la colección de NC/ND

4. **IsArchivado vs IsDeleted**:
   - `IsDeleted`: Solo para BORRADOR (soft delete real)
   - `IsArchivado`: Solo para ERROR (ocultar de lista, mantener en BD)

5. **Frontend Performance**:
   - SituacionFiscal se calcula en backend, no en frontend
   - Cache de 30s para situación fiscal si es necesario
   - Paginación para lista de comprobantes

6. **Seguridad**:
   - Validar permisos en cada endpoint
   - BORRADOR: Solo creator puede eliminar (opcional)
   - ERROR: Solo ADMIN puede archivar (opcional)

---

## 🔗 RECURSOS

- **Documentación Proyecto**: Ver archivos en `/mnt/project/`
- **Código Fuente**: Ver `holbill-codigo.txt` actualizado
- **API Spec**: `HolBill_Especificacion_APIs_v1_0.docx`
- **Design Backend**: `HolBill_Diseno_Tecnico_Backend_v1_0.docx`
- **Design Frontend**: `HolBill_Diseno_Tecnico_Frontend_v1_0.docx`

---

## 🎯 PRÓXIMOS PASOS EN CLAUDE CODE

1. **Iniciar sesión**: `claude config`
2. **Navegar al proyecto**: `cd C:\Users\pholz\source\holsoft\repos\holbill`
3. **Iniciar Claude Code**: `claude`
4. **Primer comando**: `/ask "Lee holbill-contexto-migracion.md y holbill-codigo.txt para entender el contexto completo"`
5. **Segundo comando**: `/ask "Genera un plan de implementación detallado con estimación de archivos a modificar"`
6. **Implementar**: Seguir el plan fase por fase

---

**Fin del documento de contexto**

---

*Generado el 29 de enero de 2026 desde conversación en Claude.ai Web*
*Preparado para migración a Claude Code*
