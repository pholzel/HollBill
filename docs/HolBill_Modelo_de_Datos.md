# HolBill - Modelo de Datos v1.0

**Documento:** Modelo de Datos  
**Versión:** 1.0  
**Fecha:** Diciembre 2025  
**Estado:** Borrador inicial

---

## 1. Diagrama ER Simplificado

```
Tenants (1) --< (N) Users
Tenants (1) --< (N) Clientes
Tenants (1) --< (N) Productos
Tenants (1) --< (N) PuntosVenta
PuntosVenta (1) --< (N) SecuenciasComprobante
Clientes (1) --< (N) Comprobantes
PuntosVenta (1) --< (N) Comprobantes
Monedas (1) --< (N) Comprobantes
Comprobantes (1) --< (N) ComprobanteDetalles
Productos (1) --< (N) DescuentosCantidad
Productos (1) --< (N) ComprobanteDetalles
Comprobantes (1) --< (N) Comprobantes (autorelación para NC/ND)
```

---

## 2. Tablas Principales

### 2.1 Tenants

Tabla para multi-tenancy. Cada tenant representa una empresa registrada.

| Campo | Tipo | Restricciones | Descripción |
|-------|------|---------------|-------------|
| Id | GUID | PK | Identificador único |
| CUIT | VARCHAR(11) | UNIQUE, NOT NULL | CUIT de la empresa |
| RazonSocial | VARCHAR(150) | NOT NULL | Razón social |
| CondicionIva | VARCHAR(3) | NOT NULL | RI, MO, CF, EX, NR |
| Domicilio | VARCHAR(200) | - | Domicilio fiscal |
| FechaInicioActividades | DATE | NOT NULL | Inicio de actividades |
| Plan | VARCHAR(20) | NOT NULL | FREE, BASIC, PRO, ENTERPRISE |
| Email | VARCHAR(100) | NOT NULL | Email de contacto |
| Telefono | VARCHAR(20) | - | Teléfono |
| CreatedAt | TIMESTAMP | NOT NULL | Fecha creación |
| UpdatedAt | TIMESTAMP | - | Fecha actualización |

**Índices:**
- `IX_Tenants_CUIT` (UNIQUE)
- `IX_Tenants_Email`

---

### 2.2 Users

Usuarios del sistema. Relacionados con un tenant.

| Campo | Tipo | Restricciones | Descripción |
|-------|------|---------------|-------------|
| Id | GUID | PK | Identificador único |
| TenantId | GUID | FK Tenants, NOT NULL | Tenant al que pertenece |
| Email | VARCHAR(100) | UNIQUE, NOT NULL | Email (login) |
| PasswordHash | VARCHAR(255) | NOT NULL | Hash Argon2 |
| Nombre | VARCHAR(100) | NOT NULL | Nombre completo |
| Rol | VARCHAR(20) | NOT NULL | OWNER, ADMIN, USER, READONLY |
| EmailVerificado | BOOLEAN | DEFAULT FALSE | Email verificado |
| TokenVerificacion | VARCHAR(255) | - | Token verificación email |
| TokenRecuperacion | VARCHAR(255) | - | Token recuperación password |
| TokenExpiracion | TIMESTAMP | - | Expiración token |
| RefreshToken | VARCHAR(500) | - | Refresh token JWT |
| RefreshTokenExpiracion | TIMESTAMP | - | Expiración refresh token |
| UltimoLogin | TIMESTAMP | - | Último login |
| IsActive | BOOLEAN | DEFAULT TRUE | Usuario activo |
| IsDeleted | BOOLEAN | DEFAULT FALSE | Soft delete |
| CreatedAt | TIMESTAMP | NOT NULL | Fecha creación |
| UpdatedAt | TIMESTAMP | - | Fecha actualización |
| CreatedBy | GUID | FK Users | Usuario creador |
| UpdatedBy | GUID | FK Users | Usuario modificador |

**Índices:**
- `IX_Users_Email` (UNIQUE)
- `IX_Users_TenantId`
- `IX_Users_RefreshToken`

---

### 2.3 Clientes

Clientes de cada tenant.

