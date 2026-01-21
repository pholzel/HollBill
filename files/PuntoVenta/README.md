# 🏪 Puntos de Venta - Módulo de Configuración

## 📋 Descripción

Este módulo permite configurar los **Puntos de Venta** necesarios para emitir comprobantes electrónicos. En el plan gratuito, los usuarios pueden configurar **1 punto de venta**.

## ✅ Archivos Creados

### 1. Modelo y Servicio
- ✅ `src/app/features/puntos-venta/models/punto-venta.model.ts`
- ✅ `src/app/features/puntos-venta/services/punto-venta.service.ts`

### 2. Componente
- ✅ `src/app/features/puntos-venta/components/puntos-venta-config/puntos-venta-config.component.ts`

### 3. Rutas
- ✅ `src/app/features/puntos-venta/puntos-venta.routes.ts`

## 🔧 Integración

### Opción 1: Como Ruta Independiente

Agregar en `app.routes.ts`:

```typescript
{
  path: 'puntos-venta',
  loadChildren: () => import('./features/puntos-venta/puntos-venta.routes')
    .then(m => m.PUNTOS_VENTA_ROUTES)
}
```

Luego actualizar el menú lateral para agregar el enlace:

```typescript
// En sidebar.component.ts
menuItems: MenuItem[] = [
  { label: 'Dashboard', icon: 'dashboard', route: '/dashboard' },
  { label: 'Nueva Factura', icon: 'receipt', route: '/comprobantes/nuevo' },
  { label: 'Facturas', icon: 'receipt_long', route: '/comprobantes' },
  { label: 'Clientes', icon: 'people', route: '/clientes' },
  { label: 'Productos', icon: 'inventory_2', route: '/productos' },
  { label: 'Puntos de Venta', icon: 'store', route: '/puntos-venta' }, // ⬅️ NUEVO
  { label: 'Reportes', icon: 'analytics', route: '/reportes' },
  { label: 'Configuración', icon: 'settings', route: '/configuracion' }
];
```

### Opción 2: Dentro de Configuración (Recomendado)

Si ya tienes un módulo de "Configuración", puedes incluir este componente allí como una pestaña o sección.

## ✨ Características Implementadas

### 🎨 Interfaz Única Simplificada
- ✅ Vista combinada: Lista + Formulario en una sola pantalla
- ✅ Tarjeta informativa del plan actual
- ✅ Lista de puntos de venta configurados
- ✅ Formulario para agregar nuevos
- ✅ Validaciones completas
- ✅ Información adicional sobre ARCA

### 📊 Información Mostrada
Para cada punto de venta:
- **Número**: Formato 0001, 0002, etc.
- **Nombre**: Descripción opcional
- **Domicilio**: Dirección opcional
- **Badges**: 
  - Predeterminado (primer punto creado)
  - Estado (Activo/Inactivo)

### 🔒 Límites de Plan
- **Plan Gratuito**: Máximo 1 punto de venta
- **Plan Pago**: Hasta 99,999 puntos de venta
- Mensaje cuando se alcanza el límite
- Botón para actualizar plan

### ✅ Validaciones
- Número requerido (1-99999)
- Primer punto se marca automáticamente como predeterminado
- Auto-sugerencia de siguiente número disponible
- Mensajes de error contextuales

## 🔌 Backend

El backend ya está implementado con estos endpoints:

```
GET  /api/v1/puntos-venta     - Obtener todos los puntos de venta
POST /api/v1/puntos-venta     - Crear nuevo punto de venta
```

### Estructura de DTOs

```typescript
// Response
interface PuntoVenta {
  id: string;
  numero: number;
  nombre?: string;
  domicilio?: string;
  isDefault: boolean;
  isActive: boolean;
}

// Request
interface CreatePuntoVentaRequest {
  numero: number;
  nombre?: string;
  domicilio?: string;
  isDefault: boolean;
}
```

## 💡 Notas Importantes

### ARCA
1. El número debe coincidir con el autorizado por ARCA
2. El punto de venta debe estar habilitado en ARCA para emitir comprobantes
3. Solo puede haber un punto de venta predeterminado

### Plan Gratuito
1. Limitado a **1 punto de venta**
2. El primer punto creado se marca automáticamente como predeterminado
3. Mensaje claro cuando se alcanza el límite
4. Opción para actualizar a plan pago

### UX
1. Formulario simple con solo 3 campos
2. Auto-sugerencia de números
3. Estados de carga claros
4. Mensajes informativos
5. Diseño con gradiente atractivo

## 🎯 Próximos Pasos

### Funcionalidades Futuras
- [ ] Editar puntos de venta existentes (requiere endpoint PUT en backend)
- [ ] Cambiar punto de venta predeterminado
- [ ] Desactivar/activar puntos de venta
- [ ] Validación con ARCA en tiempo real
- [ ] Gestión de secuencias de numeración por tipo de comprobante

### Integración con Emisión
Una vez configurado el punto de venta:
- Se puede usar para emitir comprobantes
- El sistema usa el punto predeterminado automáticamente
- En plan pago, el usuario puede seleccionar el punto de venta

## 🚀 Para Probar

1. **Copiar archivos** a sus ubicaciones
2. **Agregar ruta** en `app.routes.ts`
3. **Actualizar menú** (opcional)
4. **Ejecutar**: `ng serve`
5. **Navegar**: http://localhost:4200/puntos-venta

### Pruebas Básicas

- [ ] Ver pantalla de configuración vacía
- [ ] Crear primer punto de venta (número 1)
- [ ] Verificar que se marca como predeterminado
- [ ] Ver tarjeta con punto de venta creado
- [ ] Intentar crear segundo punto (debe mostrar límite)
- [ ] Verificar mensaje de límite de plan
- [ ] Limpiar formulario
- [ ] Validar campos requeridos

## 📱 Responsive

✅ Diseño adaptable a móviles
✅ Grids que colapsan en pantallas pequeñas
✅ Tarjetas apilables
✅ Badges que se reorganizan

## 🎨 Diseño

### Colores y Estilos
- **Gradiente principal**: Azul/Púrpura (#667eea → #764ba2)
- **Predeterminado**: Naranja (#fff3e0)
- **Activo**: Verde (#e8f5e9)
- **Inactivo**: Rojo (#ffebee)
- **Información**: Azul claro (#e3f2fd)
- **Límite**: Naranja claro (#fff3e0)

### Iconos Material
- `store`: Punto de venta
- `tag`: Número
- `label`: Nombre
- `location_on`: Domicilio
- `star`: Predeterminado
- `check_circle`: Activo
- `block`: Límite alcanzado
- `upgrade`: Actualizar plan

## 🆘 Problemas Comunes

### Error 403 al crear
**Causa**: Límite de plan alcanzado  
**Solución**: Verificar que no existe un punto de venta previo

### Error 409 (Conflict)
**Causa**: Ya existe un punto de venta con ese número  
**Solución**: Usar un número diferente

### No se muestra en el menú
**Causa**: Ruta no agregada en `app.routes.ts`  
**Solución**: Agregar la ruta como se indica arriba

---

**Versión**: 1.0  
**Fecha**: Enero 2026  
**Proyecto**: HolBill - Sistema de Facturación Electrónica  
**Autor**: Desarrollado para Pablo Holzer
