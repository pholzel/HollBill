# Análisis de Funcionalidad: Presupuestos

## Resumen Ejecutivo
Evaluación sobre la implementación de presupuestos en HolBill.

## Características de un Presupuesto

### Diferencias con Factura y Remito

| Característica | Factura | Remito | Presupuesto |
|---------------|---------|--------|-------------|
| Requiere CAE ARCA | ✓ | ✗ | ✗ |
| Valor fiscal | ✓ | ✗ | ✗ |
| Muestra precios | ✓ | ✗ | ✓ |
| Numeración | Legal (ARCA) | Interna | Interna |
| Puede eliminarse | ✗ (solo anular) | ✓ (si no facturado) | ✓ |
| Se convierte a factura | ✗ | ✓ | ✓ |
| Cliente | Requerido | Requerido | Puede ser ocasional |
| Validez temporal | ✗ | ✗ | ✓ (fecha vencimiento) |

### Funcionalidades Necesarias

1. **Emisión de Presupuesto**
   - Sin autorización ARCA
   - Numeración interna automática
   - PDF con logo y datos fiscales
   - Fecha de validez/vencimiento
   - Estados: Pendiente, Aceptado, Rechazado, Vencido, Facturado

2. **Gestión**
   - Listar presupuestos (filtros por estado, cliente, fecha)
   - Editar presupuesto pendiente
   - Eliminar presupuestos no aceptados
   - Marcar como aceptado/rechazado
   - Generar factura desde presupuesto aceptado

3. **Conversión a Factura**
   - Botón "Facturar presupuesto"
   - Copiar productos y cantidades
   - Mantener referencia al presupuesto
   - Marcar presupuesto como facturado

## Análisis de Valor

### Ventajas

✅ **Mejora experiencia de usuario**
- Proceso comercial completo (presupuesto → remito → factura)
- Evita crear facturas borrador que no se confirman
- Permite cotizar sin compromiso fiscal

✅ **Utilidad comercial**
- Enviar cotizaciones formales a clientes
- Seguimiento de presupuestos enviados vs aceptados
- Historial de negociaciones

✅ **Ventaja competitiva**
- Muchos sistemas de facturación no incluyen presupuestos
- Diferenciador comercial importante
- Flujo de trabajo profesional

### Desventajas

❌ **Complejidad técnica**
- Nueva entidad en dominio
- Nuevo tipo de comprobante
- Lógica de estados adicional
- Migración de base de datos

❌ **Esfuerzo de desarrollo**
- Backend: Entidad, repositorio, servicio, validadores, DTOs
- Frontend: Formulario, listado, detalle, conversión a factura
- PDF: Template específico con fecha de validez
- Estimación: 16-24 horas de desarrollo

### Casos de Uso

1. **PyME de servicios**: Envía presupuesto → Cliente acepta → Genera factura
2. **Comercio**: Cotiza productos → Cliente compara → Factura los aceptados
3. **Freelancer**: Estima proyecto → Negocia precio → Factura al confirmar

## Recomendación

### ✅ SÍ IMPLEMENTAR

**Justificación:**
1. Es una funcionalidad esperada en un sistema de facturación profesional
2. El flujo completo (Presupuesto → Remito → Factura) es estándar en Argentina
3. Diferenciador comercial significativo
4. El esfuerzo técnico es moderado dado que ya existe la infraestructura para comprobantes

### Prioridad: MEDIA-ALTA

**Motivos:**
- No es crítico para MVP pero sí importante para adopción
- Los usuarios actuales ya tienen remitos, falta la etapa previa
- Competidores probablemente lo tengan

## Plan de Implementación Sugerido

### Fase 1: Backend (8-10 horas)
1. Agregar tipo `PR` a enum `TipoComprobante`
2. Agregar campos a `Comprobante`:
   - `FechaValidezHasta` (DateOnly?)
   - `EstadoPresupuesto` (nuevo enum: Pendiente, Aceptado, Rechazado, Vencido, Facturado)
3. Crear validadores específicos
4. Modificar `ComprobanteService`:
   - Crear presupuesto (sin CAE)
   - Cambiar estado presupuesto
   - Generar factura desde presupuesto
5. Migración BD

### Fase 2: Frontend (6-8 horas)
1. Agregar menú "Nuevo Presupuesto"
2. Formulario emisión (similar a factura)
3. Listado con filtros por estado
4. Vista detalle con botón "Generar Factura"
5. Botones cambiar estado (Aceptar/Rechazar)

### Fase 3: PDF (2-3 horas)
1. Template presupuesto
2. Watermark "PRESUPUESTO"
3. Fecha de validez destacada
4. Nota legal: "Este presupuesto no constituye factura fiscal"

### Fase 4: Mejoras (2-3 horas)
1. Job para marcar vencidos automáticamente
2. Estadísticas (% aceptación, tiempo promedio)
3. Envío por email

## Dependencias Técnicas

- ✅ Infrastructure ya existente (UnitOfWork, Repository pattern)
- ✅ PDF generation (QuestPDF)
- ✅ Email service (puede ser fase posterior)
- ⚠️ Requiere migración BD

## Riesgos

🔶 **Bajo riesgo**
- No afecta funcionalidad existente
- Similar a remitos (ya implementado)
- Patrón repetible

## Conclusión

**Implementar presupuestos es RECOMENDABLE** por:
1. Alto valor comercial
2. Esfuerzo moderado
3. Flujo completo para usuarios argentinos
4. Diferenciador competitivo

**Timing sugerido:** Implementar después de estabilizar remitos y antes de funcionalidades avanzadas.
