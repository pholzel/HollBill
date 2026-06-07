# DEBUG: FacturaId no se actualiza en remitos

## Estado actual del problema
Cuando se crea una factura desde remitos, el campo `FacturaId` NO se está actualizando en la base de datos.

## Código actual (ComprobanteService.FacturarRemitosAsync)

### Líneas 901-915: Carga de remitos
```csharp
var remitos = new List<Comprobante>();
foreach (var remitoId in remitoIds)
{
    var remito = await _unitOfWork.Comprobantes.GetWithDetallesAsync(remitoId, ct);
    // ... validaciones ...
    remitos.Add(remito);
}
```
**Nota:** Los objetos se obtienen con `GetWithDetallesAsync` y se agregan a una lista local.

### Líneas 1001-1006: Asignación de FacturaId
```csharp
// Asociar remitos a la factura
foreach (var remito in remitos)
{
    remito.FacturaId = factura.Id;
}
```
**Nota:** Se modifica el campo `FacturaId` directamente en los objetos en memoria.

### Línea 1019: SaveChanges
```csharp
await _unitOfWork.SaveChangesAsync(ct);
```
**Nota:** Debería persistir todos los cambios detectados por EF.

## Hipótesis de por qué falla

### Hipótesis 1: Change Tracking no está activo
- Los objetos se obtienen con `GetWithDetallesAsync`
- **VERIFICAR:** ¿El método usa `.AsNoTracking()`?
- **Archivo:** `ComprobanteRepository.cs`, método `GetWithDetallesAsync`

### Hipótesis 2: Contexto diferente
- Los remitos se cargan en un contexto
- La factura se guarda en otro contexto
- **VERIFICAR:** ¿Se está usando el mismo DbContext para todo?

### Hipótesis 3: La navegación Detalles interfiere
- Al hacer `Include(c => c.Detalles)`, EF podría no detectar cambios en la entidad principal
- **VERIFICAR:** Probar sin el Include de detalles

### Hipótesis 4: SaveChanges no se ejecuta
- Hay un catch que podría estar silenciando errores
- **VERIFICAR:** Logs en la línea 1023

## Pasos de depuración para mañana

### 1. Agregar logging exhaustivo
```csharp
// ANTES de modificar FacturaId
_logger.LogInformation("ANTES: Remito {RemitoId} tiene FacturaId = {FacturaId}",
    remito.Id, remito.FacturaId);

// DESPUÉS de modificar FacturaId
foreach (var remito in remitos)
{
    _logger.LogInformation("Asignando FacturaId {FacturaId} a Remito {RemitoId}",
        factura.Id, remito.Id);
    remito.FacturaId = factura.Id;
}

// VERIFICAR estado de tracking
foreach (var remito in remitos)
{
    var entry = _unitOfWork.GetEntry(remito); // Necesitaríamos agregar este método
    _logger.LogInformation("Remito {RemitoId} State: {State}, FacturaId IsModified: {Modified}",
        remito.Id, entry.State, entry.Property(nameof(remito.FacturaId)).IsModified);
}

// DESPUÉS de SaveChanges
_logger.LogInformation("SaveChanges ejecutado. Total cambios guardados: {Count}",
    changeCount);
```

### 2. Verificar GetWithDetallesAsync
**Archivo:** `ComprobanteRepository.cs` línea ~19-27
```csharp
public async Task<Comprobante?> GetWithDetallesAsync(Guid id, CancellationToken ct = default)
{
    return await _dbSet
        .Include(c => c.Detalles.OrderBy(d => d.Orden))
        .Include(c => c.PuntoVenta)
        .Include(c => c.Moneda)
        .Include(c => c.Cliente)
        .FirstOrDefaultAsync(c => c.Id == id, ct);
}
```
**VERIFICAR:** ¿Hay `.AsNoTracking()` en algún lugar?

### 3. Prueba simple directa
En el controlador o en un endpoint de prueba:
```csharp
// Cargar un remito
var remito = await _unitOfWork.Comprobantes.GetWithDetallesAsync(remitoId);

// Modificar FacturaId
remito.FacturaId = Guid.NewGuid();

// Guardar
await _unitOfWork.SaveChangesAsync();

// Recargar y verificar
var remitoActualizado = await _unitOfWork.Comprobantes.GetByIdAsync(remitoId);
return remitoActualizado.FacturaId; // ¿Se guardó?
```

### 4. Verificar configuración de FacturaId en Entity
**Archivo:** `ComprobanteConfiguration.cs` líneas 149-153
```csharp
builder.HasOne(e => e.Factura)
    .WithMany(c => c.RemitosFacturados)
    .HasForeignKey(e => e.FacturaId)
    .OnDelete(DeleteBehavior.SetNull);
```
**VERIFICAR:** ¿Hay alguna configuración que impida la actualización?

### 5. Verificar que no hay filtros globales
**Archivo:** `HolBillDbContext.cs`
**VERIFICAR:** ¿Hay algún filtro global que afecte las actualizaciones?

### 6. SQL Profiler / Logging
Activar logging de SQL de Entity Framework:
```json
// appsettings.Development.json
"Logging": {
  "LogLevel": {
    "Microsoft.EntityFrameworkCore.Database.Command": "Information"
  }
}
```
**BUSCAR:** Debe aparecer un UPDATE de Comprobantes con SET FacturaId

## Soluciones alternativas si nada funciona

### Opción A: ExecuteUpdate (EF Core 7+)
```csharp
await _context.Comprobantes
    .Where(c => remitoIds.Contains(c.Id))
    .ExecuteUpdateAsync(s => s
        .SetProperty(c => c.FacturaId, factura.Id)
        .SetProperty(c => c.UpdatedAt, DateTime.UtcNow));
```

### Opción B: Dapper (sin EF)
```csharp
using (var connection = new NpgsqlConnection(connectionString))
{
    await connection.ExecuteAsync(
        @"UPDATE ""Comprobantes""
          SET ""FacturaId"" = @FacturaId, ""UpdatedAt"" = @UpdatedAt
          WHERE ""Id"" = ANY(@Ids)",
        new { FacturaId = factura.Id, UpdatedAt = DateTime.UtcNow, Ids = remitoIds.ToArray() });
}
```

### Opción C: Reload entities
```csharp
// Después de GetWithDetallesAsync, hacer un reload sin includes
foreach (var remitoId in remitoIds)
{
    var remito = await _context.Comprobantes.FindAsync(remitoId);
    if (remito != null)
    {
        remito.FacturaId = factura.Id;
    }
}
```

## Checklist mañana
- [ ] Agregar logging exhaustivo
- [ ] Verificar logs del backend cuando se crea la factura
- [ ] Verificar GetWithDetallesAsync no tiene AsNoTracking
- [ ] Ver logs de SQL (debe haber UPDATE con FacturaId)
- [ ] Verificar que SaveChanges se ejecuta (no hay excepción)
- [ ] Probar endpoint simple de prueba
- [ ] Si todo falla, probar ExecuteUpdate (Opción A)
