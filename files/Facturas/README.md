# 🧾 Comprobantes/Facturas - Módulo CORE

## 📋 Estado de Implementación

### ✅ Completado
- ✅ **comprobante.model.ts** - Modelo completo con todas las interfaces
- ✅ **comprobante.service.ts** - Servicio HTTP con todos los endpoints
- ✅ **comprobantes.routes.ts** - Configuración de rutas

### 🚧 Por Implementar
- ⏳ **comprobante-list.component.ts** - Lista con filtros y acciones
- ⏳ **comprobante-form.component.ts** - Formulario de emisión (complejo)
- ⏳ **comprobante-detail.component.ts** - Vista de detalle con PDF

## 🎯 Funcionalidad CORE

Este es el módulo más importante del sistema. Permite:

1. **Emitir Comprobantes Electrónicos**
   - Facturas A, B, C
   - Notas de Crédito (NCA, NCB, NCC)
   - Notas de Débito (NDA, NDB, NDC)
   - Remitos (RX)

2. **Integración con ARCA**
   - Obtención automática de CAE
   - Validación de datos fiscales
   - Sincronización de numeración

3. **Gestión Completa**
   - Borradores
   - Emisión con validaciones
   - Envío por email
   - Generación de PDF
   - Consulta de emitidos

## 🏗️ Arquitectura de Datos

### Flujo de Emisión

```
Usuario selecciona:
1. Punto de Venta
2. Cliente (o carga ocasional)
3. Fecha
4. Líneas de detalle (productos/servicios)
   - Cantidad
   - Precio
   - Descuentos
   - IVA

Sistema calcula:
- Subtotales por línea
- IVA discriminado (solo FA)
- Total del comprobante

Backend envía a ARCA:
- Valida datos
- Obtiene CAE
- Retorna comprobante emitido

Frontend muestra:
- Número formateado
- CAE y vencimiento
- PDF descargable
- Opción de enviar por email
```

### Tipos de Comprobante

```typescript
FA (Factura A): Para Responsables Inscriptos
├─ Discrimina IVA
├─ Requiere CUIT
└─ Validación estricta

FB (Factura B): Para Monotributistas/Exentos
├─ IVA incluido
├─ Puede usar DNI/CUIL
└─ Menos validaciones

FC (Factura C): Para Consumidores Finales
├─ IVA incluido
├─ DNI opcional
└─ Mínimas validaciones

NC/ND: Notas de ajuste
├─ Requieren comprobante original
├─ Mismo tipo que original
└─ Monto no puede exceder original
```

## 📐 Componentes a Implementar

### 1. Lista de Comprobantes (comprobante-list.component.ts)

**Tabla con columnas:**
- Número formateado (ej: "C 0001-00000123")
- Fecha
- Tipo (con color badge)
- Cliente
- Total
- Estado (Borrador/Emitida/Enviada/Error)
- CAE
- Acciones

**Filtros:**
- Cliente (autocomplete)
- Tipo de comprobante
- Estado
- Rango de fechas (desde/hasta)
- Búsqueda por número

**Acciones:**
- Ver detalle
- Descargar PDF
- Enviar por email
- Eliminar borrador (solo BORRADOR)
- Nueva factura

**Estados y badges:**
```typescript
const ESTADO_COLORS = {
  BORRADOR: { bg: '#fff3e0', color: '#f57c00', icon: 'edit' },
  EMITIDA: { bg: '#e8f5e9', color: '#2e7d32', icon: 'check_circle' },
  ENVIADA: { bg: '#e3f2fd', color: '#1976d2', icon: 'email' },
  ERROR: { bg: '#ffebee', color: '#c62828', icon: 'error' }
};

const TIPO_COLORS = {
  FA: '#1976d2',  // Azul
  FB: '#7b1fa2',  // Púrpura
  FC: '#f57c00',  // Naranja
  NC: '#388e3c',  // Verde (Notas Crédito)
  ND: '#c62828'   // Rojo (Notas Débito)
};
```

### 2. Formulario de Emisión (comprobante-form.component.ts)

**Este es el componente MÁS COMPLEJO del sistema**

#### Secciones del Formulario

**A. Cabecera**
```typescript
{
  puntoVenta: FormControl<string>;      // Requerido
  cliente: FormControl<Cliente | null>; // Requerido o ocasional
  fecha: FormControl<Date>;             // Default: hoy
  moneda: FormControl<Moneda>;          // Default: ARS
  tipoCambio: FormControl<number>;      // Default: 1
  observaciones: FormControl<string>;
}
```

**B. Cliente**
- Selector de cliente existente (autocomplete)
- O cliente ocasional:
  - Tipo documento
  - Número documento
  - Razón social
  - Condición IVA
  - Domicilio (opcional)
  - Checkbox: "Guardar en catálogo"

