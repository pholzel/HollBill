# Guía: Ejecutar Migraciones de EF Core y Probar la API

## Fecha: 2026-01-10
## Proyecto: HolBill - Sistema de Facturación Electrónica

---

## 📋 REQUISITOS PREVIOS

Antes de comenzar, asegúrate de tener:

1. **.NET 8 SDK** instalado
   ```powershell
   dotnet --version
   # Debe mostrar 8.0.x o superior
   ```

2. **PostgreSQL** instalado y ejecutándose
   - Por defecto en puerto 5432
   - Puedes verificar con: `psql --version`

3. **EF Core CLI Tools** instalados globalmente
   ```powershell
   dotnet tool install --global dotnet-ef
   # O actualizar si ya está instalado:
   dotnet tool update --global dotnet-ef
   
   # Verificar instalación
   dotnet ef --version
   # Debe mostrar 8.0.x o superior
   ```

---

## 🗄️ PASO 1: CONFIGURAR LA BASE DE DATOS POSTGRESQL

### 1.1. Crear la base de datos y el usuario

Abre **psql** (línea de comandos de PostgreSQL) como administrador:

```sql
-- Conectarse como superusuario (postgres)
-- En Windows: psql -U postgres

-- Crear el usuario
CREATE USER holbill_user WITH PASSWORD 'tu_password_aqui';

-- Crear la base de datos
CREATE DATABASE holbill OWNER holbill_user;

-- Dar privilegios
GRANT ALL PRIVILEGES ON DATABASE holbill TO holbill_user;

-- Conectarse a la base de datos
\c holbill

-- Dar permisos sobre el esquema public
GRANT ALL ON SCHEMA public TO holbill_user;

-- Verificar que se creó correctamente
\l holbill
\du holbill_user
```

### 1.2. Actualizar appsettings.json

Edita el archivo `src/HolBill.Api/appsettings.json` y actualiza la cadena de conexión con tu contraseña:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=holbill;Username=holbill_user;Password=tu_password_aqui;Include Error Detail=true"
  }
}
```

**IMPORTANTE:** También actualiza estos valores de configuración:

```json
{
  "Jwt": {
    "Secret": "GENERA_UNA_CLAVE_SECRETA_DE_AL_MENOS_32_CARACTERES_AQUI_abc123xyz789"
  },
  "Email": {
    "Username": "tu_email@gmail.com",
    "Password": "tu_app_password_de_gmail"
  }
}
```

---

## 🔨 PASO 2: CREAR Y EJECUTAR MIGRACIONES

### 2.1. Navegar al directorio del proyecto API

```powershell
cd C:\Users\pholz\source\holsoft\repos\holbill\src\HolBill.Api
```

### 2.2. Crear la migración inicial

```powershell
dotnet ef migrations add InitialCreate --project ..\HolBill.Infrastructure --startup-project . --context HolBillDbContext --output-dir Data/Migrations
```

**Explicación de los parámetros:**
- `InitialCreate`: Nombre de la migración
- `--project ..\HolBill.Infrastructure`: Proyecto donde se guardarán las migraciones
- `--startup-project .`: Proyecto de inicio (API) con la configuración
- `--context HolBillDbContext`: El DbContext a usar
- `--output-dir Data/Migrations`: Directorio donde se crearán los archivos de migración

### 2.3. Revisar la migración generada

Verifica los archivos creados en:
```
HolBill.Infrastructure/Data/Migrations/
├── XXXXXX_InitialCreate.cs
└── HolBillDbContextModelSnapshot.cs
```

Abre el archivo `XXXXXX_InitialCreate.cs` y revisa que contenga las tablas esperadas:
- Tenants
- Users
- PlanLimits
- Monedas
- Clientes
- Productos
- DescuentosCantidad
- PuntosVenta
- SecuenciasComprobante
- Comprobantes
- ComprobanteDetalles

### 2.4. Aplicar la migración a la base de datos

```powershell
dotnet ef database update --project ..\HolBill.Infrastructure --startup-project . --context HolBillDbContext
```

Deberías ver un output similar a:
```
Build started...
Build succeeded.
Applying migration '20260110123456_InitialCreate'.
Done.
```

### 2.5. Verificar que las tablas se crearon

Conéctate a PostgreSQL y verifica:

```sql
-- Conectarse a la base de datos
psql -U holbill_user -d holbill

