# 📘 GUÍA COMPLETA DE INSTALACIÓN - HOLBILL FRONTEND

## ✅ Opción A: Instalación Automática (Recomendada)

### Paso 1: Ejecutar el Script
```powershell
# En PowerShell
.\generar-proyecto-angular.ps1
```

El script:
- ✅ Verifica Angular CLI
- ✅ Crea el proyecto base
- ✅ Instala dependencias
- ✅ Configura la estructura

### Paso 2: Copiar Código Fuente

Tienes 4 archivos de código fuente:
- `holbill-angular-codigo-PARTE-1.txt`
- `holbill-angular-codigo-PARTE-2.txt`
- `holbill-angular-codigo-PARTE-3.txt`
- `holbill-angular-codigo-PARTE-4-FINAL.txt`

**Cada archivo indica la ruta donde copiar el código**

Ejemplo:
```
# ========== src/app/app.component.ts ==========
[CÓDIGO AQUÍ]
```

Significa: Crear/editar el archivo `holbill-web/src/app/app.component.ts` con ese código

### Paso 3: Ejecutar

```bash
cd holbill-web
ng serve
```

Abrir: http://localhost:4200

---

## 🔧 Opción B: Instalación Manual

### 1. Crear Proyecto

```bash
ng new holbill-web --routing --style=scss --standalone --ssr=false
cd holbill-web
```

### 2. Instalar Dependencias

```bash
npm install @angular/material @angular/cdk
npm install @ngx-translate/core @ngx-translate/http-loader
```

### 3. Crear Estructura de Carpetas

```bash
# Windows PowerShell
$folders = @(
    "src/app/core/services",
    "src/app/core/guards",
    "src/app/core/interceptors",
    "src/app/core/models",
    "src/app/shared/pipes",
    "src/app/layout/main-layout",
    "src/app/layout/sidebar",
    "src/app/layout/header",
    "src/app/features/auth/components/login",
    "src/app/features/auth/components/register",
    "src/app/features/auth/components/forgot-password",
    "src/app/features/dashboard/components",
    "src/app/features/clientes/components/cliente-list",
    "src/app/features/clientes/components/cliente-form",
    "src/app/features/clientes/components/cliente-detail",
    "src/app/features/productos/components",
    "src/app/features/comprobantes/components",
    "src/app/features/reportes/components",
    "src/app/features/configuracion/components"
)

foreach ($folder in $folders) {
    New-Item -ItemType Directory -Path $folder -Force
}
```

```bash
# Linux/Mac
mkdir -p src/app/{core/{services,guards,interceptors,models},shared/pipes,layout/{main-layout,sidebar,header},features/{auth/components/{login,register,forgot-password},dashboard/components,clientes/components/{cliente-list,cliente-form,cliente-detail},productos/components,comprobantes/components,reportes/components,configuracion/components}}
```

### 4. Copiar Código Fuente

Revisar los 4 archivos de código fuente (PARTE-1, PARTE-2, PARTE-3, PARTE-4-FINAL) y copiar cada sección a su ubicación correspondiente.

### 5. Actualizar tsconfig.json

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

### 6. Verificar Dependencias

```bash
npm install
```

### 7. Ejecutar

```bash
ng serve
```

---

## 📋 Checklist de Verificación

Después de la instalación, verificar:

### Archivos Core
- [ ] `src/app/core/services/api.service.ts`
- [ ] `src/app/core/services/auth.service.ts`
- [ ] `src/app/core/services/storage.service.ts`
- [ ] `src/app/core/guards/auth.guard.ts`
- [ ] `src/app/core/interceptors/auth.interceptor.ts`
- [ ] `src/app/core/interceptors/error.interceptor.ts`
- [ ] `src/app/core/models/api-response.model.ts`
- [ ] `src/app/core/models/user.model.ts`

### Archivos Layout
- [ ] `src/app/layout/main-layout/main-layout.component.ts`
- [ ] `src/app/layout/sidebar/sidebar.component.ts`
- [ ] `src/app/layout/header/header.component.ts`

### Archivos Features - Auth
- [ ] `src/app/features/auth/auth.routes.ts`
- [ ] `src/app/features/auth/components/login/login.component.ts`
- [ ] `src/app/features/auth/components/register/register.component.ts`
- [ ] `src/app/features/auth/components/forgot-password/forgot-password.component.ts`