**C. Líneas de Detalle** (FormArray)

Cada línea tiene:
```typescript
{
  productoId: string | null;
  descripcion: string;          // Auto-completado si selecciona producto
  cantidad: number;             // Min: 0.01
  unidadMedida: string;         // Auto-completado
  precioUnitario: number;       // Min: 0
  descuentoPct: number;         // 0-100
  alicuotaIva: number;          // Auto-completado (21, 10.5, 27, 0)
  // Campos calculados (readonly):
  subtotal: number;
  montoIva: number;
  total: number;
}
```

**Funcionalidades de líneas:**
- Agregar línea (botón)
- Eliminar línea (icono)
- Buscar producto (autocomplete)
- Carga manual (sin producto)
- Cálculo automático de totales
- Validación mínimo 1 línea

**D. Totales** (Calculados automáticamente)
```
Subtotal:    $ XXX.XX
IVA (21%):   $ XXX.XX  ← Solo si discrimina IVA (FA)
Total:       $ XXX.XX
```

#### Lógica de Cálculo

```typescript
// Por línea
calcularLinea(linea: DetalleForm) {
  const subtotalBruto = linea.cantidad * linea.precioUnitario;
  const descuento = subtotalBruto * (linea.descuentoPct / 100);
  const subtotal = subtotalBruto - descuento;
  
  const discrimina = this.discriminaIva();
  const montoIva = discrimina ? subtotal * (linea.alicuotaIva / 100) : 0;
  const total = subtotal + montoIva;
  
  return { subtotal, montoIva, total };
}

// Comprobante completo
calcularTotales() {
  const lineas = this.detallesArray.controls;
  let subtotal = 0;
  let totalIva = 0;
  let total = 0;
  
  lineas.forEach(linea => {
    const calc = this.calcularLinea(linea.value);
    subtotal += calc.subtotal;
    totalIva += calc.montoIva;
    total += calc.total;
  });
  
  this.totales.set({
    subtotal: Number(subtotal.toFixed(2)),
    totalIva: Number(totalIva.toFixed(2)),
    total: Number(total.toFixed(2))
  });
}
```

#### Validaciones

```typescript
// Antes de emitir
validarEmision(): string[] {
  const errors: string[] = [];
  
  if (!this.puntoVenta.value) {
    errors.push('Debe seleccionar un punto de venta');
  }
  
  if (!this.cliente.value && !this.clienteOcasional) {
    errors.push('Debe seleccionar o cargar un cliente');
  }
  
  if (this.detallesArray.length === 0) {
    errors.push('Debe agregar al menos una línea de detalle');
  }
  
  this.detallesArray.controls.forEach((linea, i) => {
    if (linea.value.cantidad <= 0) {
      errors.push(`Línea ${i+1}: La cantidad debe ser mayor a 0`);
    }
    if (linea.value.precioUnitario < 0) {
      errors.push(`Línea ${i+1}: El precio no puede ser negativo`);
    }
  });
  
  return errors;
}
```

#### Estados y Feedback

```typescript
submitting = signal(false);
progress = signal<'validando' | 'enviando' | 'generando-pdf' | null>(null);

async emitir() {
  const errors = this.validarEmision();
  if (errors.length > 0) {
    this.mostrarErrores(errors);
    return;
  }
  
  this.submitting.set(true);
  this.progress.set('validando');
  
  try {
    const request = this.construirRequest();
    
    this.progress.set('enviando');
    const response = await this.service.emitir(request).toPromise();
    
    this.progress.set('generando-pdf');
    // Esperar un momento para el PDF
    await this.delay(1000);
    
    this.mostrarExito(response);
    this.router.navigate(['/comprobantes', response.id]);
    
  } catch (error) {
    this.manejarError(error);
  } finally {
    this.submitting.set(false);
    this.progress.set(null);
  }
}
```

### 3. Vista de Detalle (comprobante-detail.component.ts)

**Información a mostrar:**

**Cabecera:**
- Número formateado (grande, destacado)
- Tipo de comprobante (badge con color)
- Estado (badge)
- Fecha de emisión
- CAE y vencimiento
- Botones: Descargar PDF, Enviar Email, Volver

**Datos del Cliente:**
- Razón social
- Tipo y número de documento
- Condición IVA
- Domicilio

**Detalles (Tabla):**
| Descripción | Cant. | Unidad | P.Unit. | Desc. | Subtotal | IVA | Total |
|-------------|-------|--------|---------|-------|----------|-----|-------|

**Totales:**
```
Subtotal:    $ XXX.XX
IVA (21%):   $ XXX.XX  ← Solo si FA
━━━━━━━━━━━━━━━━━━━━━━━
Total:       $ XXX.XX
```

