# HolBill - Especificación de APIs v1.0

**Documento:** Especificación de APIs REST  
**Versión:** 1.0  
**Fecha:** Diciembre 2025  
**Estado:** Borrador inicial

---

## 1. Convenciones Generales

### Base URL
```
https://api.holbill.holzelconsulting.com/v1
```

### Formato
- **Content-Type:** `application/json`
- **Autenticación:** Bearer Token (JWT)
- **Fechas:** ISO 8601 (YYYY-MM-DD o YYYY-MM-DDTHH:mm:ssZ)
- **Montos:** Decimal con punto (ej: 1234.56)

### Autenticación
Todos los endpoints (excepto auth públicos) requieren:
```
Authorization: Bearer <access_token>
```

### Códigos HTTP

| Código | Significado | Uso |
|--------|-------------|-----|
| 200 | OK | Operación exitosa (GET, PUT, PATCH) |
| 201 | Created | Recurso creado (POST) |
| 204 | No Content | Operación exitosa sin contenido (DELETE) |
| 400 | Bad Request | Error de validación |
| 401 | Unauthorized | Token inválido/expirado |
| 403 | Forbidden | Sin permisos |
| 404 | Not Found | Recurso no encontrado |
| 409 | Conflict | Conflicto (duplicado) |
| 422 | Unprocessable | Error de negocio |
| 500 | Server Error | Error interno |

### Formato de Errores
```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "El CUIT ingresado no es válido",
    "details": [
      { "field": "cuit", "message": "Dígito verificador incorrecto" }
    ]
  }
}
```

### Paginación
**Query Parameters:**
- `page` (integer, default: 1) - Número de página
- `pageSize` (integer, default: 20, max: 100) - Registros por página
- `sortBy` (string) - Campo para ordenar
- `sortOrder` (string, default: asc) - Orden: asc o desc

**Respuesta:**
```json
{
  "data": [...],
  "pagination": {
    "page": 1,
    "pageSize": 20,
    "totalPages": 5,
    "totalCount": 95
  }
}
```

---

## 2. Autenticación (`/auth`)

### POST `/auth/register`
Registra un nuevo usuario y tenant.

**Request:**
```json
{
  "email": "usuario@ejemplo.com",
  "password": "MiPassword123",
  "nombre": "Juan Pérez",
  "tenant": {
    "cuit": "20123456789",
    "razonSocial": "Juan Pérez",
    "condicionIva": "MO",
    "domicilio": "Av. Corrientes 1234, CABA",
    "fechaInicioActividades": "2020-01-15"
  }
}
```

**Response 201:**
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "email": "usuario@ejemplo.com",
  "nombre": "Juan Pérez",
  "tenantId": "660e8400-e29b-41d4-a716-446655440001",
  "message": "Se ha enviado un email de verificación"
}
```

### POST `/auth/login`
Autentica usuario y retorna tokens.

**Request:**
```json
{
  "email": "usuario@ejemplo.com",
  "password": "MiPassword123"
}
```

**Response 200:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "dGhpcyBpcyBhIHJlZnJlc2ggdG9rZW4...",
  "expiresIn": 3600,
  "user": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "email": "usuario@ejemplo.com",
    "nombre": "Juan Pérez",
    "rol": "OWNER"
  },
  "tenant": {
    "id": "660e8400-e29b-41d4-a716-446655440001",
    "razonSocial": "Juan Pérez",
    "condicionIva": "MO",
    "plan": "FREE"
  }
}
```

### POST `/auth/refresh`
Refresca el access token.

**Request:**
```json
{
  "refreshToken": "dGhpcyBpcyBhIHJlZnJlc2ggdG9rZW4..."
}
```

### POST `/auth/verify-email`
Verifica email del usuario.

**Request:**
```json
{
  "token": "abc123verificationtoken"
}
```

---

## 3. Clientes (`/clientes`)

### GET `/clientes`
Lista clientes del tenant.

**Query Parameters:**
- `search` (string) - Buscar por razón social o documento
- `condicionIva` (string) - Filtrar por condición IVA
- `isActive` (boolean) - Solo activos/inactivos
- Paginación: page, pageSize, sortBy, sortOrder

**Response 200:**
```json
{
  "data": [
    {
      "id": "...",
      "tipoDocumento": "CUIT",
      "numeroDocumento": "20123456789",
      "razonSocial": "Cliente Ejemplo SA",
      "condicionIva": "RI",
      "email": "cliente@ejemplo.com",
      "telefono": "+54911...",
      "descuentoPct": 5.0,
      "isActive": true
    }
  ],
  "pagination": {...}
}
```

