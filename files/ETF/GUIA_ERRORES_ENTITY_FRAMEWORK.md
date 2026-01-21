# 🔧 SOLUCIÓN COMPLETA: ERRORES DE LONGITUD EN ENTITY FRAMEWORK

## 📋 Problema

Entity Framework da error de "longitud excedida" pero no indica qué campo.

## ✅ Solución en 5 Pasos

---

## PASO 1: Configurar Longitudes Explícitas en las Entidades

### 1.1 Crear Configuración Fluent API

**Ubicación:** `HolBill.Infrastructure/Persistence/Configurations/ClienteConfiguration.cs`

```csharp
// Copiar contenido de: ClienteConfiguration.cs
```

**Longitudes definidas:**
- `Id`: 50
- `TipoDocumento`: 20
- `NumeroDocumento`: 20
- `RazonSocial`: 200
- `NombreFantasia`: 200
- `CondicionIva`: 20
- `Domicilio`: 300
- `Localidad`: 100
- `Provincia`: 100
- `CodigoPostal`: 20
- `Email`: 150
- `Telefono`: 50
- `Notas`: 1000
- `TenantId`: 50

### 1.2 Aplicar Configuración en DbContext

**Ubicación:** `HolBill.Infrastructure/Persistence/ApplicationDbContext.cs`

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // Aplicar configuración de Cliente
    modelBuilder.ApplyConfiguration(new ClienteConfiguration());
    
    // O aplicar todas las configuraciones del assembly
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
}
```

---

## PASO 2: Habilitar Logging Detallado

### 2.1 Actualizar DbContext con Logging

**En ApplicationDbContext.cs:**

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    base.OnConfiguring(optionsBuilder);

    #if DEBUG
    optionsBuilder
        .EnableSensitiveDataLogging()  // Muestra valores de parámetros
        .EnableDetailedErrors()        // Errores detallados
        .LogTo(Console.WriteLine, LogLevel.Information);
    #endif
}

public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    try
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
    catch (DbUpdateException ex)
    {
        // Log detallado
        Console.WriteLine($"ERROR: {ex.Message}");
        Console.WriteLine($"Inner: {ex.InnerException?.Message}");
        
        foreach (var entry in ex.Entries)
        {
            Console.WriteLine($"Entidad: {entry.Entity.GetType().Name}");
            foreach (var prop in entry.CurrentValues.Properties)
            {
                var value = entry.CurrentValues[prop];
                var maxLen = prop.GetMaxLength();
                var actualLen = value?.ToString()?.Length ?? 0;
                
                Console.WriteLine($"  {prop.Name}: {value} (Longitud: {actualLen}, Máximo: {maxLen})");
                
                if (maxLen.HasValue && actualLen > maxLen.Value)
                {
                    Console.WriteLine($"  ⚠️ {prop.Name} EXCEDE LA LONGITUD MÁXIMA!");
                }
            }
        }
        
        throw;
    }
}
```

### 2.2 Habilitar Logging en appsettings.Development.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

---

## PASO 3: Agregar Validaciones FluentValidation

### 3.1 Instalar FluentValidation (si no está)

```bash
dotnet add package FluentValidation
dotnet add package FluentValidation.DependencyInjectionExtensions
```

### 3.2 Crear Validadores

**Ubicación:** `HolBill.Application/Features/Clientes/Validators/CreateClienteValidator.cs`

```csharp
// Copiar contenido de: ClienteValidators.cs
```

### 3.3 Registrar Validadores en DI

**En Program.cs o DependencyInjection.cs:**

```csharp
services.AddValidatorsFromAssemblyContaining<CreateClienteValidator>();

// Agregar al pipeline de MediatR
services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(CreateClienteCommand).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});
```

---

## PASO 4: Middleware para Errores Detallados

### 4.1 Crear Middleware

**Ubicación:** `HolBill.Api/Middleware/DatabaseErrorHandlingMiddleware.cs`

```csharp
// Copiar contenido de: DatabaseErrorHandlingMiddleware.cs
```

### 4.2 Registrar en Program.cs

```csharp
// Después de app.UseRouting()
app.UseMiddleware<DatabaseErrorHandlingMiddleware>();

// O usando extension method:
app.UseDatabaseErrorHandling();
```

---

## PASO 5: Crear Migración y Actualizar BD

### 5.1 Crear Nueva Migración

```bash
cd HolBill.Infrastructure

dotnet ef migrations add UpdateClienteLengths --startup-project ../HolBill.Api --context ApplicationDbContext

# Ver SQL que se ejecutará
dotnet ef migrations script UpdateClienteLengths --startup-project ../HolBill.Api
```

### 5.2 Aplicar Migración

```bash
# Opción 1: Desde línea de comandos
dotnet ef database update --startup-project ../HolBill.Api

# Opción 2: Al iniciar la app (Program.cs)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
}
```

---

## 🐛 DEBUGGING EN TIEMPO REAL

### Ver el SQL Generado

```csharp
// En cualquier query
var clientes = await _context.Clientes.ToListAsync();

// En la consola verás algo como:
// Executed DbCommand (2ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
// SELECT [c].[Id], [c].[RazonSocial], ... FROM [Clientes] AS [c]
```

### Inspeccionar Antes de Guardar

```csharp
// Antes de SaveChangesAsync
var entries = _context.ChangeTracker.Entries();
foreach (var entry in entries)
{
    _logger.LogInformation($"Estado: {entry.State}, Entidad: {entry.Entity.GetType().Name}");
    
    foreach (var prop in entry.CurrentValues.Properties)
    {
        var value = entry.CurrentValues[prop];
        var maxLength = prop.GetMaxLength();
        
        _logger.LogInformation($"{prop.Name}: {value} (Max: {maxLength})");
    }
}

await _context.SaveChangesAsync();
```