-- Listar todas las tablas
\dt

-- Deberías ver:
-- Tenants
-- Users
-- PlanLimits
-- Monedas
-- Clientes
-- Productos
-- DescuentosCantidad
-- PuntosVenta
-- SecuenciasComprobante
-- Comprobantes
-- ComprobanteDetalles
-- __EFMigrationsHistory

-- Ver la estructura de una tabla
\d "Tenants"
```

---

## 🚀 PASO 3: EJECUTAR LA API

### 3.1. Compilar la solución

```powershell
# Desde el directorio raíz del proyecto
cd C:\Users\pholz\source\holsoft\repos\holbill

# Compilar
dotnet build
```

### 3.2. Ejecutar la API

```powershell
# Desde el directorio de la API
cd src\HolBill.Api

# Ejecutar en modo desarrollo
dotnet run
```

O ejecutar con perfil específico:
```powershell
dotnet run --launch-profile https
```

Deberías ver un output como:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

---

## 📝 PASO 4: PROBAR LA API CON SWAGGER

### 4.1. Abrir Swagger UI

Abre tu navegador y navega a:
```
https://localhost:7001/swagger
```
o
```
http://localhost:5000/swagger
```

### 4.2. Pruebas básicas a realizar

#### **Test 1: Registrar un nuevo usuario**

1. En Swagger UI, expande el endpoint `POST /api/v1/auth/register`
2. Haz clic en **"Try it out"**
3. Ingresa este JSON de ejemplo:

```json
{
  "email": "test@holbill.com",
  "password": "Test123!@#",
  "confirmPassword": "Test123!@#",
  "firstName": "Usuario",
  "lastName": "Prueba",
  "companyName": "Mi Empresa Test",
  "cuit": "20123456789",
  "phoneNumber": "+5491112345678",
  "acceptedTerms": true
}
```

4. Haz clic en **"Execute"**
5. Deberías recibir una respuesta **201 Created** con:

```json
{
  "userId": "guid-del-usuario",
  "tenantId": "guid-del-tenant",
  "email": "test@holbill.com",
  "firstName": "Usuario",
  "lastName": "Prueba",
  "companyName": "Mi Empresa Test",
  "message": "Usuario registrado correctamente. Se ha enviado un email de verificación."
}
```

#### **Test 2: Login**

1. Expande `POST /api/v1/auth/login`
2. Haz clic en **"Try it out"**
3. Ingresa:

```json
{
  "email": "test@holbill.com",
  "password": "Test123!@#"
}
```

4. Ejecuta y deberías recibir **200 OK** con:

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "guid-del-refresh-token",
  "expiresIn": 3600,
  "tokenType": "Bearer",
  "user": {
    "userId": "guid-del-usuario",
    "email": "test@holbill.com",
    "firstName": "Usuario",
    "lastName": "Prueba"
  }
}
```

5. **IMPORTANTE:** Copia el `accessToken` - lo necesitarás para las siguientes pruebas.

#### **Test 3: Autorizarse en Swagger**

1. En la parte superior derecha de Swagger UI, haz clic en el botón **"Authorize"** 🔒
2. En el campo "Value", ingresa: `Bearer {tu-access-token-aquí}`
   - Ejemplo: `Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...`
3. Haz clic en **"Authorize"** y luego en **"Close"**

Ahora todos los endpoints protegidos usarán este token automáticamente.

#### **Test 4: Obtener perfil de usuario**