### GET `/clientes/{id}`
Obtiene un cliente por ID.

### POST `/clientes`
Crea un nuevo cliente.

**Request:**
```json
{
  "tipoDocumento": "CUIT",
  "numeroDocumento": "20123456789",
  "razonSocial": "Cliente Nuevo SA",
  "condicionIva": "RI",
  "domicilio": "Calle Falsa 123",
  "localidad": "CABA",
  "provincia": "Buenos Aires",
  "codigoPostal": "1234",
  "email": "cliente@nuevo.com",
  "telefono": "+549111234567",
  "descuentoPct": 0,
  "notas": "Cliente importante"
}
```

**Response 201:**
```json
{
  "id": "...",
  "tipoDocumento": "CUIT",
  "numeroDocumento": "20123456789",
  ...
}
```

### PUT `/clientes/{id}`
Actualiza un cliente existente.

### PATCH `/clientes/{id}/toggle-active`
Activa/desactiva un cliente.

### DELETE `/clientes/{id}`
Elimina (soft delete) un cliente.

---

## 4. Productos (`/productos`)

### GET `/productos`
Lista productos del tenant.

**Query Parameters:**
- `search` - Buscar por código o descripción
- `isActive` - Solo activos/inactivos
- Paginación estándar

**Response 200:**
```json
{
  "data": [
    {
      "id": "...",
      "codigo": "PROD001",
      "descripcion": "Producto Ejemplo",
      "unidadMedida": "UN",
      "precio": 1000.00,
      "alicuotaIva": 21.00,
      "isActive": true,
      "tieneDescuentosCantidad": true
    }
  ],
  "pagination": {...}
}
```

### GET `/productos/{id}`
Obtiene un producto con sus descuentos por cantidad.

### POST `/productos`
Crea un nuevo producto.

**Request:**
```json
{
  "codigo": "PROD001",
  "descripcion": "Producto Nuevo",
  "unidadMedida": "UN",
  "precio": 1500.00,
  "alicuotaIva": 21.00
}
```

### PUT `/productos/{id}`
Actualiza un producto.

### DELETE `/productos/{id}`
Elimina (soft delete) un producto.

### GET `/productos/{id}/descuentos`
Lista descuentos por cantidad del producto.

### POST `/productos/{id}/descuentos`
Agrega descuento por cantidad.

**Request:**
```json
{
  "cantidadDesde": 10,
  "descuentoPct": 5.0
}
```

### DELETE `/productos/{id}/descuentos/{descuentoId}`
Elimina un descuento por cantidad.

---

## 5. Comprobantes (`/comprobantes`)

### GET `/comprobantes`
Lista comprobantes del tenant.

**Query Parameters:**
- `clienteId` - Filtrar por cliente
- `tipo` - Filtrar por tipo (FA, FB, FC, NCA, etc.)
- `estado` - Filtrar por estado (BORRADOR, ERROR, EMITIDA, ENVIADA)
- `fechaDesde` - Fecha desde (ISO 8601)
- `fechaHasta` - Fecha hasta (ISO 8601)
- Paginación estándar

**Response 200:**
```json
{
  "data": [
    {
      "id": "...",
      "tipoComprobante": "FA",
      "numeroComprobante": 123,
      "numeroFormateado": "00001-00000123",
      "fecha": "2025-01-15",
      "clienteRazonSocial": "Cliente SA",
      "total": 12100.00,
      "estado": "EMITIDA",
      "cae": "12345678901234"
    }
  ],
  "pagination": {...}
}
```

### GET `/comprobantes/{id}`
Obtiene detalle completo de un comprobante.

**Response 200:**
```json
{
  "id": "...",
  "tipoComprobante": "FA",
  "numeroComprobante": 123,
  "numeroFormateado": "00001-00000123",
  "fecha": "2025-01-15",
  "puntoVenta": {
    "id": "...",
    "numero": 1
  },
  "cliente": {
    "tipoDocumento": "CUIT",
    "numeroDocumento": "20123456789",
    "razonSocial": "Cliente SA",
    "condicionIva": "RI",
    "domicilio": "Calle 123"
  },
  "detalles": [
    {
      "id": "...",
      "orden": 1,
      "codigo": "PROD001",
      "descripcion": "Producto X",
      "cantidad": 10,
      "unidadMedida": "UN",
      "precioUnitario": 1000.00,
      "descuentoPct": 0,
      "subtotal": 10000.00,
      "alicuotaIva": 21.00,
      "montoIva": 2100.00,
      "total": 12100.00
    }
  ],
  "subtotal": 10000.00,
  "totalIva": 2100.00,
  "total": 12100.00,
  "moneda": {
    "codigo": "ARS",
    "simbolo": "$"
  },
  "tipoCambio": 1.0,
  "cae": "12345678901234",
  "caeVencimiento": "2025-01-25",
  "estado": "EMITIDA",
  "pdfUrl": "/comprobantes/.../pdf",
  "observaciones": "Notas del comprobante",
  "createdAt": "2025-01-15T10:30:00Z"
}
```

