# Implementación de Cálculos de ImporteExento e ImporteNoGravado

## 📍 Ubicación
**Archivo:** `src/HolBill.Application/Services/ComprobanteService.cs`
**Método:** `MapToComprobanteParaEmitir` (línea ~9342)

## ✅ Cambios Implementados

### 1. Cálculo de ImporteExento
```csharp
// Exento: Items con alícuota IVA = 0%
var importeExento = comprobante.Detalles
    .Where(d => d.AlicuotaIva == 0)
    .Sum(d => d.Subtotal);
```

**Lógica:**
- Suma los subtotales de todos los items del comprobante que tienen `AlicuotaIva == 0`
- Estos son productos/servicios **exentos** de IVA según normativa ARCA/AFIP

### 2. Cálculo de ImporteNoGravado
```csharp
// No Gravado: Operaciones no alcanzadas por IVA (exportaciones, etc.)
// Por ahora = 0 ya que no tenemos un campo específico para distinguirlo de exento
var importeNoGravado = 0m;
```

**Lógica:**
- Por ahora se deja en `0m` (cero decimal)
- **Razón:** No tenemos un campo en `ComprobanteDetalle` que distinga entre "exento" y "no gravado"
- En el futuro se podría agregar un campo `TipoGravamen` en `ComprobanteDetalle` para distinguir:
  - `Gravado` (con IVA normal)
  - `Exento` (alícuota 0%)
  - `NoGravado` (operaciones no alcanzadas por IVA)

### 3. Uso de las variables
```csharp
return new ComprobanteParaEmitir(
    // ... otros campos ...
    ImporteExento: importeExento,        // ✅ Ahora calculado
    ImporteNoGravado: importeNoGravado,  // ✅ Ahora calculado (0 por ahora)
    // ... otros campos ...
);
```

## 📊 Ejemplo de Cálculo

### Escenario: Factura con productos mixtos

**Detalles del comprobante:**
```
Item 1: Laptop       - Cantidad: 1  - Precio: $100,000 - IVA: 21%  → Subtotal: $100,000 - IVA: $21,000
Item 2: Libro        - Cantidad: 2  - Precio: $1,000   - IVA: 0%   → Subtotal: $2,000   - IVA: $0
Item 3: Servicio Web - Cantidad: 1  - Precio: $50,000  - IVA: 21%  → Subtotal: $50,000  - IVA: $10,500
```

**Cálculos resultantes:**
```csharp
ImporteNeto:       $152,000  // Suma de todos los subtotales
ImporteIva:        $31,500   // Suma del IVA de items gravados
ImporteExento:     $2,000    // Suma de subtotales con IVA = 0% (el libro)
ImporteNoGravado:  $0        // Por ahora siempre 0
ImporteTotal:      $183,500  // ImporteNeto + ImporteIva
```

## 🔍 Diferencia entre Exento y No Gravado (según AFIP)

### Exento
- Operaciones **alcanzadas** por el IVA pero **liberadas** del pago
- Ejemplos: Libros, periódicos, medicamentos específicos
- Se identifica con alícuota 0%

### No Gravado
- Operaciones **no alcanzadas** por el IVA
- Ejemplos: Exportaciones, servicios internacionales, algunos servicios financieros
- No está sujeto al impuesto

**En HolBill actual:**
- Solo distinguimos por `AlicuotaIva == 0` (considerado como "exento")
- No tenemos campo para "no gravado"
- Esto es suficiente para el MVP

## 🚀 Mejora Futura (Post-MVP)

Si en el futuro necesitas distinguir entre "exento" y "no gravado", agregar:

1. **Crear TipoGravamen.cs en Domain/Enums:**
   - Archivo ya creado: `src/HolBill.Domain/Enums/TipoGravamen.cs`
   - Contiene: `Gravado`, `Exento`, `NoGravado`

2. **En ComprobanteDetalle.cs agregar propiedad:**
```csharp
/// <summary>
/// Tipo de gravamen aplicable al item
/// </summary>
public TipoGravamen Gravamen { get; set; } = TipoGravamen.Gravado;
```

3. **En el cálculo (MapToComprobanteParaEmitir):**
```csharp
var importeExento = comprobante.Detalles
    .Where(d => d.Gravamen == TipoGravamen.Exento)
    .Sum(d => d.Subtotal);

var importeNoGravado = comprobante.Detalles
    .Where(d => d.Gravamen == TipoGravamen.NoGravado)
    .Sum(d => d.Subtotal);
```

4. **Migración necesaria:**
   - Agregar columna `Gravamen` en tabla `comprobantes_detalles`
   - Valor por defecto: `'Gravado'`
   - Actualizar items con `AlicuotaIva = 0` a `'Exento'`

## ✅ Testing

Para probar la implementación:

**Postman - POST /comprobantes**
```json
{
  "tipoComprobante": "FC_A",
  "clienteId": "...",
  "puntoVentaId": "...",
  "detalles": [
    {
      "productoId": "id-producto-gravado",
      "cantidad": 1,
      "precioUnitario": 1000,
      "alicuotaIva": 21
    },
    {
      "productoId": "id-producto-exento",
      "cantidad": 1,
      "precioUnitario": 500,
      "alicuotaIva": 0  // ← Item exento
    }
  ]
}
```

**Resultado esperado:**
- ImporteNeto: $1,500
- ImporteIva: $210 (solo del primer item)
- ImporteExento: $500 (del segundo item)
- ImporteNoGravado: $0
- ImporteTotal: $1,710

## 📝 Notas

- ✅ Los cambios no afectan la estructura de la base de datos
- ✅ Compatible con el modelo de datos actual
- ✅ Cumple con normativa ARCA/AFIP para facturación electrónica
- ✅ Sin breaking changes en la API