1. Expande `GET /api/v1/users/profile`
2. Haz clic en **"Try it out"**
3. Ejecuta
4. Deberías recibir **200 OK** con los datos del usuario

#### **Test 5: Crear un cliente**

1. Expande `POST /api/v1/clientes`
2. Haz clic en **"Try it out"**
3. Ingresa:

```json
{
  "razonSocial": "Cliente de Prueba SA",
  "nombreFantasia": "Cliente Test",
  "tipoDocumento": "CUIT",
  "numeroDocumento": "30123456789",
  "tipoPersona": "JuridicaResponsableInscripto",
  "condicionIva": "ResponsableInscripto",
  "domicilio": {
    "calle": "Av. Corrientes",
    "numero": "1234",
    "piso": "5",
    "departamento": "B",
    "codigoPostal": "C1043",
    "localidad": "CABA",
    "provincia": "Ciudad Autónoma de Buenos Aires",
    "pais": "Argentina"
  },
  "email": "cliente@test.com",
  "telefono": "+5491145678901",
  "condicionVenta": "Contado",
  "limiteCredito": 100000
}
```

4. Ejecuta y deberías recibir **201 Created**

#### **Test 6: Listar clientes**

1. Expande `GET /api/v1/clientes`
2. Haz clic en **"Try it out"**
3. Ejecuta
4. Deberías ver una lista paginada con el cliente que acabas de crear

#### **Test 7: Crear un producto**

1. Expande `POST /api/v1/productos`
2. Ingresa:

```json
{
  "codigo": "PROD001",
  "descripcion": "Producto de Prueba",
  "tipoProducto": "Producto",
  "unidadMedida": "Unidades",
  "precioUnitario": 1000.00,
  "incluyeIva": false,
  "alicuotaIva": 21.00,
  "controlaStock": true,
  "stockActual": 100,
  "stockMinimo": 10
}
```

3. Ejecuta y deberías recibir **201 Created**

---

## 🔍 PASO 5: VERIFICAR DATOS EN LA BASE DE DATOS

Conecta a PostgreSQL y verifica que se hayan creado los datos:

```sql
-- Conectarse
psql -U holbill_user -d holbill

-- Ver usuarios registrados
SELECT "Id", "Email", "FirstName", "LastName", "TenantId" 
FROM "Users";

-- Ver tenants creados
SELECT "Id", "CompanyName", "CUIT", "PlanType" 
FROM "Tenants";

-- Ver clientes creados
SELECT "Id", "RazonSocial", "NumeroDocumento", "Email" 
FROM "Clientes";

-- Ver productos creados
SELECT "Id", "Codigo", "Descripcion", "PrecioUnitario" 
FROM "Productos";
```

---

## ⚠️ TROUBLESHOOTING

### Error: "A network-related or instance-specific error occurred"

**Causa:** PostgreSQL no está ejecutándose o la cadena de conexión es incorrecta.

**Solución:**
1. Verifica que PostgreSQL esté corriendo:
   ```powershell
   # En Windows
   Get-Service -Name postgresql*
   # Debe mostrar "Running"
   ```

2. Verifica la cadena de conexión en `appsettings.json`

### Error: "The ConnectionString property has not been initialized"

**Causa:** La cadena de conexión no está configurada correctamente.

**Solución:**
1. Verifica que `appsettings.json` tenga la sección `ConnectionStrings`
2. Verifica que el archivo esté siendo copiado al output:
   ```xml
   <ItemGroup>
     <Content Update="appsettings.json">
       <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
     </Content>
   </ItemGroup>
   ```

### Error: "Your startup project 'HolBill.Api' doesn't reference Microsoft.EntityFrameworkCore.Design"

**Causa:** El paquete EF Core Design no está instalado en el proyecto correcto.

**Solución:**
```powershell
cd src\HolBill.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.Design
```

### Error al crear migración: "No DbContext was found"