| Campo | Tipo | Restricciones | Descripción |
|-------|------|---------------|-------------|
| Id | GUID | PK | Identificador único |
| TenantId | GUID | FK Tenants, NOT NULL | Tenant propietario |
| TipoDocumento | VARCHAR(4) | NOT NULL | CUIT, CUIL, DNI |
| NumeroDocumento | VARCHAR(15) | NOT NULL | Número de documento |
| RazonSocial | VARCHAR(150) | NOT NULL | Razón social o nombre |
| CondicionIva | VARCHAR(3) | NOT NULL | RI, MO, CF, EX, NR |
| Domicilio | VARCHAR(200) | - | Domicilio |
| Localidad | VARCHAR(100) | - | Localidad |
| Provincia | VARCHAR(100) | - | Provincia |
| CodigoPostal | VARCHAR(10) | - | Código postal |
| Email | VARCHAR(100) | - | Email |
| Telefono | VARCHAR(20) | - | Teléfono |
| DescuentoPct | DECIMAL(5,2) | CHECK >= 0 AND <= 100 | Descuento automático % |
| Notas | TEXT | - | Notas internas |
| IsActive | BOOLEAN | DEFAULT TRUE | Cliente activo |
| IsDeleted | BOOLEAN | DEFAULT FALSE | Soft delete |
| CreatedAt | TIMESTAMP | NOT NULL | Fecha creación |
| UpdatedAt | TIMESTAMP | - | Fecha actualización |
| CreatedBy | GUID | FK Users | Usuario creador |
| UpdatedBy | GUID | FK Users | Usuario modificador |

**Índices:**
- `IX_Clientes_Documento` (TenantId, TipoDocumento, NumeroDocumento) UNIQUE
- `IX_Clientes_TenantId_IsDeleted`
- `IX_Clientes_RazonSocial`

---

### 2.4 Productos

Productos o servicios de cada tenant.

| Campo | Tipo | Restricciones | Descripción |
|-------|------|---------------|-------------|
| Id | GUID | PK | Identificador único |
| TenantId | GUID | FK Tenants, NOT NULL | Tenant propietario |
| Codigo | VARCHAR(50) | NOT NULL | Código del producto |
| Descripcion | VARCHAR(200) | NOT NULL | Descripción |
| UnidadMedida | VARCHAR(10) | NOT NULL | UN, HS, MES, KG, etc. |
| Precio | DECIMAL(15,2) | NOT NULL | Precio unitario |
| AlicuotaIva | DECIMAL(5,2) | NOT NULL | Alícuota IVA (21, 10.5, 0) |
| IsActive | BOOLEAN | DEFAULT TRUE | Producto activo |
| IsDeleted | BOOLEAN | DEFAULT FALSE | Soft delete |
| CreatedAt | TIMESTAMP | NOT NULL | Fecha creación |
| UpdatedAt | TIMESTAMP | - | Fecha actualización |
| CreatedBy | GUID | FK Users | Usuario creador |
| UpdatedBy | GUID | FK Users | Usuario modificador |

**Índices:**
- `IX_Productos_Codigo` (TenantId, Codigo) UNIQUE
- `IX_Productos_TenantId_IsDeleted`
- `IX_Productos_Descripcion`

---

### 2.5 DescuentosCantidad

Descuentos por cantidad para productos.

| Campo | Tipo | Restricciones | Descripción |
|-------|------|---------------|-------------|
| Id | GUID | PK | Identificador único |
| ProductoId | GUID | FK Productos, NOT NULL | Producto |
| CantidadDesde | INT | NOT NULL | Cantidad mínima |
| DescuentoPct | DECIMAL(5,2) | NOT NULL | Porcentaje descuento |
| CreatedAt | TIMESTAMP | NOT NULL | Fecha creación |
| UpdatedAt | TIMESTAMP | - | Fecha actualización |

**Índices:**
- `IX_DescuentosCantidad_ProductoId`

---

### 2.6 PuntosVenta

Puntos de venta de cada tenant para facturación.