### Archivos Features - Dashboard
- [ ] `src/app/features/dashboard/dashboard.routes.ts`
- [ ] `src/app/features/dashboard/components/dashboard.component.ts`

### Archivos Features - Clientes
- [ ] `src/app/features/clientes/clientes.routes.ts`
- [ ] `src/app/features/clientes/components/cliente-list/cliente-list.component.ts`
- [ ] `src/app/features/clientes/components/cliente-form/cliente-form.component.ts`
- [ ] `src/app/features/clientes/components/cliente-detail/cliente-detail.component.ts`

### Archivos Raíz
- [ ] `src/app/app.component.ts`
- [ ] `src/app/app.config.ts`
- [ ] `src/app/app.routes.ts`
- [ ] `src/index.html`
- [ ] `src/main.ts`
- [ ] `src/styles.scss`
- [ ] `src/environments/environment.ts`
- [ ] `src/environments/environment.prod.ts`

---

## 🧪 Probar la Instalación

### 1. Verificar que compila
```bash
ng build
```

Debe completar sin errores.

### 2. Iniciar servidor
```bash
ng serve
```

Debe mostrar:
```
** Angular Live Development Server is listening on localhost:4200 **
```

### 3. Abrir navegador
```
http://localhost:4200
```

Debe mostrar la pantalla de login.

### 4. Probar rutas
- Login: http://localhost:4200/auth/login ✅
- Dashboard (requiere login): http://localhost:4200/dashboard
- Clientes (requiere login): http://localhost:4200/clientes

---

## 🔌 Configurar Conexión con Backend

### 1. Verificar Backend está corriendo
```bash
# En la carpeta del backend
cd HolBill/src/HolBill.Api
dotnet run
```

Debe estar escuchando en: http://localhost:5000

### 2. Configurar URL en Frontend

Editar `src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api', // ← Verificar esta URL
  // ...
};
```

### 3. Verificar CORS en Backend

En `Program.cs` del backend debe tener:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        builder => builder
            .WithOrigins("http://localhost:4200")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials());
});

// ...

app.UseCors("AllowAngular");
```

---

## 🎨 Personalización

### Cambiar Colores del Tema

Editar `src/styles.scss`:

```scss
$holbill-primary: mat.define-palette(mat.$deep-purple-palette);
$holbill-accent: mat.define-palette(mat.$amber-palette);
```

Colores disponibles:
- `$red-palette`
- `$pink-palette`
- `$purple-palette`
- `$deep-purple-palette`
- `$indigo-palette`
- `$blue-palette`
- `$light-blue-palette`
- `$cyan-palette`
- `$teal-palette`
- `$green-palette`
- `$light-green-palette`
- `$lime-palette`
- `$yellow-palette`
- `$amber-palette`
- `$orange-palette`
- `$deep-orange-palette`

---

## ⚠️ Troubleshooting

### Error: "Cannot find module '@angular/material'"
```bash
npm install @angular/material @angular/cdk
```

### Error: "Path alias not working"
Reiniciar el servidor de desarrollo:
```bash
# Ctrl+C para detener
ng serve
```

### Error de compilación TypeScript
```bash
npm install typescript@~5.5.4 --save-dev
```

### CORS Error
Verificar:
1. Backend está corriendo
2. URL en `environment.ts` es correcta
3. CORS está configurado en el backend

### El login no funciona
Verificar:
1. Backend está corriendo en http://localhost:5000
2. Hay usuarios registrados en la BD
3. Credenciales son correctas
4. Network tab en DevTools muestra las peticiones

---

## 📞 Soporte

Si tienes problemas:
1. Revisar esta guía
2. Verificar que todos los archivos estén en su lugar
3. Revisar la consola del navegador (F12)
4. Revisar la terminal donde corre `ng serve`

---

## ✅ Resumen

1. ✅ Ejecutar script de generación
2. ✅ Copiar archivos de código
3. ✅ npm install
4. ✅ ng serve
5. ✅ Probar login en http://localhost:4200

**¡Listo para desarrollar!** 🎉

---

**Versión:** 1.0  
**Fecha:** Enero 2026  
**Proyecto:** HolBill - Ecosistema HolSoft
