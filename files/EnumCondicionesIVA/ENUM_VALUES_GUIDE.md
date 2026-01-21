# HolBill - Valores Válidos para Enums

## 📋 CondicionIva

Valores válidos para el campo `condicionIva`:

| Código | Descripción |
|--------|-------------|
| `RI` | Responsable Inscripto |
| `MO` | Monotributista |
| `CF` | Consumidor Final |
| `EX` | Exento |
| `NR` | No Responsable |

**Ejemplo de uso en JSON:**
```json
{
  "tenant": {
    "condicionIva": "RI"
  }
}
```

---

## 📋 TipoDocumento

Valores válidos para `tipoDocumento`:

| Código | Descripción |
|--------|-------------|
| `DNI` | Documento Nacional de Identidad |
| `CUIL` | Código Único de Identificación Laboral |
| `CUIT` | Código Único de Identificación Tributaria |
| `LE` | Libreta de Enrolamiento |
| `LC` | Libreta Cívica |
| `PASAPORTE` | Pasaporte |

---

## 📋 TipoComprobante

Valores válidos para `tipoComprobante`:

| Código | Descripción |
|--------|-------------|
| `FacturaA` | Factura A |
| `FacturaB` | Factura B |
| `FacturaC` | Factura C |
| `FacturaM` | Factura M |
| `NotaCreditoA` | Nota de Crédito A |
| `NotaCreditoB` | Nota de Crédito B |
| `NotaCreditoC` | Nota de Crédito C |
| `NotaCreditoM` | Nota de Crédito M |
| `NotaDebitoA` | Nota de Débito A |
| `NotaDebitoB` | Nota de Débito B |
| `NotaDebitoC` | Nota de Débito C |
| `NotaDebitoM` | Nota de Débito M |

---

## 📋 ConceptoComprobante

Valores válidos para `conceptoComprobante`:

| Código | Descripción |
|--------|-------------|
| `Productos` | Productos |
| `Servicios` | Servicios |
| `ProductosYServicios` | Productos y Servicios |

---

## 📋 TipoPersona

Valores válidos para `tipoPersona`:

| Código | Descripción |
|--------|-------------|
| `FisicaMonotributo` | Física - Monotributo |
| `FisicaResponsableInscripto` | Física - Responsable Inscripto |
| `FisicaExento` | Física - Exento |
| `JuridicaResponsableInscripto` | Jurídica - Responsable Inscripto |
| `JuridicaExento` | Jurídica - Exento |
| `ConsumidorFinal` | Consumidor Final |

---

## 📋 TipoProducto

Valores válidos para `tipoProducto`:

| Código | Descripción |
|--------|-------------|
| `Producto` | Producto |
| `Servicio` | Servicio |

---

## 📋 UnidadMedida

Valores válidos para `unidadMedida`:

| Código | Descripción |
|--------|-------------|
| `Unidades` | Unidades |
| `Kilogramos` | Kilogramos |
| `Metros` | Metros |
| `Litros` | Litros |
| `Horas` | Horas |
| `Dias` | Días |
| `Meses` | Meses |
| `Anos` | Años |

---

## 🔍 Cómo usar estos valores

### En JSON (camelCase para la API)

```json
{
  "condicionIva": "RI",
  "tipoDocumento": "CUIT",
  "tipoComprobante": "FacturaA",
  "conceptoComprobante": "Productos",
  "tipoPersona": "JuridicaResponsableInscripto",
  "tipoProducto": "Producto",
  "unidadMedida": "Unidades"
}
```

### Validación

- Los valores son **case-sensitive** (sensibles a mayúsculas/minúsculas)
- Deben escribirse **exactamente** como se muestran en las tablas
- Enviar un valor no válido resultará en error 400 Bad Request

---

## ⚠️ Errores Comunes

### ❌ Incorrecto
```json
{
  "condicionIva": "Responsable Inscripto",  // ← Descripción en lugar de código
  "tipoDocumento": "cuit",                   // ← Minúsculas
  "tipoComprobante": "Factura A"             // ← Descripción con espacio
}
```

### ✅ Correcto
```json
{
  "condicionIva": "RI",         // ← Código exacto
  "tipoDocumento": "CUIT",      // ← Mayúsculas correctas
  "tipoComprobante": "FacturaA" // ← Sin espacios
}
```

---

**Fecha:** 2026-01-10  
**Proyecto:** HolBill