**Información ARCA:**
- CAE: XXXXXXXXXXXXX
- Vencimiento: DD/MM/YYYY
- Código de barras (si disponible)
- QR ARCA (si disponible)

**Acciones:**
- Descargar PDF
- Enviar por email
- Ver comprobante relacionado (si es NC/ND)
- Imprimir

## 🔌 Integración con Backend

### Endpoints Disponibles

```
GET    /api/v1/comprobantes                 - Lista paginada
GET    /api/v1/comprobantes/{id}            - Detalle
POST   /api/v1/comprobantes                 - Emitir
GET    /api/v1/comprobantes/{id}/pdf        - Descargar PDF
POST   /api/v1/comprobantes/{id}/enviar-email - Enviar email
DELETE /api/v1/comprobantes/{id}            - Eliminar borrador
```

### Request de Emisión

```json
{
  "puntoVentaId": "guid",
  "clienteId": "guid",  // O clienteOcasional
  "fecha": "2026-01-20T00:00:00Z",
  "monedaId": "guid",
  "tipoCambio": 1,
  "observaciones": "...",
  "detalles": [
    {
      "productoId": "guid",  // O campos manuales
      "cantidad": 2,
      "precioUnitario": 1000.50,
      "descuentoPct": 10
    }
  ]
}
```

### Response de Emisión

```json
{
  "id": "guid",
  "tipoComprobante": "FC",
  "numeroComprobante": 123,
  "numeroFormateado": "C 0001-00000123",
  "fecha": "2026-01-20T00:00:00Z",
  "total": 1980.99,
  "cae": "12345678901234",
  "caeVencimiento": "2026-01-30T00:00:00Z",
  "estado": "EMITIDA",
  "pdfUrl": "/api/v1/comprobantes/{id}/pdf"
}
```

## 🎨 Diseño y UX

### Paleta de Colores

```css
/* Estados */
--borrador: #fff3e0;      /* Naranja claro */
--emitida: #e8f5e9;       /* Verde claro */
--enviada: #e3f2fd;       /* Azul claro */
--error: #ffebee;         /* Rojo claro */

/* Tipos de Comprobante */
--factura-a: #1976d2;     /* Azul */
--factura-b: #7b1fa2;     /* Púrpura */
--factura-c: #f57c00;     /* Naranja */
--nc: #388e3c;            /* Verde */
--nd: #c62828;            /* Rojo */
```

### Iconos Material

```typescript
receipt          // Factura
receipt_long     // Nota crédito/débito
edit             // Borrador
check_circle     // Emitida
email            // Enviada
error            // Error
picture_as_pdf   // PDF
send             // Enviar email
person           // Cliente
store            // Punto venta
calendar_today   // Fecha
attach_money     // Moneda
add              // Agregar línea
delete           // Eliminar línea
search           // Buscar producto
```

## 🚀 Integración

### 1. Copiar archivos

```
src/app/features/comprobantes/
├── models/
│   └── comprobante.model.ts
├── services/
│   └── comprobante.service.ts
├── components/
│   ├── comprobante-list/
│   │   └── comprobante-list.component.ts
│   ├── comprobante-form/
│   │   └── comprobante-form.component.ts
│   └── comprobante-detail/
│       └── comprobante-detail.component.ts
└── comprobantes.routes.ts
```

### 2. Actualizar rutas

```typescript
// app.routes.ts
{
  path: 'comprobantes',
  loadChildren: () => import('./features/comprobantes/comprobantes.routes')
    .then(m => m.COMPROBANTES_ROUTES)
}
```

### 3. Actualizar menú

El sidebar ya tiene las opciones:
- "Nueva Factura" → `/comprobantes/nuevo`
- "Facturas" → `/comprobantes`

## 💡 Tips de Implementación

### Formulario Reactivo con FormArray

```typescript
constructor() {
  this.comprobanteForm = this.fb.group({
    puntoVentaId: ['', Validators.required],
    clienteId: [''],
    fecha: [new Date(), Validators.required],
    monedaId: [''],
    tipoCambio: [1],
    observaciones: [''],
    detalles: this.fb.array([], Validators.minLength(1))
  });
}

get detallesArray(): FormArray {
  return this.comprobanteForm.get('detalles') as FormArray;
}

agregarLinea() {
  const linea = this.fb.group({
    productoId: [null],
    descripcion: ['', Validators.required],
    cantidad: [1, [Validators.required, Validators.min(0.01)]],
    unidadMedida: ['UN', Validators.required],
    precioUnitario: [0, [Validators.required, Validators.min(0)]],
    descuentoPct: [0, [Validators.min(0), Validators.max(100)]],
    alicuotaIva: [21, Validators.required],
    subtotal: [{ value: 0, disabled: true }],
    montoIva: [{ value: 0, disabled: true }],
    total: [{ value: 0, disabled: true }]
  });
  
  // Suscribirse a cambios para recalcular
  linea.valueChanges.pipe(
    debounceTime(300)
  ).subscribe(() => this.recalcularLinea(linea));
  
  this.detallesArray.push(linea);
}

eliminarLinea(index: number) {
  this.detallesArray.removeAt(index);
  this.calcularTotales();
}
```

