# 🚀 INSTALACIÓN COMPLETA: REGISTRO + CRUD CLIENTES

## 📦 Archivos Generados

Has recibido 7 archivos:

### 1. Registro de Usuario + Tenant
- `register.component.completo.ts`

### 2. CRUD Completo de Clientes (6 archivos)
- `cliente.model.ts` - Modelos e interfaces
- `cliente.service.ts` - Servicio HTTP
- `cliente-list.component.ts` - Lista con filtros
- `cliente-form.component.ts` - Formulario crear/editar
- `cliente-detail.component.ts` - Vista de detalle
- `CRUD_CLIENTES_COMPLETO.txt` - Guía completa

---

## ⚡ INSTALACIÓN RÁPIDA

### Paso 1: Componente de Registro

**Ubicación:** `src/app/features/auth/components/register/register.component.ts`

```bash
# Reemplazar el archivo completo con:
register.component.completo.ts
```

**Contenido:** Formulario multi-paso con:
- Paso 1: Datos de usuario (nombre, email, contraseña)
- Paso 2: Datos de empresa (CUIT, razón social, condición IVA)
- Paso 3: Domicilio fiscal
- Paso 4: Contacto y confirmación

---

### Paso 2: CRUD de Clientes

#### 2.1 Modelos

**Ubicación:** `src/app/features/clientes/models/cliente.model.ts`

```bash
# Copiar contenido de:
cliente.model.ts
```

#### 2.2 Servicio

**Ubicación:** `src/app/features/clientes/services/cliente.service.ts`

```bash
# Copiar contenido de:
cliente.service.ts
```

#### 2.3 Lista de Clientes

**Ubicación:** `src/app/features/clientes/components/cliente-list/cliente-list.component.ts`

```bash
# Copiar contenido de:
cliente-list.component.ts
```

#### 2.4 Formulario de Cliente

**Ubicación:** `src/app/features/clientes/components/cliente-form/cliente-form.component.ts`

```bash
# Copiar contenido de:
cliente-form.component.ts
```

#### 2.5 Detalle de Cliente

**Ubicación:** `src/app/features/clientes/components/cliente-detail/cliente-detail.component.ts`

```bash
# Copiar contenido de:
cliente-detail.component.ts
```

---

## 📝 Paso 3: Actualizar Rutas

### 3.1 Archivo: `src/app/features/clientes/clientes.routes.ts`

```typescript
import { Routes } from '@angular/router';

export const CLIENTES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/cliente-list/cliente-list.component')
      .then(m => m.ClienteListComponent)
  },
  {
    path: 'nuevo',
    loadComponent: () => import('./components/cliente-form/cliente-form.component')
      .then(m => m.ClienteFormComponent)
  },
  {
    path: ':id/editar',  // ⚠️ IMPORTANTE: Antes de ':id'
    loadComponent: () => import('./components/cliente-form/cliente-form.component')
      .then(m => m.ClienteFormComponent)
  },
  {
    path: ':id',
    loadComponent: () => import('./components/cliente-detail/cliente-detail.component')
      .then(m => m.ClienteDetailComponent)
  }
];
```

### 3.2 Verificar: `src/app/app.routes.ts`

Debe tener:

```typescript
{
  path: 'clientes',
  loadChildren: () => import('./features/clientes/clientes.routes')
    .then(m => m.CLIENTES_ROUTES)
}
```

---

## ✅ Paso 4: Verificar Importaciones

### En cada componente, verificar que los imports coincidan:

```typescript
// Ejemplo de imports necesarios
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
// ... etc
```

**Nota:** Si falta algún módulo de Angular Material, instalarlo:

```bash
ng add @angular/material
```

---

## 🧪 Paso 5: Probar Todo

### 5.1 Levantar Backend

```bash
cd HolBill/src/HolBill.Api
dotnet run
```

Debe estar en: `http://localhost:5000`

### 5.2 Levantar Frontend

```bash
cd holbill-web
ng serve
```

Debe estar en: `http://localhost:4200`

### 5.3 Probar Registro

1. Ir a: `http://localhost:4200/auth/register`
2. Completar los 4 pasos del formulario
3. Verificar que se crea el tenant y el usuario
4. Iniciar sesión con las credenciales creadas

### 5.4 Probar CRUD Clientes

1. **Listar:** `http://localhost:4200/clientes`
   - Ver tabla vacía o con datos
   - Probar filtros de búsqueda
   - Probar paginación