**Causa:** EF Core no puede encontrar el DbContext.

**Solución:**
Asegúrate de especificar el contexto y los proyectos correctamente:
```powershell
dotnet ef migrations add InitialCreate `
  --project ..\HolBill.Infrastructure `
  --startup-project . `
  --context HolBillDbContext
```

### Error 401 Unauthorized en endpoints protegidos

**Causa:** No estás enviando el token JWT o el token es inválido.

**Solución:**
1. Haz login nuevamente para obtener un token fresco
2. Copia el accessToken
3. En Swagger, haz clic en "Authorize"
4. Ingresa: `Bearer {tu-token}`

### Swagger no se abre

**Causa:** La aplicación no está en modo Development.

**Solución:**
1. Verifica la variable de entorno:
   ```powershell
   $env:ASPNETCORE_ENVIRONMENT = "Development"
   dotnet run
   ```

2. O modifica `launchSettings.json`:
   ```json
   {
     "profiles": {
       "https": {
         "environmentVariables": {
           "ASPNETCORE_ENVIRONMENT": "Development"
         }
       }
     }
   }
   ```

---

## 📊 COMANDOS ÚTILES DE EF CORE

```powershell
# Ver migraciones pendientes
dotnet ef migrations list --project ..\HolBill.Infrastructure

# Revertir la última migración
dotnet ef database update {nombre-migracion-anterior} --project ..\HolBill.Infrastructure

# Eliminar la última migración (solo si no se aplicó)
dotnet ef migrations remove --project ..\HolBill.Infrastructure

# Ver el SQL que se ejecutará
dotnet ef migrations script --project ..\HolBill.Infrastructure

# Generar script SQL desde una migración específica
dotnet ef migrations script InitialCreate --project ..\HolBill.Infrastructure

# Ver información del DbContext
dotnet ef dbcontext info --project ..\HolBill.Infrastructure

# Eliminar la base de datos (¡CUIDADO!)
dotnet ef database drop --project ..\HolBill.Infrastructure
```

---

## ✅ CHECKLIST DE VERIFICACIÓN

- [ ] PostgreSQL instalado y ejecutándose
- [ ] Base de datos `holbill` creada
- [ ] Usuario `holbill_user` creado con permisos
- [ ] `appsettings.json` actualizado con:
  - [ ] Cadena de conexión correcta
  - [ ] JWT Secret configurado
  - [ ] Email configurado (opcional para testing)
- [ ] Migración inicial creada exitosamente
- [ ] Base de datos actualizada con las tablas
- [ ] API compilada sin errores
- [ ] API ejecutándose correctamente
- [ ] Swagger UI accesible
- [ ] Registro de usuario exitoso
- [ ] Login exitoso y token recibido
- [ ] Autorización en Swagger configurada
- [ ] Endpoints protegidos funcionando
- [ ] Datos guardándose en la base de datos

---

## 📚 PRÓXIMOS PASOS

Una vez que todas las pruebas anteriores funcionen correctamente:

1. **Crear datos semilla (seed data)**
   - Monedas predefinidas (ARS, USD, etc.)
   - Límites de planes (Free, Professional, Enterprise)

2. **Implementar servicios stub para ARCA**
   - Ya están configurados en Program.cs
   - Permitirán testing sin certificados AFIP

3. **Pruebas de integración**
   - Flujo completo de facturación
   - Multi-tenancy
   - Autenticación y autorización

4. **Configurar Docker** (opcional)
   - Para desarrollo con PostgreSQL en contenedor
   - Para deployment

---

## 📞 SOPORTE

Si encuentras algún problema:
1. Revisa la sección de Troubleshooting
2. Verifica los logs en `logs/holbill-{fecha}.log`
3. Revisa los errores en la consola de la API

---

**Autor:** Claude + Pablo Holzel  
**Proyecto:** HolBill - Sistema de Facturación Electrónica  
**Versión:** 1.0 - Enero 2026