### Autocomplete de Clientes y Productos

```typescript
// En el template
<mat-form-field>
  <mat-label>Cliente</mat-label>
  <input matInput
         [matAutocomplete]="auto"
         [formControl]="clienteSearch"
         placeholder="Buscar por razón social o CUIT">
  <mat-autocomplete #auto="matAutocomplete"
                    [displayWith]="displayCliente">
    @for (cliente of clientesFiltrados$ | async; track cliente.id) {
      <mat-option [value]="cliente">
        {{ cliente.razonSocial }}
        <span class="cuit">{{ cliente.numeroDocumento }}</span>
      </mat-option>
    }
  </mat-autocomplete>
</mat-form-field>

// En el componente
clienteSearch = new FormControl('');
clientesFiltrados$: Observable<Cliente[]>;

ngOnInit() {
  this.clientesFiltrados$ = this.clienteSearch.valueChanges.pipe(
    debounceTime(300),
    distinctUntilChanged(),
    switchMap(term => 
      typeof term === 'string' ? this.clienteService.search(term) : of([])
    )
  );
}
```

## 📝 Casos de Uso

### 1. Emisión Factura C (Consumidor Final)

```
Usuario:
1. Clic en "Nueva Factura"
2. Selecciona Punto Venta 0001
3. Busca cliente "Juan Pérez" (CF)
   → Sistema determina automáticamente FC
4. Agrega línea:
   - Producto: "Consulta médica"
   - Cantidad: 1
   - Precio: $5000
   → Sistema calcula Total: $5000 (IVA incluido)
5. Clic "Emitir"
   → Sistema valida
   → Envía a ARCA
   → Obtiene CAE
   → Muestra comprobante emitido con número y CAE
```

### 2. Emisión Factura A (Responsable Inscripto)

```
Usuario:
1. Nueva Factura
2. PV: 0001
3. Cliente: "Empresa SRL" (RI - CUIT 30-12345678-9)
   → Sistema determina FA
4. Agrega líneas:
   - "Servicio A" x 10 @ $100 = $1000
   - "Servicio B" x 5 @ $200 = $1000
   → Subtotal: $2000
   → IVA 21%: $420
   → Total: $2420
5. Emitir
   → CAE obtenido
   → PDF generado con IVA discriminado
```

### 3. Nota de Crédito

```
Usuario:
1. Ve lista de facturas emitidas
2. Selecciona factura FA 0001-00000050
3. Clic "Crear Nota de Crédito"
4. Sistema:
   - Pre-carga datos de factura original
   - Tipo: NCA (automático, mismo que FA)
   - Cliente: mismo
5. Usuario modifica monto o líneas
6. Emite NC
   → Vinculada a factura original
   → Reduce total pendiente
```

## ⚠️ Validaciones Críticas

### Al emitir

- ✅ Punto de venta existe y está activo
- ✅ Cliente seleccionado o cargado como ocasional
- ✅ Al menos 1 línea de detalle
- ✅ Todas las cantidades > 0
- ✅ Todos los precios ≥ 0
- ✅ Descuentos entre 0-100%
- ✅ Tipo comprobante compatible con condición IVA del cliente
- ✅ Fecha no futura
- ✅ Totales correctamente calculados

### Estados

- **BORRADOR**: Se puede editar y eliminar
- **EMITIDA**: Tiene CAE, no se puede modificar ni eliminar
- **ENVIADA**: Fue enviada por email, mismo comportamiento que EMITIDA
- **ERROR**: Falló emisión, se puede reintentar o eliminar

## 🔐 Seguridad

- Validar permisos por rol:
  - `OWNER/ADMIN/USER`: Pueden emitir
  - `READONLY`: Solo ver
- Validar tenant en backend (ya implementado)
- No permitir modificar comprobantes emitidos
- Log de todas las emisiones

## 📊 Métricas

El sistema debe trackear:
- Cantidad de comprobantes emitidos
- Total facturado por período
- Errores de emisión
- Tiempo promedio de emisión
- CAEs obtenidos vs rechazados

---

**Estado**: Fundamentos creados (modelo, servicio, rutas)  
**Siguiente**: Implementar los 3 componentes visuales  
**Complejidad**: Alta ⭐⭐⭐⭐⭐  
**Prioridad**: Crítica 🔴

Este es el módulo que da valor al sistema. Una vez implementado, HolBill será funcional para emitir facturas electrónicas.
