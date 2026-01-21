# 📦 INSTALACIÓN MANUAL (Plan B)

Si el script automático falla, sigue estos pasos para crear el proyecto manualmente.

## 1. Crear Proyecto Base

```bash
ng new holbill-web --routing --style=scss --standalone --strict
cd holbill-web
```

## 2. Instalar Dependencias

```bash
# Angular Material
ng add @angular/material

# Traducción
npm install @ngx-translate/core@15 @ngx-translate/http-loader@8 --save
```

## 3. Crear Estructura de Carpetas

```bash
# Core
mkdir -p src/app/core/services
mkdir -p src/app/core/guards
mkdir -p src/app/core/interceptors
mkdir -p src/app/core/models

# Shared
mkdir -p src/app/shared/components
mkdir -p src/app/shared/directives
mkdir -p src/app/shared/pipes

# Layout
mkdir -p src/app/layout/main-layout
mkdir -p src/app/layout/sidebar
mkdir -p src/app/layout/header

# Features
mkdir -p src/app/features/auth/components/login
mkdir -p src/app/features/auth/components/register
mkdir -p src/app/features/auth/components/forgot-password
mkdir -p src/app/features/dashboard/components
mkdir -p src/app/features/clientes/components/cliente-list
mkdir -p src/app/features/clientes/components/cliente-form
mkdir -p src/app/features/clientes/components/cliente-detail
```

## 4. Copiar Archivos

Después de crear las carpetas, copia los archivos generados por el script a las ubicaciones correspondientes.

### Archivos Core (src/app/core/)

**services/**
- `api.service.ts`
- `auth.service.ts`
- `storage.service.ts`

**guards/**
- `auth.guard.ts`

**interceptors/**
- `auth.interceptor.ts`
- `error.interceptor.ts`

**models/**
- `api-response.model.ts`
- `user.model.ts`

### Archivos Layout (src/app/layout/)

**main-layout/**
- `main-layout.component.ts`

**sidebar/**
- `sidebar.component.ts`

**header/**
- `header.component.ts`

### Archivos Features (src/app/features/)

**auth/**
- `auth.routes.ts`
- `components/login/login.component.ts`
- `components/register/register.component.ts`
- `components/forgot-password/forgot-password.component.ts`

**dashboard/**
- `dashboard.routes.ts`
- `components/dashboard.component.ts`

**clientes/**
- `clientes.routes.ts`
- `components/cliente-list/cliente-list.component.ts`
- `components/cliente-form/cliente-form.component.ts`
- `components/cliente-detail/cliente-detail.component.ts`

### Archivos Shared (src/app/shared/)

**pipes/**
- `currency-ar.pipe.ts`
- `cuit-format.pipe.ts`

### Archivos de Configuración (src/app/)

- `app.routes.ts`
- `app.config.ts`
- `app.component.ts`

### Archivos Raíz (src/)

- `environments/environment.ts`
- `environments/environment.prod.ts`
- `styles.scss`
- `index.html`

## 5. Configurar tsconfig.json

Agregar paths en `tsconfig.json`:

```json
{
  "compilerOptions": {
    // ... otras opciones
    "baseUrl": "./",
    "paths": {
      "@core/*": ["src/app/core/*"],
      "@shared/*": ["src/app/shared/*"],
      "@features/*": ["src/app/features/*"],
      "@layout/*": ["src/app/layout/*"],
      "@environments/*": ["src/environments/*"]
    }
  }
}
```

## 6. Verificar Instalación

```bash
# Compilar
ng build

# Ejecutar
ng serve
```

Si todo está correcto, deberías ver:
```
** Angular Live Development Server is listening on localhost:4200 **
```

## 7. Probar en el Navegador

Abrir: http://localhost:4200

Deberías ver la pantalla de login.

---

## 🆘 Solución de Problemas

### Error: "Cannot find module '@angular/material'"
```bash
npm install
ng add @angular/material
```

### Error: Path alias no funciona
Reiniciar el servidor de desarrollo:
```bash
# Ctrl+C para detener
ng serve
```

### Error de compilación TypeScript
Verificar que `typescript` sea versión ~5.5:
```bash
npm install typescript@~5.5.4 --save-dev
```

### Componentes de Material no se ven
Verificar que `src/styles.scss` tenga:
```scss
@import "@angular/material/prebuilt-themes/indigo-pink.css";
```

---

**Nota:** Esta es la instalación manual. Es más rápido usar el script automático cuando funciona correctamente.