| Campo | Tipo | Restricciones | Descripción |
|-------|------|---------------|-------------|
| Id | GUID | PK | Identificador único |
| TenantId | GUID | FK Tenants, NOT NULL | Tenant propietario |
| Numero | INT | NOT NULL | Número punto venta (1-9999) |
| Descripcion | VARCHAR(100) | - | Descripción del PV |
| IsDefault | BOOLEAN | DEFAULT FALSE | PV por defecto |
| IsActive | BOOLEAN | DEFAULT TRUE | PV activo |
| CreatedAt | TIMESTAMP | NOT NULL | Fecha creación |
| UpdatedAt | TIMESTAMP | - | Fecha actualización |

**Índices:**
- `IX_PuntosVenta_TenantId_Numero` (UNIQUE)

---

### 2.7 SecuenciasComprobante

Secuencias de numeración para cada tipo de comprobante por punto de venta.

| Campo | Tipo | Restricciones | Descripción |
|-------|------|---------------|-------------|
| Id | GUID | PK | Identificador único |
| PuntoVentaId | GUID | FK PuntosVenta, NOT NULL | Punto de venta |
| TipoComprobante | VARCHAR(3) | NOT NULL | FA, FB, FC, NCA, etc. |
| UltimoNumero | INT | NOT NULL | Último número emitido |
| CreatedAt | TIMESTAMP | NOT NULL | Fecha creación |
| UpdatedAt | TIMESTAMP | - | Fecha actualización |

**Índices:**
- `IX_SecuenciasComprobante` (PuntoVentaId, TipoComprobante) UNIQUE

---

### 2.8 Monedas

Catálogo de monedas del sistema.

| Campo | Tipo | Restricciones | Descripción |
|-------|------|---------------|-------------|
| Id | GUID | PK | Identificador único |
| Codigo | VARCHAR(3) | UNIQUE, NOT NULL | ARS, USD, EUR, etc. |
| Nombre | VARCHAR(50) | NOT NULL | Nombre de la moneda |
| Simbolo | VARCHAR(5) | NOT NULL | $, US$, €, etc. |
| CodigoArca | VARCHAR(5) | NOT NULL | Código ARCA/AFIP |
| IsDefault | BOOLEAN | DEFAULT FALSE | Moneda por defecto |
| IsActive | BOOLEAN | DEFAULT TRUE | Moneda activa |
| CreatedAt | TIMESTAMP | NOT NULL | Fecha creación |

**Índices:**
- `IX_Monedas_Codigo` (UNIQUE)

---

### 2.9 Comprobantes

Comprobantes fiscales emitidos.

| Campo | Tipo | Restricciones | Descripción |
|-------|------|---------------|-------------|
| Id | GUID | PK | Identificador único |
| TenantId | GUID | FK Tenants, NOT NULL | Tenant propietario |
| TipoComprobante | VARCHAR(3) | NOT NULL | FA, FB, FC, NCA, etc. |
| NumeroComprobante | INT | - | Número del comprobante |
| Fecha | DATE | NOT NULL | Fecha de emisión |
| PuntoVentaId | GUID | FK PuntosVenta, NOT NULL | Punto de venta |
| ClienteId | GUID | FK Clientes | Cliente (si existe) |
| **Snapshot Cliente** | | | **Datos del cliente al momento** |
| ClienteTipoDoc | VARCHAR(4) | NOT NULL | Tipo documento cliente |
| ClienteNumeroDoc | VARCHAR(15) | NOT NULL | Número documento cliente |
| ClienteRazonSocial | VARCHAR(150) | NOT NULL | Razón social cliente |
| ClienteCondicionIva | VARCHAR(3) | NOT NULL | Condición IVA cliente |
| ClienteDomicilio | VARCHAR(200) | - | Domicilio cliente |
| **Moneda y Totales** | | | |
| MonedaId | GUID | FK Monedas, NOT NULL | Moneda |
| TipoCambio | DECIMAL(15,6) | NOT NULL, DEFAULT 1 | Tipo de cambio |
| Subtotal | DECIMAL(15,2) | NOT NULL | Subtotal sin IVA |
| TotalIva | DECIMAL(15,2) | NOT NULL | Total IVA |
| Total | DECIMAL(15,2) | NOT NULL | Total del comprobante |
| **ARCA/CAE** | | | |
| CAE | VARCHAR(14) | - | CAE de ARCA |
| CAEVencimiento | DATE | - | Vencimiento del CAE |
| **Estado** | | | |
| Estado | VARCHAR(20) | NOT NULL | BORRADOR, ERROR, EMITIDA, ENVIADA |
| ErrorMensaje | TEXT | - | Mensaje de error ARCA |
| **NC/ND Relacionadas** | | | |
| ComprobanteRelId | GUID | FK Comprobantes | Comprobante relacionado (para NC/ND) |
| **Observaciones** | | | |
| Observaciones | TEXT | - | Observaciones del comprobante |
| **Auditoría** | | | |
| IsDeleted | BOOLEAN | DEFAULT FALSE | Soft delete |
| CreatedAt | TIMESTAMP | NOT NULL | Fecha creación |
| UpdatedAt | TIMESTAMP | - | Fecha actualización |
| CreatedBy | GUID | FK Users | Usuario creador |
| UpdatedBy | GUID | FK Users | Usuario modificador |