---

## 📊 EJEMPLO DE OUTPUT CON LOGGING

Cuando falle, verás en la consola:

```
ERROR: An error occurred while saving the entity changes.
Inner: String or binary data would be truncated in table 'HolBill.dbo.Clientes', column 'RazonSocial'.

Entidad: Cliente
  Id: abc123 (Longitud: 6, Máximo: 50)
  TipoDocumento: CUIT (Longitud: 4, Máximo: 20)
  NumeroDocumento: 20-12345678-9 (Longitud: 13, Máximo: 20)
  RazonSocial: Esta es una razón social extremadamente larga que supera... (Longitud: 250, Máximo: 200)
  ⚠️ RazonSocial EXCEDE LA LONGITUD MÁXIMA!
  CondicionIva: RI (Longitud: 2, Máximo: 20)
  Email: test@test.com (Longitud: 13, Máximo: 150)
```

**¡Ahora sabes exactamente qué campo es el problema!**

---

## 🎯 SOLUCIÓN AL PROBLEMA INMEDIATO

### Para CondicionIva en el Frontend

**Problema:** El selector estaba enviando la descripción en lugar del código.

**Solución en register.component.ts:**

```typescript
// MAL - Envía "Responsable Inscripto"
condicionIva: ['', Validators.required]

// BIEN - Envía "RI"
condicionIva: ['RESPONSABLE_INSCRIPTO', Validators.required]

// Opciones del selector
<mat-option value="RESPONSABLE_INSCRIPTO">Responsable Inscripto</mat-option>
<mat-option value="MONOTRIBUTO">Monotributo</mat-option>
<mat-option value="EXENTO">Exento</mat-option>
<mat-option value="NO_RESPONSABLE">No Responsable</mat-option>
<mat-option value="CONSUMIDOR_FINAL">Consumidor Final</mat-option>
```

**O mejor aún, usar los códigos cortos:**

```typescript
<mat-option value="RI">Responsable Inscripto</mat-option>
<mat-option value="MT">Monotributo</mat-option>
<mat-option value="EX">Exento</mat-option>
<mat-option value="CF">Consumidor Final</mat-option>
<mat-option value="NI">No Inscripto</mat-option>
```

---

## ✅ CHECKLIST DE IMPLEMENTACIÓN

### Backend
- [ ] Crear ClienteConfiguration.cs
- [ ] Actualizar ApplicationDbContext con OnConfiguring
- [ ] Actualizar ApplicationDbContext con SaveChangesAsync mejorado
- [ ] Crear CreateClienteValidator.cs
- [ ] Crear UpdateClienteValidator.cs
- [ ] Registrar validadores en DI
- [ ] Crear DatabaseErrorHandlingMiddleware.cs
- [ ] Registrar middleware en Program.cs
- [ ] Habilitar logging en appsettings.Development.json
- [ ] Crear migración
- [ ] Aplicar migración a BD

### Frontend
- [ ] Verificar que mat-select use value (no label)
- [ ] Usar códigos cortos (RI, MT, EX, CF, NI)
- [ ] Agregar validación de longitud en formularios
- [ ] Mostrar contador de caracteres en campos largos

---

## 🎓 MEJORES PRÁCTICAS

### 1. Siempre Definir Longitudes Explícitas

```csharp
// ❌ MAL
public string RazonSocial { get; set; }

// ✅ BIEN
builder.Property(c => c.RazonSocial)
    .IsRequired()
    .HasMaxLength(200);
```

### 2. Validar en Múltiples Capas

- **Frontend:** Angular validators
- **API:** FluentValidation
- **Base de Datos:** Restricciones de columna

### 3. Logging Siempre Habilitado en Development

```csharp
#if DEBUG
optionsBuilder.EnableSensitiveDataLogging();
optionsBuilder.EnableDetailedErrors();
#endif
```

### 4. Usar Enums para Valores Limitados

```csharp
public enum CondicionIva
{
    RI,  // Responsable Inscripto
    MT,  // Monotributo
    EX,  // Exento
    CF,  // Consumidor Final
    NI   // No Inscripto
}
```

---

## 🆘 TROUBLESHOOTING

### Error: "String or binary data would be truncated"

1. Habilita logging detallado
2. Ejecuta la operación de nuevo
3. Lee la consola para ver qué campo excede
4. Ajusta la longitud en la configuración
5. Crea migración y actualiza BD

### Error: "Duplicate key"

El campo ya existe. Verifica índices únicos:

```csharp
builder.HasIndex(c => new { c.TenantId, c.NumeroDocumento })
    .IsUnique();
```

### Error: "Foreign key constraint"

Estás referenciando un registro que no existe:

```csharp
builder.HasOne(c => c.Tenant)
    .WithMany()
    .HasForeignKey(c => c.TenantId)
    .OnDelete(DeleteBehavior.Restrict);
```

---

## 📝 RESUMEN

Con estos cambios tendrás:

✅ Longitudes explícitas en todas las columnas
✅ Logging detallado de queries SQL
✅ Información exacta de qué campo falla
✅ Validaciones en múltiples capas
✅ Mensajes de error descriptivos
✅ Middleware que captura y explica errores
✅ Migraciones limpias y controladas

**¡Nunca más un error de longitud sin saber qué campo es!** 🎉
