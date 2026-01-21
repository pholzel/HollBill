# Guía: Configurar appsettings.json

## 🔥 El Problema

**Error:** `JWT Secret no configurado` o valores por defecto como `"YOUR_SECRET_KEY_HERE"`

**Causa:** Los archivos `appsettings.json` tienen valores placeholder que deben reemplazarse con configuración real.

---

## ⚡ Solución Rápida

### Paso 1: Generar JWT Secret

**Opción A: Usar el script PowerShell**
```powershell
.\generate-jwt-secret.ps1
```

**Opción B: Generar manualmente en PowerShell**
```powershell
$bytes = New-Object byte[] 64
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$secret = [Convert]::ToBase64String($bytes)
Write-Host $secret
```

**Opción C: Online (solo para desarrollo)**
```
https://generate-secret.vercel.app/64
```

**Resultado:** Un string de ~85 caracteres, ejemplo:
```
xK7vP9mL2nQ5wR8tY6uI3oP0aS4dF7gH9jK1lZ3xC6vB8nM4qW5eR7tY9uI2oP0aS3dF6gH8jK0lZ
```

---

### Paso 2: Crear appsettings.Development.json

**Ubicación:** `src/HolBill.Api/appsettings.Development.json`

**Acción:** Crear este archivo con el contenido del archivo adjunto `appsettings.Development.json`

**IMPORTANTE:** Reemplazar `REEMPLAZAR_CON_SECRET_GENERADO_MINIMO_32_CARACTERES` con el secret generado en el Paso 1.

---

### Paso 3: Actualizar ConnectionString

En `appsettings.Development.json`, actualizar la contraseña de PostgreSQL:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=holbill;Username=holbill_user;Password=TU_PASSWORD_AQUI;Include Error Detail=true"
  }
}
```

Reemplaza `TU_PASSWORD_AQUI` con la contraseña que configuraste para PostgreSQL.

---

## 📋 Configuración Completa

### Archivo: appsettings.Development.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=holbill;Username=holbill_user;Password=holbill_dev_password;Include Error Detail=true"
  },
  "Jwt": {
    "Secret": "xK7vP9mL2nQ5wR8tY6uI3oP0aS4dF7gH9jK1lZ3xC6vB8nM4qW5eR7tY9uI2oP0aS3dF6gH8jK0lZ",
    "Issuer": "HolBill",
    "Audience": "HolBillApp",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  },
  "Email": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "UseSsl": true,
    "FromEmail": "noreply@holbill.local",
    "FromName": "HolBill (Dev)",
    "Username": "",
    "Password": ""
  }
}
```

**Notas:**
- ✅ ConnectionString con contraseña real
- ✅ JWT Secret único y seguro
- ✅ Email con credenciales vacías (no se enviarán emails en desarrollo)
- ✅ ARCA apunta a homologación (ambiente de pruebas)

---

## 🔐 Seguridad

### .gitignore

Asegúrate de que estos archivos estén en `.gitignore`:

```gitignore
# Configuración local (nunca subir)
appsettings.Development.json
appsettings.Production.json
appsettings.*.json

# Excepciones (estos SÍ se pueden subir)
!appsettings.json
```

### appsettings.json (Base)

Este archivo SÍ se sube a Git con valores placeholder:

```json
{
  "Jwt": {
    "Secret": "YOUR_SECRET_KEY_HERE_MINIMUM_32_CHARACTERS_LONG_FOR_SECURITY",
    "Issuer": "HolBill",
    "Audience": "HolBillApp"
  }
}
```

### appsettings.Development.json (Local)

Este archivo NO se sube a Git, contiene valores reales:

```json
{
  "Jwt": {
    "Secret": "xK7vP9mL2nQ5wR8tY6uI3oP0aS4dF7gH9jK1lZ3xC6vB8nM4qW5eR7tY9uI2oP0aS3dF6gH8jK0lZ",
    "Issuer": "HolBill",
    "Audience": "HolBillApp"
  }
}
```

---

## 📊 Jerarquía de Configuración

.NET carga configuración en este orden (el último sobrescribe):

1. `appsettings.json` (base, valores placeholder)
2. `appsettings.{Environment}.json` (específico del entorno)
3. Variables de entorno
4. User secrets (dotnet user-secrets)
5. Argumentos de línea de comandos

**En desarrollo:**
```
appsettings.json → appsettings.Development.json
```

**En producción:**
```
appsettings.json → appsettings.Production.json → Variables de Entorno
```

---

## 🧪 Verificar Configuración

### 1. Compilar
```powershell
dotnet build
```

Si falla con "JWT Secret no configurado", el archivo no está bien configurado.

### 2. Ejecutar
```powershell
cd src\HolBill.Api
dotnet run
```