**Índices:**
- `IX_Comprobantes_TenantId_Estado`
- `IX_Comprobantes_ClienteId`
- `IX_Comprobantes_PuntoVentaId_TipoComprobante_NumeroComprobante`
- `IX_Comprobantes_Fecha`
- `IX_Comprobantes_CAE`
- `IX_Comprobantes_ComprobanteRelId`

**Constraint:**
- `CHK_Comprobantes_Estado` CHECK (Estado IN ('BORRADOR', 'ERROR', 'EMITIDA', 'ENVIADA'))

---

### 2.10 ComprobanteDetalles

Líneas de detalle de cada comprobante.

| Campo | Tipo | Restricciones | Descripción |
|-------|------|---------------|-------------|
| Id | GUID | PK | Identificador único |
| ComprobanteId | GUID | FK Comprobantes, NOT NULL | Comprobante |
| Orden | INT | NOT NULL | Orden de la línea |
| ProductoId | GUID | FK Productos | Producto (si existe) |
| Codigo | VARCHAR(50) | - | Código del producto |
| Descripcion | VARCHAR(200) | NOT NULL | Descripción |
| Cantidad | DECIMAL(10,2) | NOT NULL | Cantidad |
| UnidadMedida | VARCHAR(10) | NOT NULL | Unidad de medida |
| PrecioUnitario | DECIMAL(15,2) | NOT NULL | Precio unitario |
| DescuentoPct | DECIMAL(5,2) | NOT NULL, DEFAULT 0 | Descuento % |
| DescuentoOrigen | VARCHAR(1) | - | C (cliente), P (producto), Q (cantidad), M (manual) |
| Subtotal | DECIMAL(15,2) | NOT NULL | Cantidad * PrecioUnitario * (1 - Descuento) |
| AlicuotaIva | DECIMAL(5,2) | NOT NULL | Alícuota IVA |
| MontoIva | DECIMAL(15,2) | NOT NULL | IVA calculado |
| Total | DECIMAL(15,2) | NOT NULL | Subtotal + MontoIva |
| CreatedAt | TIMESTAMP | NOT NULL | Fecha creación |

**Índices:**
- `IX_ComprobanteDetalles_ComprobanteId`
- `IX_ComprobanteDetalles_ProductoId`

---

### 2.11 PlanLimits

Límites por plan de suscripción.

| Campo | Tipo | Restricciones | Descripción |
|-------|------|---------------|-------------|
| Id | GUID | PK | Identificador único |
| Plan | VARCHAR(20) | UNIQUE, NOT NULL | FREE, BASIC, PRO, ENTERPRISE |
| MaxClientes | INT | NOT NULL | Máximo clientes |
| MaxProductos | INT | NOT NULL | Máximo productos |
| MaxComprobantes | INT | NOT NULL | Comprobantes por mes |
| MaxPuntosVenta | INT | NOT NULL | Máximo puntos de venta |
| MaxUsuarios | INT | NOT NULL | Máximo usuarios |
| CreatedAt | TIMESTAMP | NOT NULL | Fecha creación |