### POST `/comprobantes`
Emite un nuevo comprobante (envía a ARCA).

**Request:**
```json
{
  "puntoVentaId": "...",
  "clienteId": "...",
  "fecha": "2025-01-15",
  "monedaId": "...",
  "tipoCambio": 1.0,
  "observaciones": "Factura del mes",
  "detalles": [
    {
      "productoId": "...",
      "cantidad": 10,
      "precioUnitario": 1000.00,
      "descuentoPct": 0
    }
  ]
}
```

**Para cliente ocasional:**
```json
{
  "puntoVentaId": "...",
  "clienteOcasional": {
    "tipoDocumento": "DNI",
    "numeroDocumento": "12345678",
    "razonSocial": "Juan Pérez",
    "condicionIva": "CF",
    "domicilio": "Calle 123",
    "guardarCliente": false
  },
  "fecha": "2025-01-15",
  "detalles": [...]
}
```

**Para NC/ND:**
```json
{
  "puntoVentaId": "...",
  "clienteId": "...",
  "fecha": "2025-01-15",
  "tipoComprobante": "NCA",
  "comprobanteRelId": "...",
  "observaciones": "Devolución parcial",
  "detalles": [...]
}
```

**Response 201:**
```json
{
  "id": "...",
  "tipoComprobante": "FA",
  "numeroComprobante": 124,
  "numeroFormateado": "00001-00000124",
  "fecha": "2025-01-15",
  "total": 12100.00,
  "cae": "12345678901234",
  "caeVencimiento": "2025-01-25",
  "estado": "EMITIDA",
  "pdfUrl": "/comprobantes/.../pdf"
}
```

### GET `/comprobantes/{id}/pdf`
Descarga el PDF del comprobante.

**Response:** Archivo PDF (application/pdf)

### POST `/comprobantes/{id}/enviar-email`
Envía el comprobante por email al cliente.

**Request:**
```json
{
  "email": "cliente@ejemplo.com",
  "mensaje": "Adjunto comprobante"
}
```

**Response 200:**
```json
{
  "success": true,
  "message": "Comprobante enviado a cliente@ejemplo.com"
}
```

### DELETE `/comprobantes/{id}`
Elimina un comprobante en estado BORRADOR.

---

## 6. Reportes (`/reportes`)

### GET `/reportes/dashboard`
Retorna datos para el dashboard.

**Response 200:**
```json
{
  "facturacionMesActual": 150000.00,
  "facturacionMesAnterior": 120000.00,
  "comprobantesEmitidosMes": 45,
  "clientesActivos": 32,
  "productosActivos": 18,
  "proximoVencimientoCae": "2025-02-15"
}
```

### GET `/reportes/facturacion-mensual`
Facturación mensual del último año.

**Response 200:**
```json
{
  "data": [
    {
      "mes": "2025-01",
      "totalFacturado": 150000.00,
      "cantidadComprobantes": 45
    },
    ...
  ]
}
```

---

## 7. Configuración (`/me`, `/tenant`, `/puntos-venta`)

### GET `/me`
Perfil del usuario actual.

### PUT `/me`
Actualiza perfil del usuario.

### PUT `/me/password`
Cambia contraseña del usuario.

### GET `/tenant`
Datos fiscales del tenant.

### PUT `/tenant`
Actualiza datos fiscales.

### GET `/puntos-venta`
Lista puntos de venta del tenant.

### POST `/puntos-venta`
Crea nuevo punto de venta.

---

## 8. Importación (`/import`)

### POST `/import/clientes/preview`
Preview de importación de clientes desde CSV/Excel.

### POST `/import/clientes/confirm`
Confirma importación de clientes.

### GET `/import/plantillas/clientes`
Descarga plantilla CSV/Excel para clientes.

### POST `/import/productos/preview`
Preview de importación de productos.

### POST `/import/productos/confirm`
Confirma importación de productos.

### GET `/import/plantillas/productos`
Descarga plantilla para productos.

---

## 9. Catálogos (`/catalogos`)

### GET `/catalogos/monedas`
Lista monedas disponibles.