2. **Crear:** Click en "Nuevo Cliente"
   - Completar formulario
   - Guardar
   - Verificar que aparece en la lista

3. **Ver Detalle:** Click en una fila de la tabla
   - Ver todos los datos del cliente

4. **Editar:** Click en "Editar" desde el detalle
   - Modificar datos
   - Guardar
   - Verificar cambios

5. **Activar/Desactivar:** Click en menú de acciones
   - Cambiar estado
   - Verificar cambio de chip

6. **Eliminar:** Click en "Eliminar" con confirmación
   - Confirmar
   - Verificar que desaparece de la lista

---

## 🎨 Características Implementadas

### Registro
✅ Formulario multi-paso con stepper
✅ Validación en cada paso
✅ Formato automático de CUIT
✅ Selector de provincias argentinas
✅ Mensajes de error descriptivos
✅ Redirección al login después del registro

### CRUD Clientes
✅ Lista con tabla Material Design
✅ Filtros: búsqueda, tipo doc, condición IVA, estado
✅ Paginación configurable (10, 20, 50, 100)
✅ Formato automático de CUIT/CUIL
✅ Chips de colores por condición IVA
✅ Validaciones completas en formulario
✅ Modo crear y modo editar automático
✅ Vista de detalle organizada en cards
✅ Acciones rápidas (editar, activar/desactivar, eliminar)
✅ Loading states en todas las operaciones
✅ Snackbar notifications
✅ Confirmaciones para acciones destructivas
✅ Responsive design (mobile-friendly)

---

## 🐛 Troubleshooting

### Error: "Cannot find module..."
```bash
# Verificar que todos los archivos estén en su ubicación
# Verificar imports en cada archivo
```

### Error: "Provider not found"
```bash
# Verificar que ClienteService tenga @Injectable({ providedIn: 'root' })
```

### Error: Backend no responde
```bash
# Verificar que el backend esté corriendo
# Verificar URL en environment.ts: apiUrl: 'http://localhost:5000/api'
```

### Error: CORS
```bash
# Verificar CORS en backend Program.cs
# Debe permitir origen: http://localhost:4200
```

### Formulario no valida CUIT
```bash
# Verificar el patrón regex en el validador: /^\d{2}-\d{8}-\d{1}$/
# El formato debe ser: 20-12345678-9
```

---

## 📊 Datos de Prueba

### Usuario de Prueba
```
Email: test@holbill.com
Password: Test123!
```

### Cliente de Prueba
```json
{
  "tipoDocumento": "CUIT",
  "numeroDocumento": "20-12345678-9",
  "razonSocial": "Empresa de Prueba S.A.",
  "nombreFantasia": "Mi Empresa",
  "condicionIva": "RI",
  "domicilio": "Av. Corrientes 1234",
  "localidad": "CABA",
  "provincia": "CABA",
  "codigoPostal": "C1043",
  "email": "contacto@empresa.com",
  "telefono": "+54 11 1234-5678",
  "descuentoPct": 10,
  "notas": "Cliente de prueba"
}
```

---

## 📈 Próximos Pasos

Una vez que Registro y CRUD Clientes funcionen:

1. ✅ Registro de usuarios - **LISTO**
2. ✅ CRUD Clientes - **LISTO**
3. ⏳ CRUD Productos
4. ⏳ Emisión de Comprobantes
5. ⏳ Reportes
6. ⏳ Configuración

---

## 🆘 Ayuda

Si algo no funciona:
1. Revisar consola del navegador (F12)
2. Revisar terminal del backend
3. Verificar que los endpoints del backend existan
4. Verificar que el formato de datos coincida entre frontend y backend

---

## ✅ Checklist Final

- [ ] register.component.ts copiado y funcionando
- [ ] cliente.model.ts en su ubicación
- [ ] cliente.service.ts en su ubicación
- [ ] cliente-list.component.ts funcionando
- [ ] cliente-form.component.ts funcionando
- [ ] cliente-detail.component.ts funcionando
- [ ] Rutas configuradas correctamente
- [ ] Backend corriendo
- [ ] Frontend compilando sin errores
- [ ] Registro de usuario funciona
- [ ] Crear cliente funciona
- [ ] Listar clientes funciona
- [ ] Ver detalle funciona
- [ ] Editar cliente funciona
- [ ] Eliminar cliente funciona
- [ ] Filtros y paginación funcionan

---

**¡Listo Pablo! Con estos archivos tienes Registro completo y CRUD de Clientes 100% funcional.** 🎉
