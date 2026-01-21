# 📦 HolBill - CRUD Productos Frontend

## 📁 Contenido del Paquete

Este paquete contiene todos los archivos necesarios para implementar el CRUD completo de Productos en HolBill, siguiendo exactamente el mismo patrón que el módulo de Clientes.

### Archivos Incluidos

```
holbill-productos-frontend/
│
├── INSTRUCCIONES_INTEGRACION.md       # 📖 Guía paso a paso
├── README.md                           # 📄 Este archivo
│
├── producto.model.ts                   # 🗂️ Modelo de datos
├── producto.service.ts                 # 🔧 Servicio HTTP
│
├── producto-list.component.ts          # 📋 Lista con tabla y filtros
├── producto-form.component.ts          # 📝 Formulario crear/editar
├── producto-detail.component.ts        # 👁️ Vista de detalle
│
└── productos.routes.ts                 # 🛣️ Configuración de rutas
```

## 🚀 Inicio Rápido

### Paso 1: Copiar Archivos

Copia los archivos a tu proyecto Angular siguiendo esta estructura:

```
src/app/features/productos/
│
├── models/
│   └── producto.model.ts
│
├── services/
│   └── producto.service.ts
│
├── components/
│   ├── producto-list/
│   │   └── producto-list.component.ts
│   │
│   ├── producto-form/
│   │   └── producto-form.component.ts
│   │
│   └── producto-detail/
│       └── producto-detail.component.ts
│
└── productos.routes.ts
```

### Paso 2: Actualizar Rutas

Abre `src/app/app.routes.ts` y agrega:

```typescript
{
  path: 'productos',
  loadChildren: () => import('./features/productos/productos.routes')
    .then(m => m.PRODUCTOS_ROUTES)
}
```

### Paso 3: ¡Listo!

El menú lateral ya tiene la opción "Productos", solo necesitas compilar y probar:

```bash
ng serve
```

Navega a: `http://localhost:4200/productos`

## ✨ Características

### 📋 Lista de Productos
- Tabla paginada (10, 20, 50, 100 items)
- Filtros por búsqueda, tipo y estado
- Búsqueda con debounce
- Acciones: Ver, Editar, Eliminar

### 📝 Formulario
- Crear y editar productos
- Validaciones completas
- 3 secciones: Básica, Precio, Impuestos
- Soporte para productos y servicios

### 👁️ Vista de Detalle
- Información completa
- Precio destacado
- Acciones: Editar, Eliminar

## 🎨 Tipos de Producto

- **Producto (P)**: Items físicos
- **Servicio (S)**: Servicios prestados

## 💰 Configuración de Precios

- Precio unitario con hasta 4 decimales
- Monedas: ARS (Peso) y USD (Dólar)
- Unidades: UN, KG, LT, MT, M2, M3, HS, DI, MES, AÑO

## 📊 Alícuotas IVA Soportadas

- 0% (Exento)
- 10.5%
- 21% (Predeterminado)
- 27%

## 🔌 Endpoints Backend

El backend ya implementa todos los endpoints necesarios:

```
GET    /api/v1/productos
GET    /api/v1/productos/{id}
POST   /api/v1/productos
PUT    /api/v1/productos/{id}
DELETE /api/v1/productos/{id}
GET    /api/v1/productos/search
```

## 📱 Responsive

✅ Diseño adaptable a móviles y tablets
✅ Grids y formularios responsive
✅ Navegación optimizada

## 🧪 Testing

### Checklist de Pruebas

- [ ] Listar productos
- [ ] Filtrar por búsqueda
- [ ] Filtrar por tipo (P/S)
- [ ] Filtrar por estado
- [ ] Crear producto nuevo
- [ ] Editar producto existente
- [ ] Ver detalle completo
- [ ] Eliminar con confirmación
- [ ] Paginación funcional
- [ ] Diseño responsive

## 🆘 Soporte

### Problema: No compila

**Solución**: Verifica que todos los archivos estén en las ubicaciones correctas y que hayas agregado la ruta en `app.routes.ts`.

### Problema: Error 404 al navegar

**Solución**: Asegúrate de que el backend esté corriendo en `https://localhost:5001` y que el endpoint `/api/v1/productos` responda correctamente.

### Problema: Filtros no funcionan

**Solución**: Verifica que el `ProductoService` esté correctamente inyectado y que el `ApiService` base esté configurado.

## 📚 Documentación Adicional

Para más detalles sobre la implementación, consulta:

- `INSTRUCCIONES_INTEGRACION.md` - Guía completa de integración
- Documentación del backend en `/docs/HolBill_Especificacion_APIs_v1_0.docx`

## 🎯 Próximas Mejoras

Funcionalidades opcionales para implementar después:

1. Descuentos por cantidad
2. Importación masiva (CSV/Excel)
3. Gestión de imágenes
4. Categorías de productos
5. Stock y control de inventario

## 📝 Notas

- Backend **completamente implementado** ✅
- Menú lateral **ya incluye** enlace a Productos ✅
- Patrón **idéntico** a módulo Clientes ✅
- Componentes **standalone** - no requiere módulos ✅
- **Lazy loading** habilitado ✅

---

**Versión**: 1.0  
**Fecha**: Enero 2026  
**Proyecto**: HolBill - Sistema de Facturación Electrónica  
**Autor**: Desarrollado para Pablo Holzer
