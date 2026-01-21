# 🚀 Generador de Proyecto HolBill Frontend

Este script genera automáticamente la estructura completa del proyecto Angular de HolBill.

## 📋 Requisitos Previos

1. **Node.js 18+** instalado
2. **Angular CLI 18** instalado globalmente:
   ```bash
   npm install -g @angular/cli@18
   ```
3. **PowerShell** (Windows) o **PowerShell Core** (Linux/Mac)

## 🎯 Uso del Script

### Windows (PowerShell)

```powershell
# Dar permisos de ejecución
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass

# Ejecutar el script
.\generar-holbill-frontend.ps1
```

### Windows (CMD)

```cmd
powershell -ExecutionPolicy Bypass -File generar-holbill-frontend.ps1
```

### Linux/Mac (PowerShell Core)

```bash
# Instalar PowerShell Core si no está instalado
# Ver: https://docs.microsoft.com/powershell/scripting/install/installing-powershell

# Ejecutar
pwsh ./generar-holbill-frontend.ps1
```

## 📁 Estructura Generada

```
holbill-web/
├── src/
│   ├── app/
│   │   ├── core/                    # Servicios singleton, guards, interceptors
│   │   │   ├── services/
│   │   │   │   ├── api.service.ts
│   │   │   │   ├── auth.service.ts
│   │   │   │   └── storage.service.ts
│   │   │   ├── guards/
│   │   │   │   └── auth.guard.ts
│   │   │   ├── interceptors/
│   │   │   │   ├── auth.interceptor.ts
│   │   │   │   └── error.interceptor.ts
│   │   │   └── models/
│   │   │       ├── api-response.model.ts
│   │   │       └── user.model.ts
│   │   │
│   │   ├── shared/                  # Componentes y utilidades reutilizables
│   │   │   ├── pipes/
│   │   │   │   ├── currency-ar.pipe.ts
│   │   │   │   └── cuit-format.pipe.ts
│   │   │
│   │   ├── layout/                  # Componentes de layout
│   │   │   ├── main-layout/
│   │   │   ├── sidebar/
│   │   │   └── header/
│   │   │
│   │   ├── features/                # Módulos funcionales (lazy loaded)
│   │   │   ├── auth/
│   │   │   │   ├── components/
│   │   │   │   │   ├── login/
│   │   │   │   │   ├── register/
│   │   │   │   │   └── forgot-password/
│   │   │   │   └── auth.routes.ts
│   │   │   │
│   │   │   ├── dashboard/
│   │   │   │   ├── components/
│   │   │   │   └── dashboard.routes.ts
│   │   │   │
│   │   │   ├── clientes/
│   │   │   │   ├── components/
│   │   │   │   ├── services/
│   │   │   │   ├── models/
│   │   │   │   └── clientes.routes.ts
│   │   │   │
│   │   │   ├── productos/
│   │   │   ├── comprobantes/
│   │   │   ├── reportes/
│   │   │   └── configuracion/
│   │   │
│   │   ├── app.component.ts
│   │   ├── app.config.ts
│   │   └── app.routes.ts
│   │
│   ├── environments/
│   │   ├── environment.ts
│   │   └── environment.prod.ts
│   │
│   ├── styles.scss
│   └── index.html
│
├── angular.json
├── package.json
└── tsconfig.json
```

## 🔧 Configuración del Backend

Por defecto, el proyecto apunta a:
- **Desarrollo:** `http://localhost:5000/api`
- **Producción:** `https://api.holbill.holzelconsulting.com/api`

Para cambiar la URL del backend, edita:
- `src/environments/environment.ts` (desarrollo)
- `src/environments/environment.prod.ts` (producción)

## 🚀 Ejecutar el Proyecto

```bash
# Navegar al directorio
cd holbill-web

# Instalar dependencias (si es necesario)
npm install

# Ejecutar en modo desarrollo
ng serve

# Abrir en el navegador
# http://localhost:4200
```

## 📦 Compilar para Producción

```bash
# Build de producción
ng build --configuration production

# Los archivos compilados estarán en dist/holbill-web
```

## 🎨 Características Implementadas

### ✅ Core
- [x] AuthService con JWT
- [x] ApiService (base HTTP)
- [x] StorageService
- [x] AuthGuard
- [x] AuthInterceptor
- [x] ErrorInterceptor

### ✅ Layout
- [x] MainLayoutComponent
- [x] SidebarComponent
- [x] HeaderComponent

### ✅ Features Base
- [x] Login completo funcional
- [x] Register (plantilla)
- [x] Forgot Password (plantilla)
- [x] Dashboard (plantilla)
- [x] Clientes (plantilla básica)

### ⏳ Pendiente de Completar
- [ ] Formularios completos de Registro
- [ ] CRUD completo de Clientes
- [ ] CRUD completo de Productos
- [ ] Emisión de Comprobantes
- [ ] Reportes
- [ ] Configuración

## 🛠️ Próximos Pasos

1. **Personalizar el login:** El login ya está funcional, solo necesitas:
   - Verificar que el backend esté corriendo
   - Usar credenciales válidas

2. **Implementar módulos restantes:**
   - Los archivos de rutas ya están creados
   - Solo falta implementar los componentes específicos

3. **Agregar servicios por feature:**
   ```bash
   # Ejemplo: crear servicio de clientes
   ng generate service features/clientes/services/cliente
   ```

4. **Agregar modelos TypeScript:**
   - Crear interfaces en `features/[modulo]/models/`
   - Basarse en los DTOs del backend

## 📝 Scripts Disponibles

| Comando | Descripción |
|---------|-------------|
| `ng serve` | Servidor de desarrollo |
| `ng build` | Compilar aplicación |
| `ng test` | Ejecutar tests unitarios |
| `ng lint` | Linter de código |
| `ng generate component [nombre]` | Generar componente |
| `ng generate service [nombre]` | Generar servicio |

## 🐛 Troubleshooting

### Error: "Angular CLI no está instalado"
```bash
npm install -g @angular/cli@18
```

### Error: "Cannot find module '@angular/material'"
```bash
cd holbill-web
npm install
```

### Error de permisos en PowerShell (Windows)
```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
```

### El backend no responde
1. Verificar que el backend esté ejecutándose
2. Verificar la URL en `src/environments/environment.ts`
3. Verificar CORS en el backend

## 📚 Documentación Adicional

- [Angular Documentation](https://angular.dev)
- [Angular Material](https://material.angular.io)
- [TypeScript Handbook](https://www.typescriptlang.org/docs)

## 🤝 Contribuir

Para agregar más funcionalidad:
1. Crear componente con Angular CLI
2. Agregar ruta en el módulo correspondiente
3. Implementar servicio si es necesario
4. Crear modelos TypeScript

## 📧 Soporte

Para cualquier duda o problema, contactar al equipo de desarrollo.

---

**Versión:** 1.0.0  
**Última actualización:** Enero 2026
