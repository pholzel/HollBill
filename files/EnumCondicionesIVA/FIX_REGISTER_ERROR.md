# Fix Rápido: Error en Register (Error 500)

## 🔥 El Problema

Error: `Must specify valid information for parsing in the string`

**Causa:** El JSON que estás enviando tiene una estructura incorrecta.

---

## ✅ Solución Inmediata

### JSON CORRECTO para Register

Usa este JSON en Swagger o Postman:

```json
{
  "email": "test@holbill.com",
  "password": "Test123!@#",
  "nombre": "Usuario Prueba",
  "tenant": {
    "cuit": "20123456789",
    "razonSocial": "Mi Empresa Test SRL",
    "condicionIva": "RI",
    "domicilio": "Av. Corrientes 1234, CABA",
    "nombreFantasia": "Mi Empresa Test",
    "localidad": "CABA",
    "provincia": "Ciudad Autónoma de Buenos Aires",
    "codigoPostal": "C1043",
    "email": "empresa@holbill.com",
    "telefono": "+5491112345678",
    "fechaInicioActividades": "2024-01-01"
  }
}
```

---

## ⚠️ Errores Comunes

### ❌ JSON Incorrecto (el que probablemente estás usando)

```json
{
  "email": "test@holbill.com",
  "password": "Test123!@#",
  "confirmPassword": "Test123!@#",      // ← No existe este campo
  "firstName": "Usuario",               // ← No existe
  "lastName": "Prueba",                 // ← No existe
  "companyName": "Mi Empresa Test",     // ← No existe
  "cuit": "20123456789",                // ← Debe estar dentro de "tenant"
  "phoneNumber": "+5491112345678",      // ← No existe
  "acceptedTerms": true                 // ← No existe
}
```

### ✅ Estructura Correcta

```
RegisterRequest
├── email (string)
├── password (string)
├── nombre (string) ← UN SOLO CAMPO PARA EL NOMBRE
└── tenant (objeto)
    ├── cuit (string)
    ├── razonSocial (string)
    ├── condicionIva (string) ← DEBE SER: "RI", "MO", "CF", "EX" o "NR"
    ├── domicilio (string)
    ├── nombreFantasia (string, opcional)
    ├── localidad (string, opcional)
    ├── provincia (string, opcional)
    ├── codigoPostal (string, opcional)
    ├── email (string, opcional)
    ├── telefono (string, opcional)
    └── fechaInicioActividades (date: "YYYY-MM-DD")
```

---

## 📝 Valores Válidos para condicionIva

**IMPORTANTE:** `condicionIva` debe ser UNO de estos valores EXACTOS:

| Valor | Significado |
|-------|-------------|
| `"RI"` | Responsable Inscripto |
| `"MO"` | Monotributista |
| `"CF"` | Consumidor Final |
| `"EX"` | Exento |
| `"NR"` | No Responsable |

**Ejemplos válidos:**
```json
"condicionIva": "RI"   // ✅ Correcto
"condicionIva": "MO"   // ✅ Correcto
"condicionIva": "CF"   // ✅ Correcto
```

**Ejemplos INVÁLIDOS:**
```json
"condicionIva": "Responsable Inscripto"  // ❌ Descripción, no código
"condicionIva": "ri"                     // ❌ Minúsculas
"condicionIva": ""                       // ❌ Vacío (causa el error que viste)
"condicionIva": null                     // ❌ Nulo
```

---

## 🧪 Probar en Swagger

1. Abre Swagger: `https://localhost:7001/swagger`
2. Expande `POST /api/v1/auth/register`
3. Clic en "Try it out"
4. **BORRA** todo el JSON de ejemplo
5. **PEGA** el JSON correcto de arriba
6. Clic en "Execute"

**Resultado esperado:** ✅ 201 Created

---

## 🧪 Probar en Postman

1. Crea un nuevo request POST
2. URL: `https://localhost:7001/api/v1/auth/register`
3. Headers:
   ```
   Content-Type: application/json
   ```
4. Body (raw, JSON):
   ```json
   {
     "email": "test@holbill.com",
     "password": "Test123!@#",
     "nombre": "Usuario Prueba",
     "tenant": {
       "cuit": "20123456789",
       "razonSocial": "Mi Empresa Test SRL",
       "condicionIva": "RI",
       "domicilio": "Av. Corrientes 1234, CABA",
       "fechaInicioActividades": "2024-01-01"
     }
   }
   ```
5. Send

---

## 📚 Ejemplos Adicionales

### Monotributista

```json
{
  "email": "mono@holbill.com",
  "password": "Mono123!@#",
  "nombre": "Juan Pérez",
  "tenant": {
    "cuit": "20123456780",
    "razonSocial": "Juan Pérez",
    "condicionIva": "MO",
    "domicilio": "Calle Falsa 123",
    "fechaInicioActividades": "2023-01-15"
  }
}
```

### Consumidor Final

```json
{
  "email": "cf@holbill.com",
  "password": "Cf123!@#",
  "nombre": "María González",
  "tenant": {
    "cuit": "27123456789",
    "razonSocial": "María González",
    "condicionIva": "CF",
    "domicilio": "Av. Libertador 5000",
    "fechaInicioActividades": "2024-01-01"
  }
}
```

---

## 🔍 Verificar si Funcionó

Después de registrarte exitosamente, deberías ver:

```json
{
  "id": "guid-del-usuario",
  "email": "test@holbill.com",
  "nombre": "Usuario Prueba",
  "tenantId": "guid-del-tenant",
  "message": "Se ha enviado un email de verificación"
}
```

---

## 📞 Próximos Pasos

Una vez que el registro funcione:

1. ✅ **Login** - Obtener el token de acceso
2. ✅ **Autorizar en Swagger** - Usar el token
3. ✅ **Probar otros endpoints** - Clientes, Productos, etc.

---

**Fecha:** 2026-01-10  
**Proyecto:** HolBill  
**Fix:** Estructura correcta de RegisterRequest