---

## 3. Relaciones Principales

### 3.1 Multi-tenancy
- Todas las entidades principales tienen `TenantId` (FK a Tenants)
- Query filters automáticos por tenant en EF Core
- Índices compuestos con TenantId para performance

### 3.2 Auditoría
- Entidades auditables implementan IAuditableEntity
- Campos: CreatedBy, UpdatedBy (FK a Users)
- Timestamps: CreatedAt, UpdatedAt automáticos

### 3.3 Soft Delete
- Todas las entidades principales tienen IsDeleted
- Nunca se eliminan físicamente registros
- Query filters para excluir deleted

### 3.4 Comprobantes → NC/ND
- Campo ComprobanteRelId (self-reference)
- Una Factura puede tener múltiples NC/ND
- NC/ND referencia al comprobante original

### 3.5 Snapshot de Cliente
- Comprobante guarda datos del cliente al momento
- Si cliente se modifica/elimina, comprobante mantiene datos originales
- Importante para cumplimiento fiscal

---

## 4. Convenciones y Reglas

### 4.1 Naming Conventions
- Tablas: PascalCase, plural (Clientes, Productos)
- Columnas: PascalCase (RazonSocial, NumeroDocumento)
- FKs: {EntidadRelacionada}Id (TenantId, ClienteId)
- Índices: IX_{Tabla}_{Campos}

### 4.2 Tipos de Datos
- IDs: GUID (UUID en PostgreSQL)
- Montos: DECIMAL(15,2)
- Porcentajes: DECIMAL(5,2)
- Strings cortos: VARCHAR con límite
- Strings largos: TEXT
- Fechas: DATE o TIMESTAMP

### 4.3 Constraints
- NOT NULL en campos obligatorios
- CHECK constraints para validaciones de negocio
- UNIQUE constraints compuestos (Tenant + campo único)
- DEFAULT values donde corresponda

### 4.4 Índices
- PK automático en Id
- FK automático por convención EF
- Índices compuestos para queries frecuentes
- Índices en campos de búsqueda (RazonSocial, Codigo, etc.)

---

## 5. Datos Iniciales (Seed Data)

### 5.1 Monedas
```sql
INSERT INTO Monedas (Id, Codigo, Nombre, Simbolo, CodigoArca, IsDefault, IsActive)
VALUES
('...', 'ARS', 'Peso Argentino', '$', 'PES', TRUE, TRUE),
('...', 'USD', 'Dólar Estadounidense', 'US$', 'DOL', FALSE, TRUE),
('...', 'EUR', 'Euro', '€', 'EUR', FALSE, TRUE);
```

### 5.2 PlanLimits
```sql
INSERT INTO PlanLimits (Id, Plan, MaxClientes, MaxProductos, MaxComprobantes, MaxPuntosVenta, MaxUsuarios)
VALUES
('...', 'FREE', 50, 50, 50, 1, 1),
('...', 'BASIC', 500, 500, 500, 3, 3),
('...', 'PRO', 9999, 9999, 9999, 10, 10),
('...', 'ENTERPRISE', 99999, 99999, 99999, 99, 99);
```

---

## 6. Migraciones

### 6.1 Comandos EF Core
```bash
# Crear migration
dotnet ef migrations add NombreMigration --project src/HolBill.Infrastructure --startup-project src/HolBill.API

# Aplicar migration
dotnet ef database update --project src/HolBill.Infrastructure --startup-project src/HolBill.API

# Revertir migration
dotnet ef database update NombreMigrationAnterior --project src/HolBill.Infrastructure --startup-project src/HolBill.API

# Generar script SQL
dotnet ef migrations script --project src/HolBill.Infrastructure --startup-project src/HolBill.API --output migration.sql
```

### 6.2 Naming Migrations
- Usar PascalCase descriptivo
- Incluir acción: Add, Update, Remove, Create
- Ejemplo: `AddSaldoPendienteToComprobantes`

---

**Fin del documento**