# ⚡ GUÍA RÁPIDA DE INICIO

## 1️⃣ Ejecutar el Script Generador

### Windows
```powershell
# Abrir PowerShell en la carpeta donde descargaste los scripts
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\generar-holbill-frontend.ps1
```

### Linux/Mac
```bash
# Instalar PowerShell Core primero si no lo tienes
brew install --cask powershell   # Mac
# o
sudo snap install powershell --classic  # Linux

# Ejecutar
pwsh ./generar-holbill-frontend.ps1
```

## 2️⃣ Iniciar la Aplicación

```bash
cd holbill-web
ng serve
```

Abre tu navegador en: **http://localhost:4200**

## 3️⃣ Probar el Login

**Usuario de prueba** (crear en el backend primero):
```
Email: test@holbill.com
Password: Test123!
```

## 📝 Estructura de Carpetas del Script

```
📁 Scripts de Generación/
├── generar-holbill-frontend.ps1    ← Script principal (ejecutar este)
├── scripts/
│   ├── generar-core.ps1             ← Genera servicios core
│   ├── generar-features.ps1         ← Genera módulos funcionales
│   ├── generar-layout.ps1           ← Genera layout
│   ├── generar-shared.ps1           ← Genera componentes compartidos
│   └── generar-config.ps1           ← Genera configuración
└── README.md                         ← Documentación completa
```

## ⚙️ Configurar URL del Backend

**Archivo:** `holbill-web/src/environments/environment.ts`

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api',  // ← Cambiar aquí si es necesario
  // ...
};
```

## 🎯 Qué Incluye el Proyecto Generado

### ✅ Funcional
- Login completo con JWT
- Guards de autenticación
- Interceptors HTTP
- Layout con sidebar y header
- Navegación entre módulos

### 📋 Plantillas Básicas (para completar)
- Dashboard
- Clientes (lista, form, detalle)
- Productos
- Comprobantes
- Reportes
- Configuración

## 🚀 Próximos Pasos Después de Generar

1. **Verificar que el backend esté corriendo:**
   ```bash
   cd ../HolBill/src/HolBill.Api
   dotnet run
   ```

2. **Probar el login en el frontend**

3. **Implementar módulos restantes:**
   - Copiar estructura de `features/clientes`
   - Adaptar para productos, comprobantes, etc.

4. **Agregar servicios HTTP:**
   ```bash
   ng generate service features/clientes/services/cliente
   ```

5. **Crear modelos TypeScript:**
   - Basarse en los DTOs del backend
   - Colocar en `features/[modulo]/models/`

## 💡 Tips

- Los componentes usan **standalone** (sin NgModules)
- El estado se maneja con **Angular Signals**
- **Lazy loading** está configurado en todas las rutas
- **Angular Material** ya está instalado y configurado

## ❓ Problemas Comunes

### "ng: command not found"
```bash
npm install -g @angular/cli@18
```

### "Cannot find module '@angular/material'"
```bash
cd holbill-web
npm install
```

### CORS Error al llamar al backend
Verificar que el backend tenga configurado CORS para http://localhost:4200

---

**¿Listo para empezar?** 🎉

```powershell
.\generar-holbill-frontend.ps1
```