**Response:**
```json
[
  {
    "id": "...",
    "codigo": "ARS",
    "nombre": "Peso Argentino",
    "simbolo": "$",
    "isDefault": true
  },
  {
    "id": "...",
    "codigo": "USD",
    "nombre": "Dólar Estadounidense",
    "simbolo": "US$",
    "isDefault": false
  }
]
```

### GET `/catalogos/condiciones-iva`
**Response:**
```json
[
  { "codigo": "RI", "descripcion": "Responsable Inscripto" },
  { "codigo": "MO", "descripcion": "Monotributista" },
  { "codigo": "CF", "descripcion": "Consumidor Final" },
  { "codigo": "EX", "descripcion": "Exento" },
  { "codigo": "NR", "descripcion": "No Responsable" }
]
```

### GET `/catalogos/tipos-documento`
**Response:**
```json
[
  { "codigo": "CUIT", "descripcion": "CUIT", "longitud": 11 },
  { "codigo": "CUIL", "descripcion": "CUIL", "longitud": 11 },
  { "codigo": "DNI", "descripcion": "DNI", "longitud": 8 }
]
```

### GET `/catalogos/unidades-medida`
**Response:**
```json
[
  { "codigo": "UN", "descripcion": "Unidad" },
  { "codigo": "HS", "descripcion": "Hora" },
  { "codigo": "MES", "descripcion": "Mes" },
  { "codigo": "KG", "descripcion": "Kilogramo" },
  { "codigo": "LT", "descripcion": "Litro" },
  { "codigo": "MT", "descripcion": "Metro" },
  { "codigo": "M2", "descripcion": "Metro cuadrado" },
  { "codigo": "SRV", "descripcion": "Servicio" }
]
```

### GET `/catalogos/alicuotas-iva`
**Response:**
```json
[
  { "valor": 21.00, "descripcion": "21%" },
  { "valor": 10.50, "descripcion": "10.5%" },
  { "valor": 27.00, "descripcion": "27%" },
  { "valor": 0, "descripcion": "0% - Exento" }
]
```

---

## Resumen de Endpoints

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| **Auth** |
| POST | /auth/register | Registro |
| POST | /auth/login | Login |
| POST | /auth/refresh | Refresh token |
| POST | /auth/verify-email | Verificar email |
| POST | /auth/forgot-password | Recuperar contraseña |
| POST | /auth/reset-password | Restablecer contraseña |
| **Clientes** |
| GET | /clientes | Listar |
| GET | /clientes/{id} | Obtener |
| POST | /clientes | Crear |
| PUT | /clientes/{id} | Actualizar |
| PATCH | /clientes/{id}/toggle-active | Activar/Desactivar |
| DELETE | /clientes/{id} | Eliminar |
| **Productos** |
| GET | /productos | Listar |
| GET | /productos/{id} | Obtener |
| POST | /productos | Crear |
| PUT | /productos/{id} | Actualizar |
| DELETE | /productos/{id} | Eliminar |
| GET | /productos/{id}/descuentos | Listar descuentos |
| POST | /productos/{id}/descuentos | Crear descuento |
| DELETE | /productos/{id}/descuentos/{did} | Eliminar descuento |
| **Comprobantes** |
| GET | /comprobantes | Listar |
| GET | /comprobantes/{id} | Obtener |
| POST | /comprobantes | Emitir |
| GET | /comprobantes/{id}/pdf | Descargar PDF |
| POST | /comprobantes/{id}/enviar-email | Enviar email |
| DELETE | /comprobantes/{id} | Eliminar borrador |
| **Reportes** |
| GET | /reportes/dashboard | Dashboard |
| GET | /reportes/facturacion-mensual | Facturación mensual |
| **Configuración** |
| GET | /me | Perfil |
| PUT | /me | Actualizar perfil |
| PUT | /me/password | Cambiar contraseña |
| GET | /tenant | Datos fiscales |
| PUT | /tenant | Actualizar tenant |
| GET | /puntos-venta | Listar puntos venta |
| POST | /puntos-venta | Crear punto venta |
| **Importación** |
| POST | /import/clientes/preview | Preview clientes |
| POST | /import/clientes/confirm | Confirmar clientes |
| GET | /import/plantillas/clientes | Plantilla clientes |
| POST | /import/productos/preview | Preview productos |
| POST | /import/productos/confirm | Confirmar productos |
| GET | /import/plantillas/productos | Plantilla productos |
| **Catálogos** |
| GET | /catalogos/monedas | Monedas |
| GET | /catalogos/condiciones-iva | Condiciones IVA |
| GET | /catalogos/tipos-documento | Tipos documento |
| GET | /catalogos/unidades-medida | Unidades medida |
| GET | /catalogos/alicuotas-iva | Alícuotas IVA |

---

**Fin del documento**