Deberías ver:
```
[12:00:00 INF] Now listening on: https://localhost:7001
[12:00:00 INF] Now listening on: http://localhost:5000
```

Si ves: `InvalidOperationException: JWT Secret no configurado` → revisa el Paso 2.

### 3. Verificar en logs

Al iniciar, deberías ver en los logs que se cargó la configuración correctamente (sin errores de JWT).

---

## 🔧 Configuración de Email (Opcional)

Si quieres que se envíen emails reales en desarrollo:

### Gmail (Recomendado para desarrollo)

1. **Habilitar 2FA** en tu cuenta de Gmail
2. **Crear App Password:**
   - Ir a: https://myaccount.google.com/apppasswords
   - Crear password para "Correo" / "Otra app"
   - Copiar el password de 16 caracteres

3. **Actualizar appsettings.Development.json:**
```json
{
  "Email": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "UseSsl": true,
    "FromEmail": "tu-email@gmail.com",
    "FromName": "HolBill Dev",
    "Username": "tu-email@gmail.com",
    "Password": "abcd efgh ijkl mnop"
  }
}
```

**Notas:**
- Usa el App Password de 16 caracteres, NO tu contraseña normal
- Esto es solo para desarrollo/testing
- En producción usa un servicio profesional (SendGrid, AWS SES, etc.)

---

## 📚 Variables de Entorno (Alternativa)

En lugar de `appsettings.Development.json`, puedes usar variables de entorno:

### Windows (PowerShell)
```powershell
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=holbill;Username=holbill_user;Password=holbill_dev_password"
$env:Jwt__Secret="xK7vP9mL2nQ5wR8tY6uI3oP0aS4dF7gH9jK1lZ3xC6vB8nM4qW5eR7tY9uI2oP0aS3dF6gH8jK0lZ"
dotnet run
```

### Linux/Mac (Bash)
```bash
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=holbill;Username=holbill_user;Password=holbill_dev_password"
export Jwt__Secret="xK7vP9mL2nQ5wR8tY6uI3oP0aS4dF7gH9jK1lZ3xC6vB8nM4qW5eR7tY9uI2oP0aS3dF6gH8jK0lZ"
dotnet run
```

**Nota:** Los `:` se reemplazan por `__` (doble guion bajo) en variables de entorno.

---

## 🆘 Troubleshooting

### Error: "JWT Secret no configurado"

**Causa:** No existe `appsettings.Development.json` o tiene valores placeholder

**Solución:**
1. Verificar que existe: `src/HolBill.Api/appsettings.Development.json`
2. Verificar que `Jwt.Secret` NO sea `"YOUR_SECRET_KEY_HERE..."`
3. Verificar que el secret tenga al menos 32 caracteres

### Error: "Connection refused" (PostgreSQL)

**Causa:** PostgreSQL no está ejecutándose o la contraseña es incorrecta

**Solución:**
```powershell
# Verificar que PostgreSQL está corriendo
Get-Service postgresql*

# Si no está corriendo, iniciarlo
Start-Service postgresql-x64-14  # (ajustar según tu versión)
```

### Error: "Invalid password" (PostgreSQL)

**Causa:** La contraseña en ConnectionString no coincide con PostgreSQL

**Solución:**
```sql
-- Cambiar contraseña en PostgreSQL
psql -U postgres
ALTER USER holbill_user WITH PASSWORD 'nueva_password';

-- Actualizar appsettings.Development.json con la nueva password
```

### Advertencia: "Token-Expired: true"

**Causa:** El token JWT expiró (normal después de 60 minutos)

**Solución:** Hacer login nuevamente o usar refresh token

---

## 📝 Checklist de Configuración

- [ ] Generar JWT Secret seguro (mínimo 32 caracteres)
- [ ] Crear `appsettings.Development.json`
- [ ] Configurar ConnectionString con password correcta
- [ ] Configurar Jwt.Secret con el secret generado
- [ ] Agregar `appsettings.Development.json` a .gitignore
- [ ] (Opcional) Configurar credenciales de Email
- [ ] Compilar sin errores: `dotnet build`
- [ ] Ejecutar sin errores: `dotnet run`
- [ ] Probar login en Swagger

---

## 🎯 Resumen Ejecutivo

**Archivo a crear:** `src/HolBill.Api/appsettings.Development.json`

**Contenido mínimo:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=holbill;Username=holbill_user;Password=TU_PASSWORD"
  },
  "Jwt": {
    "Secret": "TU_SECRET_GENERADO_MINIMO_32_CARACTERES"
  }
}
```

**Generar secret:**
```powershell
.\generate-jwt-secret.ps1
```

**Ejecutar:**
```powershell
dotnet run
```

---

**Fecha:** 2026-01-10  
**Proyecto:** HolBill  
**Configuración:** JWT y Database
